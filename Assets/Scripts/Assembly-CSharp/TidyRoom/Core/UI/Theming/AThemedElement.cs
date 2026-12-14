using TMPro;
using UnityEngine;

namespace TidyRoom.Core.UI.Theming
{
	public abstract class AThemedElement : MonoBehaviour, IThemedElement
	{
		protected virtual void OnEnable()
		{
		}

		protected virtual void OnDisable()
		{
		}

		private void OnThemeChanged(LevelTheme theme)
		{
		}

		protected static void ApplyTextColor(TextMeshPro[] texts, Color color)
		{
		}

		protected static void ApplySprites(SpriteRenderer[] renderers, Sprite sprite)
		{
		}

		protected static void ApplySpriteColors(SpriteRenderer[] renderers, Color color)
		{
		}

		protected static void ApplySpriteColor(SpriteRenderer[] renderers, Color color)
		{
		}

		protected static void ApplySprite(SpriteRenderer renderer, Sprite sprite)
		{
		}

		protected static void ApplyFontMaterial(TextMeshPro[] texts, Material material)
		{
		}

		protected static void ApplyFontColor(TextMeshPro[] texts, Color color)
		{
		}

		protected static void ApplyFontMaterial(TextMeshPro text, Material material)
		{
		}

		protected void PreviewTheme(LevelTheme theme)
		{
		}

		public abstract void Modify(LevelTheme theme);
	}
}
