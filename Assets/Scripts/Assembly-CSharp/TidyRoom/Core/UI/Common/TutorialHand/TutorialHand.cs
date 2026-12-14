using DG.Tweening;
using UnityEngine;

namespace TidyRoom.Core.UI.Common.TutorialHand
{
	public class TutorialHand : MonoBehaviour
	{
		public SpriteRenderer SpriteRenderer;

		public SpriteRenderer ShadowSpriteRenderer;

		private Sequence _sequence;

		private const float ShadowAlpha = 0.23529412f;

		private const float ShadowDistance = 0.15f;

		private void OnDestroy()
		{
		}

		private void OnDisable()
		{
		}

		private void OnEnable()
		{
		}

		public void Play()
		{
		}

		public void SetSortingLayer(int layerId, int order)
		{
		}

		public void SetupDragAnimation(Vector3 startPosition, Vector3 endPosition, float dragTime = 1f, int direction = 3)
		{
		}

		public void SetupTouchAnimation(Vector3 startPosition, float holdTime = 0f, int direction = 3)
		{
		}

		private Vector3 GetTouchOffset(int direction)
		{
			return default(Vector3);
		}

		public void SetAlpha(float alpha)
		{
		}

		private void SetDirection(int direction)
		{
		}
	}
}
