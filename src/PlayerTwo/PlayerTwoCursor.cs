using BALLxPITLocalCoop.Core;
using BALLxPITLocalCoop.Gameplay;
using HarmonyLib;
using UnityEngine;

namespace BALLxPITLocalCoop.PlayerTwo
{
    /// <summary>
    /// Gives P2 a private free-moving cursor for the characters that aim at a point instead of along a direction
    /// (side shooters, lobbed balls, boomerangs, orbit aim). The game keeps a single cursor on InGameUI, so without
    /// this P2 would aim at P1's cursor, and an AI-driven P2 would drag P1's cursor around.
    /// </summary>
    internal static class PlayerTwoCursor
    {
        private static Vector2 _screenPos;
        private static bool _placed;

        public static Vector2 ScreenPos => _screenPos;

        /// <summary>True while P2's own character aims with a free cursor.</summary>
        public static bool Active
        {
            get
            {
                if (!CoopMode.Enabled || !CoopCharacterRuntime.IndependentReady || CoopContext.PlayerTwo == null) return false;
                CharBattleInst ch = CoopCharacterRuntime.SecondChar;
                return ch != null && ch.UsesFreeCursor();
            }
        }

        public static void Install(Harmony harmony)
        {
            HarmonyHelper.TryPatch(harmony, AccessTools.Method(typeof(InGameUI), nameof(InGameUI.SetCursorPos), new[] { typeof(Vector2) }),
                prefix: new HarmonyMethod(typeof(PlayerTwoCursor), nameof(SetCursorPosPrefix)), label: "InGameUI.SetCursorPos (P2 cursor)");
            HarmonyHelper.TryPatch(harmony, AccessTools.Method(typeof(InGameUI), nameof(InGameUI.MoveCursor), new[] { typeof(Vector2) }),
                prefix: new HarmonyMethod(typeof(PlayerTwoCursor), nameof(MoveCursorPrefix)), label: "InGameUI.MoveCursor (P2 cursor)");
            HarmonyHelper.TryPatch(harmony, AccessTools.Method(typeof(InGameUI), nameof(InGameUI.GetCursorWorldPos)),
                postfix: new HarmonyMethod(typeof(PlayerTwoCursor), nameof(CursorWorldPosPostfix)), label: "InGameUI.GetCursorWorldPos (P2 cursor)");
            HarmonyHelper.TryPatch(harmony, AccessTools.Method(typeof(Player), nameof(Player.GetMouseWorldPos)),
                postfix: new HarmonyMethod(typeof(PlayerTwoCursor), nameof(CursorWorldPosPostfix)), label: "Player.GetMouseWorldPos (P2 cursor)");
        }

        public static void ResetRound()
        {
            _placed = false;
            _screenPos = Vector2.zero;
        }

        public static Vector3 WorldPos()
        {
            EnsurePlaced();
            return CamMgr.I != null ? CamMgr.I.GetWorldPos(_screenPos) : Vector3.zero;
        }

        public static void SetScreen(Vector2 pos)
        {
            _screenPos = new Vector2(Mathf.Clamp(pos.x, 0f, Screen.width), Mathf.Clamp(pos.y, 0f, Screen.height));
            _placed = true;
        }

        /// <summary>Moves the cursor from a stick or key vector at the game's own controller cursor speed.</summary>
        public static void Move(Vector2 input)
        {
            EnsurePlaced();
            InGameUI hud = InGameUI.I;
            float speed = hud != null ? hud.GetControllerCursorMoveSpeed() : Screen.height * 0.9f;
            SetScreen(_screenPos + input * (speed * Time.deltaTime));
        }

        private static void EnsurePlaced()
        {
            if (_placed) return;
            SetScreen(new Vector2(Screen.width * 0.5f, Screen.height * 0.6f));
        }

        private static bool Redirect => CoopContext.IsPlayerTwoContext && Active;

        private static bool SetCursorPosPrefix(Vector2 __0)
        {
            if (!Redirect) return true;
            SetScreen(__0);
            return false;
        }

        private static bool MoveCursorPrefix(Vector2 __0)
        {
            if (!Redirect) return true;
            EnsurePlaced();
            SetScreen(_screenPos + __0);
            return false;
        }

        private static void CursorWorldPosPostfix(ref Vector3 __result)
        {
            if (Redirect) __result = WorldPos();
        }
    }
}
