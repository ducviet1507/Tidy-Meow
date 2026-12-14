using TMPro;
using UnityEngine;

namespace TidyRoom.Core.UI.Theming
{
	public class DialogThemeModifier : AThemedElement
	{
		[SerializeField]
		private DialogThemeSet themeSet;

		[SerializeField]
		private SpriteRenderer[] backgrounds;

		[SerializeField]
		private SpriteRenderer[] backgroundLights;

		[SerializeField]
		private SpriteRenderer[] backgroundDarks;

		[SerializeField]
		private SpriteRenderer[] ribbons;

		[SerializeField]
		private SpriteRenderer[] bigButtonFrames;

		[SerializeField]
		private SpriteRenderer[] smallButtonFrames;

		[SerializeField]
		private SpriteRenderer[] squareButtonFrames;

		[SerializeField]
		private SpriteRenderer[] closeButtonFrames;

		[SerializeField]
		private TextMeshPro[] fontMaterialTexts;

		[SerializeField]
		private TextMeshPro[] fontColorTexts;

		[SerializeField]
		private SpriteRenderer blackout;

		[SerializeField]
		private bool overrideBlackoutColor;

		public override void Modify(LevelTheme theme)
		{
		}
	}
}
