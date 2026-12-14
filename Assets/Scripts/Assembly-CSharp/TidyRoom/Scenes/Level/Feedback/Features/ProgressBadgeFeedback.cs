using DG.Tweening;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Feedback.Features
{
	public class ProgressBadgeFeedback
	{
		private const int StarCount = 5;

		private const float StarRadius = 0.37f;

		private const float StarSize = 0.36f;

		private const float FlashSize = 1f;

		private static readonly Color FlashColor;

		private readonly LevelFeedbackFx _fx;

		private int _nextMilestone;

		private float _shownProgress;

		private ProgressBadgeView _badge;

		private Sequence _sequence;

		public ProgressBadgeFeedback(LevelFeedbackFx fx, float progress)
		{
		}

		public void OnItemLanded(float progress)
		{
		}

		public void Show(float from, float to)
		{
		}
	}
}
