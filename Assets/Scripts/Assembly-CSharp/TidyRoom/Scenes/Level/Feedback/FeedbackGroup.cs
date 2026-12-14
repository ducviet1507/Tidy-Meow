using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Feedback
{
	public class FeedbackGroup
	{
		public readonly Transform Transform;

		private readonly List<(SpriteRenderer Renderer, Color Color)> _sprites;

		private readonly List<(TMP_Text Text, float Alpha)> _texts;

		private float _alpha;

		public GameObject GameObject => null;

		public float Alpha
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public FeedbackGroup(Transform transform)
		{
		}

		public SpriteRenderer Add(SpriteRenderer renderer)
		{
			return null;
		}

		public T AddText<T>(T text) where T : TMP_Text
		{
			return null;
		}

		public void SetBaseColor(SpriteRenderer renderer, Color color)
		{
		}

		public Tween Fade(float to, float duration)
		{
			return null;
		}

		public T ReleaseOnComplete<T>(T tween) where T : Tween
		{
			return null;
		}

		public void SetTween(Tween tween)
		{
		}

		public void Release()
		{
		}
	}
}
