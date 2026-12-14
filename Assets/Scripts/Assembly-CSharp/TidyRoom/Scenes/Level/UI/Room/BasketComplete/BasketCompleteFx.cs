using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using TidyRoom.Audio;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI;
using TidyRoom.Core.UI.Common;
using TidyRoom.Core.Utils.Pooling;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Room.BasketComplete
{
	public class BasketCompleteFx
	{
		public const int StampOrder = 210;

		private const int FrontOrder = 210;

		private const int RewardHitOrder = 214;

		private const int BurstOrder = 215;

		private const int TwinkleOrder = 216;

		private const int NodePrewarmCount = 1;

		private const int SpritePrewarmCount = 12;

		private const int ParticlePrewarmCount = 1;

		private const float WarmScale = 0.001f;

		public readonly BasketView View;

		public readonly BasketCompleteAssets Assets;

		private readonly AudioManager _audioManager;

		private readonly Transform _root;

		private readonly int _layer;

		private readonly int _sortingLayerId;

		private readonly FxPool<Transform> _nodes;

		private readonly FxPool<SpriteRenderer> _sprites;

		private readonly FxPool<UIHitParticle> _rewardHits;

		private readonly FxPool<ParticleSystem> _bursts;

		private readonly List<Component> _attached;

		private readonly List<(SpriteRenderer Renderer, Color Color)> _fadedSprites;

		private readonly List<(TMP_Text Text, float Alpha)> _fadedTexts;

		private bool _isFadeCaptured;

		private float _alpha;

		private Vector3 _restPosition;

		private Vector3 _center;

		private float _beginViewX;

		private float _localHalfHeight;

		public Vector3 Center => default(Vector3);

		public float Width { get; private set; }

		public float Height { get; private set; }

		public BasketCompleteFx(BasketView view)
		{
		}

		public void Prewarm()
		{
		}

		public void Warm(FxWarmup warmup)
		{
		}

		private void Warm(FxWarmup warmup, Sprite sprite, Vector3 position, bool isAdditive)
		{
		}

		private UIHitParticle CreateRewardHit(Transform parent)
		{
			return null;
		}

		private static void SimulateInWorld(GameObject instance)
		{
		}

		private static void StopRewardHit(UIHitParticle hit)
		{
		}

		public void Begin()
		{
		}

		public Sequence Squash(Vector3 scale, float duration, Ease ease)
		{
			return null;
		}

		public Sequence DropLid(float height, float duration, Ease ease)
		{
			return null;
		}

		public static void PlayHaptic()
		{
		}

		public void PlaySound(AudioClipType type)
		{
		}

		public void Stop()
		{
		}

		public void RestoreBasket()
		{
		}

		public Sequence Sequence()
		{
			return null;
		}

		public SpriteRenderer Sprite(Sprite sprite, Vector3 position, float size, int order, bool isAdditive = false)
		{
			return null;
		}

		public SpriteRenderer Sprite(Transform parent, Sprite sprite, Vector3 position, float size, int order, bool isAdditive = false)
		{
			return null;
		}

		public Transform AttachGroup(string name, Vector3 position)
		{
			return null;
		}

		public void FlashSprite(MirroredSprite source, float peak, float duration, int order)
		{
		}

		public void FlashSprite(SpriteRenderer source, float peak, float duration, int order)
		{
		}

		private void ReleaseAttached(Component attached)
		{
		}

		public void Burst(float rewardHitScale)
		{
		}

		private void RewardHit(float scale)
		{
		}

		private void PlayBurst()
		{
		}

		public void Twinkle(Vector3 position, int count, float radius, float size)
		{
		}

		public Tween FadeBasket(float to, float duration)
		{
			return null;
		}

		private void SetBasketAlpha(float alpha)
		{
		}
	}
}
