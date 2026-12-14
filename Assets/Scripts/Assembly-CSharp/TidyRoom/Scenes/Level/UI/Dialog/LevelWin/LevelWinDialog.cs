using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TMPro;
using TidyRoom.Analytics;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI;
using TidyRoom.Core.UI.Common;
using TidyRoom.Core.Utils.Text;
using TidyRoom.Managers;
using TidyRoom.Scenes.Level.Managers;
using TidyRoom.Scenes.Level.UI.LevelWin;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Dialog.LevelWin
{
	public class LevelWinDialog : BaseDialog
	{
		private class DoubleCoinsShow
		{
			public int Coins;

			public int Win;

			public bool IsRewarded;

			public bool IsClosed;
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass60_0
		{
			public Sequence logoSequence;

			public float logoTimeLimit;

			internal bool _003CAutoSkip_003Eb__0()
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003CAutoSkip_003Ed__60 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelWinDialog _003C_003E4__this;

			private _003C_003Ec__DisplayClass60_0 _003C_003E8__1;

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
			public _003CAutoSkip_003Ed__60(int _003C_003E1__state)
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

		private const string LogTag = "[LevelWinDialog]";

		private const string WatchSource = "LevelWinDialog";

		private const float RewardedDisplayTimeoutSeconds = 15f;

		private const float LogoWaitMarginSeconds = 1f;

		[SerializeField]
		private Transform logoAnimationRoot;

		[Tooltip("Scale of the logo root while the win logo animation plays")]
		[SerializeField]
		private float logoScale;

		[SerializeField]
		private LevelWinLogoView logoView;

		[SerializeField]
		private CurvedTextAnimator textAnimator;

		[SerializeField]
		private GameObject coinRoot;

		[SerializeField]
		private GameObject coinIcon;

		[SerializeField]
		private TextMeshPro coinAmountText;

		[SerializeField]
		private TextMeshPro doubleCoinAmountText;

		[SerializeField]
		private LevelWinDialogMultiplierTag dialogMultiplierTag;

		[SerializeField]
		private ParticleSystem confettiParticleLeft;

		[SerializeField]
		private ParticleSystem confettiParticleRight;

		[SerializeField]
		private Transform doubleRewardRoot;

		[SerializeField]
		private Transform doubleRewardButton;

		[SerializeField]
		private Transform singleButtonRoot;

		[SerializeField]
		private CustomButton[] buttons;

		private Material _blackoutMaterial;

		private Coroutine _autoSkipCoroutine;

		private bool _canSkip;

		private bool _canContinue;

		private bool _autoSkipped;

		private int _baseCoinCount;

		private int _coinCount;

		private int _totalCoinCount;

		private LevelManager _levelManager;

		private InventoryManager _inventoryManager;

		private SceneChangeManager _sceneChangeManager;

		private AnalyticsManager _analyticsManager;

		private AdManager _adManager;

		private AudioManager _audioManager;

		private SaveManager _saveManager;

		private FlowManager _flowManager;

		private LoadingManager _loadingManager;

		private RemoteConfigManager _remoteConfigManager;

		private AppManager _appManager;

		private Sequence _rewardSequence;

		private RewardedAdUnit _rewardedAd;

		private InterstitialAdUnit _interstitialAd;

		private AdUnit _pendingAd;

		private PendingAdFallback _adFallback;

		private DoubleCoinsShow _rewardShow;

		private DoubleCoinsShow _previousRewardShow;

		private int _win;

		private bool _isDoubleCoinsRewarded;

		private bool _hasLeft;

		private bool _isLoadingShown;

		private ItemFactory _itemFactory;

		private Vector3 _tagStartLocalPosition;

		private Vector3 _tagStartLocalScale;

		private ConfigData ConfigData => null;

		private DoubleCoinsShow RewardShow => null;

		protected override void Awake()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void Init(int baseCoinCount, int coinCount)
		{
		}

		public override void Show(bool isInstant = false, Action onClose = null)
		{
		}

		private void PlayCoinCountParticles()
		{
		}

		[IteratorStateMachine(typeof(_003CAutoSkip_003Ed__60))]
		private IEnumerator AutoSkip()
		{
			return null;
		}

		public void OnLogoClicked()
		{
		}

		public void OnContinueClick()
		{
		}

		public void OnDoubleCoinClicked()
		{
		}

		public override void Close()
		{
		}

		private bool IsAdPending(string source)
		{
			return false;
		}

		private bool TryShowAd(AdUnit adUnit, string placement, AdjustEventName watchEvent)
		{
			return false;
		}

		private void SubscribePendingAd(float displayTimeoutSeconds)
		{
		}

		private void UnsubscribePendingAd()
		{
		}

		private void DropPendingAd(string reason)
		{
		}

		public override void Hide()
		{
		}

		private void RunPendingAction(string reason, bool isClose)
		{
		}

		private void OnInterstitialClosed()
		{
		}

		private void OnDoubleCoinsReward()
		{
		}

		private void OnDoubleCoinsClosed(bool rewardReceived)
		{
		}

		private void OnPendingAdDisplayed()
		{
		}

		private void Update()
		{
		}

		private void SwitchToHomeScene(bool hideLoading = false)
		{
		}
	}
}
