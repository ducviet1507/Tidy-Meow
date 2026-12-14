using TMPro;
using TidyRoom.Core.UI.Theming;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Dialog.LevelWin.Theme
{
	public class LevelWinTagThemeModifier : AThemedElement
	{
		[SerializeField]
		private LevelWinTagThemeSet themeSet;

		[SerializeField]
		private SpriteRenderer tagLeftSpriteRenderer;

		[SerializeField]
		private SpriteRenderer tagRightSpriteRenderer;

		[SerializeField]
		private TextMeshPro rewardsText;

		[SerializeField]
		private TextMeshPro multiplierText;

		[SerializeField]
		private TextMeshPro xText;

		[SerializeField]
		[Tooltip("Optional GameObject to deactivate when the active theme requests hiding the tag.")]
		private GameObject hideTarget;

		public override void Modify(LevelTheme theme)
		{
		}

		private void SetVisible(bool visible)
		{
		}
	}
}
