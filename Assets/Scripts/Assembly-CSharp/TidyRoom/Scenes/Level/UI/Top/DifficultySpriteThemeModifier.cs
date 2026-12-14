using TidyRoom.Core.UI.Theming;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Top
{
	public class DifficultySpriteThemeModifier : AThemedElement
	{
		[SerializeField]
		private SpriteRenderer[] baseSpriteRenderers;

		[SerializeField]
		private Sprite normalBaseSprite;

		[SerializeField]
		private Sprite hardBaseSprite;

		[SerializeField]
		private Sprite superHardBaseSprite;

		public override void Modify(LevelTheme theme)
		{
		}
	}
}
