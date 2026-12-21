using BALLxPITLocalCoop.Core;
using BALLxPITLocalCoop.PlayerTwo;
using BALLxPITLocalCoop.UI;
using HarmonyLib;
using UnityEngine;

namespace BALLxPITLocalCoop.Gameplay
{
    /// <summary>
    /// The board has one clock, but the game reads it from whichever character is current. When the duo mixes
    /// clocks (for example a turn-based Tactician beside a real-time partner) both players share the special clock.
    /// In turn-based runs the board only advances once both living players have taken their shot.
    /// </summary>
    internal static class CoopTurnRules
    {
        private const float StalledVolleySeconds = 1.5f;

        private static readonly bool[] Fired = new bool[2];
        private static readonly bool[] Done = new bool[2];
        private static readonly float[] IdleSince = new float[2];
        private static Harmony _harmony;
        private static bool _clockPatched;
        private static bool _overrideClock;
        private static bool _forcing;
        private static bool _hintShown;
        private static TimeMode _shared = TimeMode.kDefault;

        public static bool TurnBased => _shared == TimeMode.kTurnBased && CoopMode.Enabled && CoopContext.PlayerTwo != null;

        public static void Install(Harmony harmony)
        {
            _harmony = harmony;
            HarmonyHelper.TryPatch(harmony, AccessTools.Method(typeof(GridMgr), nameof(GridMgr.SetTacticsState), new[] { typeof(TurnBasedState) }),
                prefix: new HarmonyMethod(typeof(CoopTurnRules), nameof(SetTacticsStatePrefix)),
                postfix: new HarmonyMethod(typeof(CoopTurnRules), nameof(SetTacticsStatePostfix)),
                label: "GridMgr.SetTacticsState (co-op turns)");
        }

        public static void Shutdown()
        {
            ResetRound();
            _harmony = null;
            _clockPatched = false;
        }

        public static void ResetRound()
        {
            _shared = TimeMode.kDefault;
            _overrideClock = false;
            _forcing = false;
            _hintShown = false;
            ClearTurn();
        }

        /// <summary>Called once both characters are known and before the board is created.</summary>
        public static void Configure(CharBattleInst first, CharBattleInst second)
        {
            ResetRound();
            if (first == null || second == null) return;
            TimeMode a = first.GetTimeMode();
            TimeMode b = second.GetTimeMode();
            if (a == TimeMode.kTurnBased || b == TimeMode.kTurnBased) _shared = TimeMode.kTurnBased;
            else if (a == TimeMode.kSuperHot || b == TimeMode.kSuperHot) _shared = TimeMode.kSuperHot;
            else return;

            // This is read by every enemy each frame, so it is only hooked in runs that mix clocks.
            if (a != b && EnsureClockPatched()) _overrideClock = true;
            Plugin.Logger?.LogInfo($"Shared co-op clock: {_shared} (P1 {a}, P2 {b}).");
        }

        /// <summary>False once a player has already taken this turn's shot.</summary>
        public static bool MayShoot(int slot) => !TurnBased || (!Fired[slot] && !Done[slot]);

        public static void NotifyShotStarted(int slot)
        {
            if (!TurnBased) return;
            Fired[slot] = true;
            Done[slot] = false;
            IdleSince[slot] = 0f;
        }

        /// <summary>Advances a turn that no volley can finish any more (partner downed, or a volley was cancelled).</summary>
        public static void Tick()
        {
            if (!TurnBased || GridMgr.I == null || GameMgr.I == null || GameMgr.I.CurState != GameState.kPlaying) return;
            if (GridMgr.I._tacticsState != TurnBasedState.kAiming) return;

            bool anyFinished = false;
            for (int slot = 0; slot < 2; slot++)
            {
                if (Fired[slot] && !Done[slot])
                {
                    if (IsVolleyRunning(slot)) IdleSince[slot] = 0f;
                    else if (IdleSince[slot] <= 0f) IdleSince[slot] = Time.unscaledTime;
                    else if (Time.unscaledTime - IdleSince[slot] > StalledVolleySeconds) Done[slot] = true;
                }
                anyFinished |= Done[slot];
            }
            if (anyFinished && IsFinished(0) && IsFinished(1)) Advance();
        }

        private static bool IsFinished(int slot) => Done[slot] || CoopVitals.Down(slot);

        private static bool IsVolleyRunning(int slot)
        {
            if (slot == 1) return PlayerTwoPatches.HasActivePlayerTwoBallRun;
            BallMgr mgr = BallMgr.I;
            return mgr != null && mgr.GetBallState() != BallState.kIdle;
        }

        private static void Advance()
        {
            _forcing = true;
            try { GridMgr.I.SetTacticsState(TurnBasedState.kAdvancing); }
            finally { _forcing = false; }
        }

        private static bool SetTacticsStatePrefix(GridMgr __instance, TurnBasedState __0, out bool __state)
        {
            __state = true;
            if (_forcing || !TurnBased || __0 != TurnBasedState.kAdvancing || __instance == null
                || __instance._tacticsState != TurnBasedState.kAiming || PlayerTwoPatches.IsGlobalRecallActive)
            {
                return true;
            }
            int slot = CoopContext.IsPlayerTwoContext ? 1 : 0;
            if (!Fired[slot]) return true;
            Done[slot] = true;
            if (IsFinished(1 - slot)) return true;

            if (!_hintShown)
            {
                _hintShown = true;
                CoopHudAndResults.ShowToast(
                    CoopLocalization.Text($"The turn ends once P{2 - slot} has fired too", $"Le tour se termine quand J{2 - slot} a tiré aussi"), 3.5f);
            }
            __state = false;
            return false;
        }

        private static void SetTacticsStatePostfix(GridMgr __instance, bool __state)
        {
            if (!__state || !TurnBased || __instance == null) return;
            ClearTurn();
            if (__instance._tacticsState != TurnBasedState.kAiming) return;
            // The game only stores a turn start position for the current Player.
            Player first = CoopContext.OriginalPlayer;
            Player second = CoopContext.PlayerTwo;
            if (first != null) first.TacticianStartPos = first.transform.position;
            if (second != null) second.TacticianStartPos = second.transform.position;
        }

        private static void ClearTurn()
        {
            Fired[0] = Fired[1] = Done[0] = Done[1] = false;
            IdleSince[0] = IdleSince[1] = 0f;
        }

        private static bool EnsureClockPatched()
        {
            if (_clockPatched) return true;
            if (_harmony == null) return false;
            _clockPatched = HarmonyHelper.TryPatch(_harmony, AccessTools.Method(typeof(CharBattleInst), nameof(CharBattleInst.GetTimeMode)),
                postfix: new HarmonyMethod(typeof(CoopTurnRules), nameof(GetTimeModePostfix)), label: "CharBattleInst.GetTimeMode (shared clock)");
            return _clockPatched;
        }

        private static void GetTimeModePostfix(ref TimeMode __result)
        {
            if (_overrideClock) __result = _shared;
        }
    }
}
