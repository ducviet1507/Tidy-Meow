using TMPro;
using TidyRoom.Core.UI;
using TidyRoom.Core.Utils.Pooling;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Feedback
{
	public class LevelFeedbackPools
	{
		private const int SpritePrewarmCount = 64;

		private const int NodePrewarmCount = 12;

		private const int TextPrewarmCount = 12;

		private const int RewardHitPrewarmCount = 3;

		private const float WarmScale = 0.001f;

		private static readonly string[] ItemWordTerms;

		private static readonly string[] OnFireWordTerms;

		public readonly FxPool<Transform> Nodes;

		public readonly FxPool<SpriteRenderer> Sprites;

		public readonly FxPool<TextMeshPro> Texts;

		public readonly FxPool<UIHitParticle> RewardHits;

		public readonly FxPool<ProgressBadgeView> ProgressBadges;

		public readonly Material OnFireFaceMaterial;

		public readonly Material OnFireGlowMaterial;

		private readonly LevelFeedbackAssets _assets;

		private readonly Transform _root;

		public LevelFeedbackPools(LevelFeedbackAssets assets, Transform parent, int layer, int sortingLayerId)
		{
		}

		public void Prewarm()
		{
		}

		public void Warm(FxWarmup warmup)
		{
		}

		public void WarmProgressBadge(FxWarmup warmup)
		{
		}

		public void ReleaseAll()
		{
		}

		public void Destroy()
		{
		}

		private TextMeshPro CreateText(Transform root)
		{
			return null;
		}

		private static void ResetText(TextMeshPro tmp)
		{
		}

		private static void StopRewardHit(UIHitParticle hit)
		{
		}

		private static T SetLayer<T>(T instance, int layer) where T : Component
		{
			return null;
		}

		private TextMeshPro WarmText(FxWarmup warmup, Vector3 position, string term, Material material)
		{
			return null;
		}

		private void WarmSprite(FxWarmup warmup, Vector3 position, Sprite sprite, Material material)
		{
		}
	}
}
