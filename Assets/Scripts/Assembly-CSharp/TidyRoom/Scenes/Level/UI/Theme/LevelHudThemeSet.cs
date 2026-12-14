using System;
using TidyRoom.Core.UI.Theming;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Theme
{
	[CreateAssetMenu(menuName = "Pixel Crush/Theme/Level HUD Theme Set", fileName = "LevelHudThemeSet")]
	public class LevelHudThemeSet : ScriptableObject
	{
		[Serializable]
		public struct Entry
		{
			public LevelTheme Key;

			public LevelHudThemeAssets Assets;
		}

		[SerializeField]
		private Entry[] entries;

		[SerializeField]
		[Tooltip("Used when an entry for the requested theme is missing.")]
		private LevelHudThemeAssets fallback;

		public LevelHudThemeAssets Get(LevelTheme theme)
		{
			return null;
		}
	}
}
