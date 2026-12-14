using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Dialog.LevelWin.Theme
{
	[CreateAssetMenu(menuName = "Pixel Crush/Theme/Level Win Tag Theme Assets", fileName = "LevelWinTagThemeAssets")]
	public class LevelWinTagThemeAssets : ScriptableObject
	{
		[Tooltip("If true, the multiplier tag GameObject is hidden for this theme (e.g. Normal/Easy).")]
		public bool HideTag;

		public Sprite TagSprite;

		public Material RewardsMaterial;

		public Material MultiplierMaterial;

		public Material XMaterial;
	}
}
