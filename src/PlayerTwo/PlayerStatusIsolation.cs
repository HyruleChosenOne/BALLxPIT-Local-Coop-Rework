using BALLxPITLocalCoop.Core;

namespace BALLxPITLocalCoop.PlayerTwo
{
    /// <summary>
    /// The game stores player debuffs (slow, freeze, burn, venom...) in one list on BattleSaveData.
    /// Swapping that list with the rest of P2's state keeps a debuff on the player who was hit
    /// and stops it from ticking twice per frame.
    /// </summary>
    internal static class PlayerStatusIsolation
    {
        private static Il2CppSystem.Collections.Generic.List<PlayerStatusEffect> _playerOne;
        private static Il2CppSystem.Collections.Generic.List<PlayerStatusEffect> _playerTwo;

        public static void SetActiveSlot(int slot)
        {
            BattleSaveData data = BattleSaveData.I;
            if (data == null) return;
            var current = data.PlayerStatusEffects;
            if (slot == 1)
            {
                _playerTwo ??= new Il2CppSystem.Collections.Generic.List<PlayerStatusEffect>();
                if (HarmonyHelper.SameNative(current, _playerTwo)) return;
                _playerOne = current;
                data.PlayerStatusEffects = _playerTwo;
            }
            else if (_playerTwo != null && HarmonyHelper.SameNative(current, _playerTwo))
            {
                data.PlayerStatusEffects = _playerOne ?? new Il2CppSystem.Collections.Generic.List<PlayerStatusEffect>();
            }
        }

        public static void Reset()
        {
            SetActiveSlot(0);
            _playerOne = null;
            _playerTwo = null;
        }
    }
}
