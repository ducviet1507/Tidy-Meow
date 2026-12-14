using System;
using TidyRoom.Core.UI.Theming;
using TidyRoom.Core.UI.Tooltip;
using UnityEngine;

namespace TidyRoom.Core.UI.Theme
{
	[CreateAssetMenu(menuName = "Pixel Crush/Theme/Tooltip Theme Set", fileName = "TooltipThemeSet")]
	public class TooltipThemeSet : ScriptableObject
	{
		[Serializable]
		public struct Entry
		{
			public LevelTheme Key;

			public TooltipThemeAssets Assets;
		}

		[SerializeField]
		private Entry[] entries;

		[SerializeField]
		[Tooltip("Used when an entry for the requested theme is missing.")]
		private TooltipThemeAssets fallback;

		public TooltipThemeAssets Get(LevelTheme theme)
		{
			return null;
		}
	}
}
