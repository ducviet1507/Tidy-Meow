using TMPro;
using TidyRoom.Core.UI.Theming;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Theme
{
	public class PageThemeModifier : AThemedElement
	{
		[SerializeField]
		private HomeThemeSet themeSet;

		[SerializeField]
		private SpriteRenderer[] backgrounds;

		[SerializeField]
		private SpriteRenderer[] backgroundPatterns;

		[SerializeField]
		private SpriteRenderer[] headerBases;

		[SerializeField]
		private TextMeshPro[] headerTexts;

		[SerializeField]
		private SpriteRenderer[] panelBackgrounds;

		[SerializeField]
		private SpriteRenderer[] panelDividers;

		[SerializeField]
		private SpriteRenderer[] tabBackgrounds;

		[SerializeField]
		private SpriteRenderer[] tabButtonsActive;

		[SerializeField]
		private SpriteRenderer[] tabButtonsInactive;

		[SerializeField]
		private SpriteRenderer[] tabLines;

		[SerializeField]
		private TextMeshPro[] tabInactiveTexts;

		[SerializeField]
		private TextMeshPro[] bodyMaterialTexts;

		[SerializeField]
		private TextMeshPro[] bodyColorTexts;

		[SerializeField]
		private SpriteRenderer[] settingsNotificationButtonBackgrounds;

		[SerializeField]
		private SpriteRenderer[] settingsNotificationButtons;

		[SerializeField]
		private TextMeshPro[] settingsTexts;

		public override void Modify(LevelTheme theme)
		{
		}
	}
}
