using TMPro;
using TidyRoom.Core.UI.Theme;
using TidyRoom.Core.UI.Theming;
using UnityEngine;

namespace TidyRoom.Core.UI.Tooltip
{
	public class TooltipThemeModifier : AThemedElement
	{
		[SerializeField]
		private TooltipThemeSet themeSet;

		[SerializeField]
		private SpriteRenderer[] tooltipBackgroundSpriteRenderers;

		[SerializeField]
		private SpriteRenderer tooltipTopArrowSpriteRenderer;

		[SerializeField]
		private SpriteRenderer tooltipBottomArrowSpriteRenderer;

		[SerializeField]
		private SpriteRenderer tooltipSideArrowSpriteRenderer;

		[SerializeField]
		private SpriteRenderer[] tooltipIconShadows;

		[SerializeField]
		private TextMeshPro tooltipText;

		public override void Modify(LevelTheme theme)
		{
		}

		public void Apply(TooltipThemeAssets assets)
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnEnable()
		{
		}
	}
}
