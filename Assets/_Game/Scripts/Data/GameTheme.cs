using System;
using TMPro;
using UnityEngine;

namespace TidyMeow.Data
{
    public enum Sfx { Tap, Blocked, ToBox, ToShelf, Ship, Recycle, Win, Lose }

    [Serializable]
    public struct SfxClip
    {
        public Sfx Id;
        public AudioClip Clip;
    }

    /// <summary>
    /// Original "CurvedSingleText" header: three dilated back layers (darkest lowest) under a white main layer,
    /// each nudged up a little, which reads as extruded 3D lettering.
    /// </summary>
    [Serializable]
    public class HeaderStyle
    {
        public Material Main;
        public Material Back;
        [Tooltip("Back layers, bottom to top.")]
        public Color[] BackColors = new Color[3];
        public Color MainColor = Color.white;
    }

    /// <summary>Shared visuals and audio, reused from the original game's assets.</summary>
    [CreateAssetMenu(menuName = "Tidy Meow/Game Theme", fileName = "GameTheme")]
    public class GameTheme : ScriptableObject
    {
        [Header("Sprites")]
        public Sprite BoxHalf;
        public Sprite BoxCoverHalf;
        public Sprite SlotHalf;
        public Sprite TrayHalf;
        public Sprite LabelHalf;
        public Sprite Header;
        public Sprite RoundedRect;
        public Sprite Pixel;

        [Header("Colors (original LevelScenePrefab values)")]
        public Color BackgroundColor = new Color(0.98f, 0.93f, 0.86f);
        public Color TrayBorderColor = new Color(0.3647f, 0.3529f, 0.3412f);
        public Color TrayPanelColor = new Color(0.8314f, 0.8314f, 0.8314f);
        public Color BeltColor = new Color(0.36f, 0.35f, 0.34f, 0.5f);
        public Color TimerColor = new Color(1f, 0.62f, 0.2f);
        public Color WarningColor = new Color(1f, 0.45f, 0.45f);
        public Color BlockerFlash = new Color(1f, 0.55f, 0.55f);

        [Tooltip("Pale label plate on the box face.")]
        public Color BoxPlateColor = new Color(0.86f, 0.94f, 1f);
        [Tooltip("Item set name + counter on the box.")]
        public Color BoxTextColor = new Color(0.11f, 0.23f, 0.47f);

        [Header("Text")]
        public Font Font;
        [Tooltip("Bango Pro SDF, the original game's display font.")]
        public TMP_FontAsset DisplayFont;
        public HeaderStyle BlueHeader = new HeaderStyle();
        public HeaderStyle OrangeHeader = new HeaderStyle();
        [Tooltip("White text, dark blue outline (dialog descriptions).")]
        public Material InfoTextMaterial;
        [Tooltip("White text, dark green outline (green buttons).")]
        public Material GreenButtonTextMaterial;
        [Tooltip("Cream text, near-black navy outline (top bar labels, original 'Dark Blue Outline 2').")]
        public Material HudTextMaterial;
        [Tooltip("Plain face, no outline (box plate name + counter).")]
        public Material BoxLabelMaterial;

        [Header("Dialogs (original LevelLoseDialog / LevelWinDialog)")]
        public Sprite DialogGlow;
        public Sprite LoseIcon;
        public Sprite ButtonGreen;
        public Sprite ButtonBackground;
        public Sprite ButtonFrame;
        public Color BlackoutColor = new Color(0f, 0f, 0f, 0.86f);
        public Color LoseGlowColor = new Color(1f, 0.08f, 0.08f, 0.42f);
        public Color WinGlowColor = new Color(1f, 0.78f, 0.25f, 0.5f);

        [Header("Audio")]
        public AudioClip Music;
        public SfxClip[] Sfx;
    }
}
