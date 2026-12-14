using System;
using UnityEngine;

namespace TidyRoom.Core.UI.Theming
{
	[CreateAssetMenu(menuName = "Pixel Crush/Theme/Dialog Theme Set", fileName = "DialogThemeSet")]
	public class DialogThemeSet : ScriptableObject
	{
		[Serializable]
		public struct Entry
		{
			public LevelTheme Key;

			public DialogThemeAssets Assets;
		}

		[SerializeField]
		private Entry[] entries;

		[SerializeField]
		[Tooltip("Used when an entry for the requested theme is missing.")]
		private DialogThemeAssets fallback;

		public DialogThemeAssets Get(LevelTheme theme)
		{
			return null;
		}
	}
}
