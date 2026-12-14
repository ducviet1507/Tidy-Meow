using TidyRoom.Core.UI.Theming;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Top
{
	public class DifficultyColorThemeModifier : AThemedElement
	{
		[SerializeField]
		private SpriteRenderer[] spriteRenderers;

		[SerializeField]
		private Color normalColor;

		[SerializeField]
		private Color hardColor;

		[SerializeField]
		private Color superHardColor;

		public override void Modify(LevelTheme theme)
		{
		}
	}
}
