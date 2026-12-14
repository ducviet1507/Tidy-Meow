using System;
using TMPro;
using TidyRoom.Core.UI.Theming;
using TidyRoom.Scenes.Home.Theme;
using UnityEngine;

namespace TidyRoom.Scenes.Home.NavigationBar.Theme
{
	public class NavigationBarThemeModifier : AThemedElement
	{
		[Serializable]
		public class ButtonRef
		{
			public HomeScenePages Page;

			public SpriteRenderer Icon;

			public SpriteRenderer[] DefaultBaseRenderers;

			public SpriteRenderer[] SelectedBaseRenderers;

			public SpriteRenderer[] FrameRenderers;

			public TextMeshPro Text;
		}

		[SerializeField]
		private HomeThemeSet themeSet;

		[SerializeField]
		private SpriteRenderer[] barBackgrounds;

		[SerializeField]
		private ButtonRef[] buttons;

		public override void Modify(LevelTheme theme)
		{
		}
	}
}
