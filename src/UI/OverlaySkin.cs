using System;
using System.Collections.Generic;
using BALLxPITLocalCoop.Core;
using Il2CppInterop.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace BALLxPITLocalCoop.UI
{
    /// <summary>
    /// Dresses the co-op UI in the game's own panel, button and scrollbar sprites, and plays its menu sounds.
    /// Sprites are looked up by name among the ones the game has loaded, so nothing is bundled with the mod. Anything
    /// that is not loaded yet keeps the drawn fallback look and is picked up the next time a menu opens.
    /// </summary>
    public static class OverlaySkin
    {
        public const string Panel = "backing_panel";
        public const string InnerPanel = "inner_panel";
        public const string Backdrop = "background_pattern";
        public const string Button = "button_simple_default";
        public const string ButtonHover = "button_simple_hover";
        public const string ButtonPressed = "button_simple_pressed";
        public const string Row = "button_normal_default";
        public const string RowHover = "button_normal_hover";
        public const string Cell = "button_grid_default";
        public const string CellHighlighted = "button_grid_highlighted";
        public const string CellDisabled = "button_grid_disabled";
        public const string ScrollTrack = "scrollbar_backing";
        public const string ScrollThumb = "scroll_handle";

        private static readonly string[] AllNames =
        {
            Panel, InnerPanel, Backdrop, Button, ButtonHover, ButtonPressed, Row, RowHover,
            Cell, CellHighlighted, CellDisabled, ScrollTrack, ScrollThumb
        };

        private static readonly Dictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>(StringComparer.Ordinal);
        private static float _nextLookup;
        private static float _nextNavSound;
        private static int _lastPressFrame = -1;
        private static bool _soundFailed;

        /// <summary>Looks for sprites still missing. Returns true when new ones were found.</summary>
        public static bool Refresh()
        {
            int before = 0;
            for (int i = 0; i < AllNames.Length; i++)
            {
                if (Get(AllNames[i]) != null) before++;
            }
            if (before == AllNames.Length || Time.unscaledTime < _nextLookup) return false;
            _nextLookup = Time.unscaledTime + 2f;

            try
            {
                var loaded = Resources.FindObjectsOfTypeAll(Il2CppType.Of<Sprite>());
                if (loaded == null) return false;
                foreach (UnityEngine.Object obj in loaded)
                {
                    if (obj == null) continue;
                    string name = obj.name;
                    if (Array.IndexOf(AllNames, name) < 0 || Get(name) != null) continue;
                    Sprite sprite = obj.TryCast<Sprite>();
                    if (sprite != null) Sprites[name] = sprite;
                }
            }
            catch (Exception ex)
            {
                Plugin.Logger?.LogWarning($"Native UI sprite lookup failed: {ex.Message}");
            }

            int after = 0;
            for (int i = 0; i < AllNames.Length; i++)
            {
                if (Get(AllNames[i]) != null) after++;
            }
            if (after == before) return false;
            Plugin.Logger?.LogInfo($"Native UI sprites: {after}/{AllNames.Length} loaded.");
            return true;
        }

        public static Sprite Get(string name) =>
            Sprites.TryGetValue(name, out Sprite sprite) && sprite != null ? sprite : null;

        public static bool Has(string name) => Get(name) != null;

        /// <summary>
        /// Puts a native nine-slice sprite on an image. <paramref name="artScale"/> is how many reference units one
        /// sprite pixel covers, which keeps the pixel art the same size on every panel.
        /// </summary>
        public static bool Apply(Image image, string name, float artScale = 2f, Image.Type type = Image.Type.Sliced)
        {
            Sprite sprite = Get(name);
            if (image == null || sprite == null) return false;
            if (image.sprite == null || image.sprite.Pointer != sprite.Pointer || image.type != type)
            {
                image.sprite = sprite;
                image.type = type;
                image.fillCenter = true;
                image.pixelsPerUnitMultiplier = 100f / (Mathf.Max(1f, sprite.pixelsPerUnit) * artScale);
            }
            return true;
        }

        /// <summary>Skins a frame and hides the flat boxes drawn on top of it. No-op while the sprite is missing.</summary>
        public static bool ApplyPanel(Image frame, string name, float artScale, params string[] flatChildren)
        {
            if (!Apply(frame, name, artScale)) return false;
            frame.color = Color.white;
            HideChildren(frame.transform, flatChildren);
            return true;
        }

        public static void HideChildren(Transform parent, params string[] names)
        {
            if (parent == null || names == null) return;
            for (int i = 0; i < parent.childCount; i++)
            {
                Transform child = parent.GetChild(i);
                if (child == null || Array.IndexOf(names, child.name) < 0) continue;
                Image image = child.GetComponent(Il2CppType.Of<Image>())?.TryCast<Image>();
                if (image != null) image.enabled = false;
            }
        }

        public static Color Tint(Color accent, float strength)
        {
            Color c = Color.Lerp(Color.white, accent, strength);
            c.a = 1f;
            return c;
        }

        public static void PlayNav()
        {
            if (Time.unscaledTime < _nextNavSound) return;
            _nextNavSound = Time.unscaledTime + 0.05f;
            PlaySound(press: false);
        }

        public static void PlayPress()
        {
            if (_lastPressFrame == Time.frameCount) return;
            _lastPressFrame = Time.frameCount;
            _nextNavSound = Time.unscaledTime + 0.05f;
            PlaySound(press: true);
        }

        private static void PlaySound(bool press)
        {
            if (_soundFailed) return;
            try
            {
                AudioMgr audio = AudioMgr.I;
                CoolButtonAud set = audio != null ? audio.DefaultBtnAud : null;
                if (set == null) return;
                audio.PlayEvent(press ? set.SFXOnPress : set.SFXOnNav);
            }
            catch (Exception ex)
            {
                _soundFailed = true;
                Plugin.Logger?.LogWarning($"Native menu sounds are unavailable: {ex.Message}");
            }
        }

        public static void Shutdown()
        {
            Sprites.Clear();
            _nextLookup = 0f;
            _nextNavSound = 0f;
            _lastPressFrame = -1;
            _soundFailed = false;
        }
    }
}
