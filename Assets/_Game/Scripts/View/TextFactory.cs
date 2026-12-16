using TidyMeow.Data;
using TMPro;
using UnityEngine;

namespace TidyMeow.View
{
    /// <summary>World-space TextMeshPro (Bango Pro) sorted with the sprites around it; uGUI is avoided for in-world HUD.</summary>
    public static class TextFactory
    {
        // Back layer offsets of the original header (CurvedSingleText Bottom2 / Bottom1 / Center, Main at 0).
        private static readonly float[] HeaderBackOffsets = { -0.07f, -0.03f, -0.01f };

        /// <summary>
        /// TextMeshPro in world space, auto-sized down from maxFontSize to fit a box of the given size.
        /// TMP 3D font size 10 is about 1 world unit tall.
        /// </summary>
        public static TextMeshPro CreateTmp(string name, Transform parent, TMP_FontAsset font, Material material,
            string value, Vector3 localPos, Vector2 box, float maxFontSize, Color color, int order)
        {
            var text = new GameObject(name).AddComponent<TextMeshPro>();
            text.transform.SetParent(parent, false);
            text.transform.localPosition = localPos;
            text.rectTransform.sizeDelta = box;
            if (font != null) text.font = font;
            if (material != null) text.fontSharedMaterial = material;
            text.text = value;
            text.color = color;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.enableAutoSizing = true;
            text.fontSizeMax = maxFontSize;
            text.fontSizeMin = maxFontSize * 0.4f;
            text.characterSpacing = -3f;
            text.sortingOrder = order;
            return text;
        }

        /// <summary>Extruded dialog header: dilated back layers under a white main layer.</summary>
        public static Transform CreateHeader(string name, Transform parent, GameTheme theme, HeaderStyle style,
            string value, Vector3 localPos, Vector2 box, float maxFontSize, int order)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            root.localPosition = localPos;
            for (int i = 0; i < style.BackColors.Length && i < HeaderBackOffsets.Length; i++)
                CreateTmp($"Back{i}", root, theme.DisplayFont, style.Back, value, new Vector3(0f, HeaderBackOffsets[i], 0f),
                    box, maxFontSize, style.BackColors[i], order + i);
            CreateTmp("Main", root, theme.DisplayFont, style.Main, value, Vector3.zero, box, maxFontSize, style.MainColor, order + 3);
            return root;
        }
    }
}
