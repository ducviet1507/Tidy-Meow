using TMPro;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Feedback.Features
{
	public class OnFireFeedback
	{
		private static readonly string[] WordTerms;

		private const string LogTag = "[OnFireFeedback]";

		private const float FontSize = 5.4f;

		private const float StartOffset = 0.35f;

		private const float Rise = 0.3f;

		private const float SlamScale = 1.3f;

		private const float FlashSize = 2.4f;

		private const float WordEnd = 1.3f;

		private const int EmberCount = 16;

		private const float TongueInterval = 0.03f;

		private static readonly int FireBoundsId;

		private static readonly int GlowLayerId;

		private static readonly Color[] EmberColors;

		private readonly LevelFeedbackFx _fx;

		private readonly Material _faceMaterial;

		private readonly Material _glowMaterial;

		private int _chain;

		private float _lastTapTime;

		private int _lastWord;

		public OnFireFeedback(LevelFeedbackFx fx)
		{
		}

		public bool OnItemPicked(Vector3 position, bool isMatch)
		{
			return false;
		}

		public void Preview()
		{
		}

		private void Show(Vector3 itemPosition)
		{
		}

		private TextMeshPro WordCopy(FeedbackGroup group, Transform parent, string name, string word, Material material, int order)
		{
			return null;
		}

		private float Embers(Transform parent, float halfWidth)
		{
			return 0f;
		}

		private void FlameTongues(FeedbackGroup group, Transform word, Bounds bounds)
		{
		}

		private void FlameTongue(Transform parent, Bounds bounds)
		{
		}
	}
}
