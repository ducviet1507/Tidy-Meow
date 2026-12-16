using TidyMeow.Data;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace TidyMeow.Editor
{
    /// <summary>
    /// Rebuilds the original game's display text with the real TextMeshPro: a Bango Pro SDF font asset
    /// (the ripped one points at stub scripts) and materials copied from the original
    /// Resources/textmaterials values (outline / underlay / dilate).
    /// </summary>
    public static class DisplayFontBuilder
    {
        private const string SourceFontPath = "Assets/Resources/languagefonts/BangoPro.otf";
        private const string Folder = "Assets/_Game/Fonts";
        private const string FontAssetPath = Folder + "/BangoPro SDF.asset";
        private const string Ascii = " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~";

        // Original colors (Bango Pro SDF - Blue Header / Orange Header / Default Bold / Dark Blue Outline / Dark Green Outline 1).
        private static readonly Color BlueOutline = new Color(0.0627f, 0.2350f, 0.6706f);
        private static readonly Color BlueUnderlay = new Color(0.0745f, 0.2099f, 0.5020f);
        private static readonly Color OrangeOutline = new Color(0.7255f, 0.3412f, 0.0078f);
        private static readonly Color OrangeUnderlay = new Color(0.6039f, 0.2275f, 0f);
        private static readonly Color GreenOutline = new Color(0.0824f, 0.5490f, 0.0549f);
        private static readonly Color GreenUnderlay = new Color(0.0588f, 0.4f, 0.0392f);
        private static readonly Color HudOutline = new Color(0.0105f, 0f, 0.2f);
        private static readonly Color HudUnderlay = new Color(0.0118f, 0f, 0.2f, 0.647f);
        private static readonly Color Cream = new Color(0.9765f, 0.9597f, 0.9179f);

        public static void Fill(GameTheme theme)
        {
            var font = LoadOrCreateFontAsset();
            if (font == null) return;
            theme.DisplayFont = font;

            theme.BlueHeader.Main = Material(font, "Header Blue Main", 0f, 0.1f, BlueOutline, BlueUnderlay, -0.273f, 0.22f);
            theme.BlueHeader.Back = Material(font, "Header Blue Back", 0.637f, 0.15f, BlueUnderlay, BlueUnderlay, -1f, 0.3f);
            theme.BlueHeader.BackColors = new[]
            {
                new Color(0.0589f, 0.1675f, 0.397f),
                new Color(0.1333f, 0.2081f, 0.582f),
                new Color(0.1961f, 0.3294f, 0.8196f),
            };
            theme.BlueHeader.MainColor = Color.white;

            theme.OrangeHeader.Main = Material(font, "Header Orange Main", 0f, 0.1f, OrangeOutline, OrangeUnderlay, -0.273f, 0.22f);
            theme.OrangeHeader.Back = Material(font, "Header Orange Back", 0.637f, 0.15f, OrangeUnderlay, OrangeUnderlay, -1f, 0.3f);
            theme.OrangeHeader.BackColors = new[]
            {
                new Color(0.6667f, 0.2706f, 0.0275f),
                new Color(0.9804f, 0.5294f, 0.0667f),
                new Color(0.9961f, 0.7216f, 0.0667f),
            };
            theme.OrangeHeader.MainColor = Color.white;

            theme.InfoTextMaterial = Material(font, "Blue Outline", 0f, 0.15f, BlueOutline, BlueUnderlay, -0.33f, 0.3f);
            theme.GreenButtonTextMaterial = Material(font, "Green Outline", 0f, 0.15f, GreenOutline, GreenUnderlay, -0.33f, 0.3f);
            theme.HudTextMaterial = Material(font, "Hud Outline", 0f, 0.15f, HudOutline, HudUnderlay, -0.33f, 0.3f, Cream);
            theme.BoxLabelMaterial = Material(font, "Box Label", 0.05f, 0f, Color.clear, Color.clear, 0f, 0f, outlineOn: false);
        }

        private static TMP_FontAsset LoadOrCreateFontAsset()
        {
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
            if (existing != null) return existing;

            var source = AssetDatabase.LoadAssetAtPath<Font>(SourceFontPath);
            if (source == null)
            {
                Debug.LogError($"[Tidy Meow] {SourceFontPath} not found, dialogs will use the TMP default font.");
                return null;
            }

            EnsureFolder();
            var font = TMP_FontAsset.CreateFontAsset(source, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
            font.name = "BangoPro SDF";
            AssetDatabase.CreateAsset(font, FontAssetPath);
            font.atlasTextures[0].name = "BangoPro SDF Atlas";
            AssetDatabase.AddObjectToAsset(font.atlasTextures[0], font);
            font.material.name = "BangoPro SDF Material";
            AssetDatabase.AddObjectToAsset(font.material, font);
            font.TryAddCharacters(Ascii);
            EditorUtility.SetDirty(font);
            AssetDatabase.SaveAssets();
            return font;
        }

        // One material per look, kept in sync with the font's atlas on every rebuild.
        private static Material Material(TMP_FontAsset font, string name, float dilate, float outlineWidth,
            Color outline, Color underlay, float underlayOffsetY, float underlayDilate, Color? face = null, bool outlineOn = true)
        {
            string path = $"{Folder}/BangoPro - {name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(font.material);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.shader = font.material.shader;
            mat.SetTexture(ShaderUtilities.ID_MainTex, font.atlasTexture);
            mat.SetFloat(ShaderUtilities.ID_TextureWidth, font.atlasWidth);
            mat.SetFloat(ShaderUtilities.ID_TextureHeight, font.atlasHeight);
            mat.SetFloat(ShaderUtilities.ID_GradientScale, font.atlasPadding + 1);
            mat.SetFloat(ShaderUtilities.ID_FaceDilate, dilate);
            mat.SetFloat(ShaderUtilities.ID_OutlineWidth, outlineWidth);
            mat.SetColor(ShaderUtilities.ID_OutlineColor, outline);
            mat.SetColor(ShaderUtilities.ID_UnderlayColor, underlay);
            mat.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, 0f);
            mat.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, underlayOffsetY);
            mat.SetFloat(ShaderUtilities.ID_UnderlayDilate, underlayDilate);
            mat.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0f);
            mat.SetColor(ShaderUtilities.ID_FaceColor, face ?? Color.white);
            if (outlineOn)
            {
                mat.EnableKeyword(ShaderUtilities.Keyword_Outline);
                mat.EnableKeyword(ShaderUtilities.Keyword_Underlay);
            }
            else
            {
                mat.DisableKeyword(ShaderUtilities.Keyword_Outline);
                mat.DisableKeyword(ShaderUtilities.Keyword_Underlay);
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void EnsureFolder()
        {
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/_Game", "Fonts");
        }
    }
}
