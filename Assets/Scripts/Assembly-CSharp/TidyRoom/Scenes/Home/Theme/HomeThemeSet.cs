using System;
using TidyRoom.Core.UI.Theming;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Theme
{
	[CreateAssetMenu(menuName = "Pixel Crush/Theme/Home Theme Set", fileName = "HomeThemeSet")]
	public class HomeThemeSet : ScriptableObject
	{
		[Serializable]
		public struct Entry
		{
			public LevelTheme Key;

			public HomeThemeAssets Assets;
		}

		[SerializeField]
		private Entry[] entries;

		[SerializeField]
		[Tooltip("Used when an entry for the requested theme is missing.")]
		private HomeThemeAssets fallback;

		public HomeThemeAssets Get(LevelTheme theme)
		{
			return null;
		}
	}
}
