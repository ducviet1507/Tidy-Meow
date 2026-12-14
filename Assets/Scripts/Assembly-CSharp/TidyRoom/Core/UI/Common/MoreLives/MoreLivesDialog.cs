using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using TidyRoom.Analytics;
using TidyRoom.Core.Managers;
using TidyRoom.Scenes.Home.Managers;
using UnityEngine;

namespace TidyRoom.Core.UI.Common.MoreLives
{
	public class MoreLivesDialog : BaseDialog
	{
		private class LivesShow
		{
			public float ShownAt;

			public bool IsClosed;

			public bool IsRewarded;

			public bool IsLifeUnclaimed;

			public bool IsDone;
		}

		[CompilerGenerated]
		private sealed class _003CAddLivesAnimationRoutine_003Ed__54 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public MoreLivesDialog _003C_003E4__this;

			private HomeInputManager _003CmainSceneInputManager_003E5__2;

			private GameObject _003CheartIcon_003E5__3;

			private Transform _003CtargetTransform_003E5__4;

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
			public _003CAddLivesAnimationRoutine_003Ed__54(int _003C_003E1__state)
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

		[SerializeField]
		private Transform foregroundTransform;

		[SerializeField]
		private Transform plusOneHeartIconTransform;

		[SerializeField]
		private TextMeshPro livesText;

		[SerializeField]
		private TextMeshPro fullText;

		[SerializeField]
		private GameObject timerParent;

		[SerializeField]
		private TextMeshPro livesTimerMinutesText;

		[SerializeField]
		private TextMeshPro livesTimerSecondsText;

		[SerializeField]
		private TextMeshPro refillPriceText;

		[SerializeField]
		private CustomButton refillButton;

		[SerializeField]
		private Transform watchAdButton;

		[SerializeField]
		private LateRewardSpinner watchAdSpinner;

		[SerializeField]
		private GameObject heartIconPrefab;

		[SerializeField]
		private AnimationCurve scaleCurve;

		private const string LogTag = "[MoreLivesDialog]";

		private const float MaxPendingSeconds = 120f;

		private LivesShow _show;

		private LivesShow _previousShow;

		private RewardedAdUnit _rewardedAdUnit;

		private InventoryManager _inventoryManager;

		private RemoteConfigManager _remoteConfigManager;

		private AdManager _adManager;

		private DialogManager _dialogManager;

		private SceneChangeManager _sceneChangeManager;

		private AnalyticsManager _analyticsManager;

		private bool ShouldUpdate => false;

		private ConfigData BasicConfigData => null;

		private LivesShow RewardShow => null;

		private bool IsWaitingForLateReward => false;

		protected override void Awake()
		{
		}

		private void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		private void UpdateActiveButton(int amount, int deltaAmount)
		{
		}

		public void UpdateLifeAmount(int amount, int deltaAmount)
		{
		}

		public void UpdateLifeTimer(int timeLeft)
		{
		}

		private void Refill()
		{
		}

		private void DropPreviousShow(string reason)
		{
		}

		private void OnAdDisplayed()
		{
		}

		private void OnAdRewardReceived()
		{
		}

		private void OnAdClosed(bool rewardReceived)
		{
		}

		private void ClaimLife(LivesShow show)
		{
		}

		private void ClaimLifeWithoutAnimation(LivesShow show, string reason)
		{
		}

		private void UpdatePendingShow()
		{
		}

		public void OnRefillButtonClicked()
		{
		}

		public override void Close()
		{
		}

		private bool IsAdPending(string source)
		{
			return false;
		}

		public void OnWatchAdButtonClicked()
		{
		}

		private void ShowFloatingText(string message)
		{
		}

		protected void Update()
		{
		}

		public override void Show(bool isInstant = false, Action onClose = null)
		{
		}

		[IteratorStateMachine(typeof(_003CAddLivesAnimationRoutine_003Ed__54))]
		private IEnumerator AddLivesAnimationRoutine()
		{
			return null;
		}

		private void PlayHitParticle(Transform rewardTargetTransform)
		{
		}

		public override void Hide()
		{
		}
	}
}
