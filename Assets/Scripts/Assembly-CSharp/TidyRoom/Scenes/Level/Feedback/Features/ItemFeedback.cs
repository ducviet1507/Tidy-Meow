using UnityEngine;

namespace TidyRoom.Scenes.Level.Feedback.Features
{
	public class ItemFeedback
	{
		private const string LogTag = "[ItemFeedback]";

		private static readonly string[] WordTerms;

		private const float EmojiSize = 0.4f;

		private const float EmojiRise = 0.2f;

		private const float EmojiOffset = 0.5f;

		private const float EmojiRewardHitScale = 1.2f;

		private const float ClapLinesSize = 0.13446464f;

		private const float WordFontSize = 4.6f;

		private const float WordOffset = 0.25f;

		private const float WordRise = 0.35f;

		private const float WordFlashSize = 1.6f;

		private const float WordRewardHitScale = 2.6f;

		private const float WordPopScaleX = 1.3f;

		private const float WordPopScaleY = 1.15f;

		private readonly LevelFeedbackFx _fx;

		private bool _isAfterTrayShrink;

		private bool _hasTapped;

		private float _idleTime;

		private float _nextAllowedTime;

		private int _lastPick;

		public int PoolSize => 0;

		public ItemFeedback(LevelFeedbackFx fx)
		{
		}

		public void AddIdleTime(float deltaTime)
		{
		}

		public void OnTrayShrunk()
		{
		}

		public bool OnItemPicked(Vector3 position, bool isMatch, bool isHintClear, bool isAided, bool isTakenByOnFire)
		{
			return false;
		}

		public void Preview(int index)
		{
		}

		private void Show(Vector3 itemPosition, int index)
		{
		}

		private void ShowWord(Vector3 itemPosition, int index)
		{
		}

		private void ShowThumbsUp(Vector3 itemPosition)
		{
		}

		private void ShowClap(Vector3 itemPosition)
		{
		}

		private void EmojiStars(Transform parent, Vector3 localCenter)
		{
		}

		private void SoundLines(Transform hands)
		{
		}
	}
}
