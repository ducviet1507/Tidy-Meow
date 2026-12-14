using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TMPro;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Save;
using TidyRoom.Core.UI.Collect.CoinCollect;
using TidyRoom.Core.UI.Shop;
using TidyRoom.Core.Utils.Text;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Core.Inventory
{
	public class GenericRewardAnimationView : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass34_0
		{
			public CoinCollectAnimation animationObject;

			public CoinsButton target;

			internal bool _003CPlayCoinCollectAnimation_003Eb__0()
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003CPlayAnimationRoutine_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GenericRewardAnimationView _003C_003E4__this;

			public Action onComplete;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CPlayAnimationRoutine_003Ed__28(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CPlayCoinCollectAnimation_003Ed__34 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Vector3 startPosition;

			public int amount;

			private _003C_003Ec__DisplayClass34_0 _003C_003E8__1;

			public GenericRewardAnimationView _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CPlayCoinCollectAnimation_003Ed__34(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		public SpriteRenderer Background;

		public TextMeshPro TapToText;

		public GenericRewardPositionHelper PositionHelper;

		public CurvedTextAnimator TitleAnimator;

		public SpriteRenderer TitleSpriteRenderer;

		public Transform CustomTitleContainer;

		public TextMeshPro DescriptionText;

		public TextMeshPro SecondaryDescriptionText;

		public GenericRewardView CoinRewardView;

		public GenericRewardView LifeRewardView;

		private Vector3 _startPosition;

		private Vector3 _startScale;

		private InventoryPackage _package;

		private List<Transform> _rewardPositions;

		private List<GenericRewardView> _rewardViews;

		private List<CurrencyType> _rewards;

		private InventoryAssets _assets;

		private Coroutine _coinCollectAnimation;

		private GameObject _instantiatedCustomTitle;

		private bool _shouldFadeBackground;

		private AudioManager _audioManager;

		private InventoryManager _inventoryManager;

		private ItemFactory _itemFactory;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void Init(GenericRewardAnimationConfig config, InventoryPackage rewards)
		{
		}

		private void ApplyConfig(GenericRewardAnimationConfig config)
		{
		}

		private void InitInternal(GenericRewardAnimationConfig config, InventoryPackage rewards)
		{
		}

		[IteratorStateMachine(typeof(_003CPlayAnimationRoutine_003Ed__28))]
		public IEnumerator PlayAnimationRoutine(Action onComplete = null)
		{
			return null;
		}

		public Transform GetRewardTargetTransform(GenericRewardView rewardView)
		{
			return null;
		}

		public Tween PlayClaimAnimation()
		{
			return null;
		}

		private Tween PlayDisappearAnimation()
		{
			return null;
		}

		private Tween PlayFlyAnimation()
		{
			return null;
		}

		private void PlayHitParticle(Transform rewardTargetTransform, bool bounceTarget = false)
		{
		}

		[IteratorStateMachine(typeof(_003CPlayCoinCollectAnimation_003Ed__34))]
		private IEnumerator PlayCoinCollectAnimation(Vector3 startPosition, int amount)
		{
			return null;
		}
	}
}
