using System;
using DG.Tweening;
using UnityEngine;

namespace TidyRoom.Core.UI.Collect.CoinCollect
{
	public class CoinView : MonoBehaviour
	{
		public SpriteRenderer SpriteRenderer;

		public SpriteRenderer ShadowSpriteRenderer;

		public Animator Animator;

		private Action _onComplete;

		private static readonly int CoinFlipAnimation;

		public Sequence Init(Vector2 startPosition, Vector2 targetPosition, float flyDuration, Action onComplete)
		{
			return null;
		}

		public void PlayFlipAnimation(float time)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
