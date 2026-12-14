using UnityEngine;

namespace TidyRoom.Core.UI.Theming
{
	[CreateAssetMenu(menuName = "Pixel Crush/Theme/Dialog Theme Assets", fileName = "DialogThemeAssets")]
	public class DialogThemeAssets : ScriptableObject
	{
		public Sprite BackgroundSprite;

		public Sprite BackgroundLightSprite;

		public Sprite BackgroundDarkSprite;

		public Sprite RibbonSprite;

		public Sprite BigButtonFrameSprite;

		public Sprite SmallButtonFrameSprite;

		public Sprite SquareButtonFrameSprite;

		public Sprite CloseButtonFrameSprite;

		public Material FontMaterial;

		public Color FontColor;

		public Color BlackoutColor;
	}
}
