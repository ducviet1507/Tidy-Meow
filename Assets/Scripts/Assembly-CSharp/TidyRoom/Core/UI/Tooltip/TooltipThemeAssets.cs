using UnityEngine;

namespace TidyRoom.Core.UI.Tooltip
{
	[CreateAssetMenu(menuName = "Pixel Crush/Theme/Tooltip Theme Assets", fileName = "TooltipThemeAssets")]
	public class TooltipThemeAssets : ScriptableObject
	{
		public Sprite TooltipBackgroundSprite;

		public Sprite TooltipTopArrowSprite;

		public Sprite TooltipBottomArrowSprite;

		public Sprite TooltipSideArrowSprite;

		public Color TooltipIconShadowColor;

		public Material TooltipFontMaterial;
	}
}
