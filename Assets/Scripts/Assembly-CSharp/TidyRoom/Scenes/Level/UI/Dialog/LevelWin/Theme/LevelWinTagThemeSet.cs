using System;
using TidyRoom.Core.UI.Theming;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Dialog.LevelWin.Theme
{
	[CreateAssetMenu(menuName = "Pixel Crush/Theme/Level Win Tag Theme Set", fileName = "LevelWinTagThemeSet")]
	public class LevelWinTagThemeSet : ScriptableObject
	{
		[Serializable]
		public struct Entry
		{
			public LevelTheme Key;

			public LevelWinTagThemeAssets Assets;
		}

		[SerializeField]
		private Entry[] entries;

		public LevelWinTagThemeAssets Get(LevelTheme theme)
		{
			return null;
		}
	}
}
