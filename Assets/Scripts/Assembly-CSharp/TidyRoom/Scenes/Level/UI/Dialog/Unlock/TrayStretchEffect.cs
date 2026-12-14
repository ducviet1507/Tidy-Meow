using DG.Tweening;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Dialog.Unlock
{
	public class TrayStretchEffect : MonoBehaviour
	{
		public SpriteRenderer TrayLeft;

		public SpriteRenderer TrayRight;

		public Transform NewSlot;

		public SpriteRenderer Burst;

		public SpriteRenderer[] Streaks;

		public SpriteRenderer[] Confetti;

		public Transform Badge;

		public float SlotSpacing;

		public float BurstScale;

		private const float Instant = 0.001f;

		private const float Stretch = 0.35f;

		private const float Pop = 0.62f;

		private const float Shrink = 2.7f;

		private Sequence _loop;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private Sequence CreateLoop()
		{
			return null;
		}

		private static Tween Width(SpriteRenderer half, float width, float duration)
		{
			return null;
		}
	}
}
