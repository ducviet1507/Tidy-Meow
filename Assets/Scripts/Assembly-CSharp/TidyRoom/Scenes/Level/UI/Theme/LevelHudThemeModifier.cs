using TMPro;
using TidyRoom.Core.UI.Theming;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Theme
{
	public class LevelHudThemeModifier : AThemedElement
	{
		[SerializeField]
		private LevelHudThemeSet themeSet;

		[SerializeField]
		private SpriteRenderer[] livesBackgrounds;

		[SerializeField]
		private SpriteRenderer[] pauseButtonBackgrounds;

		[SerializeField]
		private SpriteRenderer levelNumberBackground;

		[SerializeField]
		private TextMeshPro levelNumberText;

		[SerializeField]
		private SpriteRenderer boosterBackground;

		public override void Modify(LevelTheme theme)
		{
		}
	}
}
