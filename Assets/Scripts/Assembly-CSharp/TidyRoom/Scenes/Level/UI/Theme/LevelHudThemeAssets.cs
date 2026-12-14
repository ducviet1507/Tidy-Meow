using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Theme
{
	[CreateAssetMenu(menuName = "Pixel Crush/Theme/Level HUD Theme Assets", fileName = "LevelHudThemeAssets")]
	public class LevelHudThemeAssets : ScriptableObject
	{
		public Sprite LivesBackgroundSprite;

		public Sprite PauseButtonSprite;

		public Sprite RestartButtonSprite;

		public Sprite LevelNumberSprite;

		public Material LevelNumberTextMaterial;

		public Sprite BoosterBackgroundSprite;
	}
}
