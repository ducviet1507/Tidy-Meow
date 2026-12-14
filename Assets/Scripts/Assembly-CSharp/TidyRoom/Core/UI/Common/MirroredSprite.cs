using DG.Tweening;
using UnityEngine;

namespace TidyRoom.Core.UI.Common
{
	public class MirroredSprite : MonoBehaviour
	{
		[SerializeField]
		private SpriteRenderer left;

		[SerializeField]
		private SpriteRenderer right;

		[Tooltip("The whole drawn size, both halves together, in this object's units.")]
		[SerializeField]
		private Vector2 size;

		public Vector2 Size
		{
			get
			{
				return default(Vector2);
			}
			set
			{
			}
		}

		public Vector2 ArtSize => default(Vector2);

		public SpriteRenderer Left => null;

		public SpriteRenderer Right => null;

		public Bounds Bounds => default(Bounds);

		public Color Color
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Tween DOColor(Color color, float duration)
		{
			return null;
		}

		public Tween DOFade(float alpha, float duration)
		{
			return null;
		}

		private void OnValidate()
		{
		}

		private void Apply()
		{
		}
	}
}
