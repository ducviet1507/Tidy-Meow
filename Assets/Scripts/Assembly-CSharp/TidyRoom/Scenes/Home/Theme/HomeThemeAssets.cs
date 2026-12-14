using System;
using TidyRoom.Scenes.Home.NavigationBar;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Theme
{
	[CreateAssetMenu(menuName = "Pixel Crush/Theme/Home Theme Assets", fileName = "HomeThemeAssets")]
	public class HomeThemeAssets : ScriptableObject
	{
		[Serializable]
		public struct NavIconEntry
		{
			public HomeScenePages Page;

			public Sprite Icon;
		}

		public Color BackgroundColor;

		public Color BackgroundPatternColor;

		public Sprite HeaderBaseSprite;

		public Material HeaderTextMaterial;

		public Sprite PanelBackgroundSprite;

		public Sprite PanelDividerSprite;

		public Color TabBackgroundColor;

		public Sprite TabButtonActiveSprite;

		public Sprite TabButtonInactiveSprite;

		public Sprite TabLineSprite;

		public Color TabInactiveTextColor;

		public Material BodyTextMaterial;

		public Color BodyTextColor;

		public Sprite SettingsNotificationButtonBackgroundSprite;

		public Sprite SettingsNotificationButtonSprite;

		public Color SettingsTextColor;

		public Sprite NavBarBackgroundSprite;

		public Sprite NavButtonFrameSprite;

		public Sprite NavButtonSelectedBaseSprite;

		[SerializeField]
		private NavIconEntry[] navIcons;

		public Sprite GetNavIcon(HomeScenePages page)
		{
			return null;
		}
	}
}
