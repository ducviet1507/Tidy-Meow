using DG.Tweening;
using TidyRoom.Analytics;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Units;
using TidyRoom.Scenes.Level.Context;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Scenes.Level.MidLevelAd
{
	public class MidLevelAdManager : IManagerUnit, IInitializableUnit, ITickingUnit
	{
		private enum State
		{
			Waiting = 0,
			Countdown = 1,
			AdShowing = 2,
			Gift = 3
		}

		private const string LogTag = "[MidLevelAdManager]";

		private const string BadgePath = "MidLevelAdBadge";

		private const string GiftCoverPath = "MidLevelAdGiftCover";

		private const string GiftTitleTerm = "MID_LEVEL_AD_GIFT_TITLE";

		private const float CheckIntervalSeconds = 1f;

		private const float RetryAfterCancelSeconds = 3f;

		private const float RetryAfterShowFailSeconds = 10f;

		private const float AdCloseTimeoutSeconds = 120f;

		private const float MaxCountedFrameSeconds = 0.1f;

		private const int NoBasketFrame = -2;

		private const string FreezeDialog = "dialog";

		private const string FreezePaused = "paused";

		private const string FreezeLevelFail = "level_fail";

		private static readonly InterstitialAdConfig DefaultConfig;

		private LevelSceneContext _levelSceneContext;

		private LevelManager _levelManager;

		private LevelTimeManager _levelTimeManager;

		private GameStateManager _gameStateManager;

		private CollectManager _collectManager;

		private LevelTutorialManager _tutorialManager;

		private LevelHintManager _hintManager;

		private LevelBoosterManager _boosterManager;

		private AdManager _adManager;

		private AnalyticsManager _analyticsManager;

		private FlowManager _flowManager;

		private InventoryManager _inventoryManager;

		private LevelStateSaveManager _levelStateSaveManager;

		private State _state;

		private InterstitialAdConfig _config;

		private string _configBlocker;

		private bool _configForced;

		private bool _isRoundActive;

		private int _shownThisAttempt;

		private int _giftsThisAttempt;

		private float _lastShownPlayTime;

		private bool _isForced;

		private bool _isLevelHeld;

		private bool _isFrozen;

		private bool _isAtZero;

		private float _nextCheckTime;

		private float _retryUntil;

		private int _lastBasketFrame;

		private float[] _steps;

		private int _usedSteps;

		private bool _isProgressTrigger;

		private bool _isDue;

		private float _adShowingSeconds;

		private bool _isAdDisplayed;

		private MidLevelAdBadgeView _badge;

		private InventoryPackage _giftPackage;

		private int _unclaimedBeforeGift;

		private GenericRewardAnimationView _giftView;

		private MidLevelAdGiftCover _giftCover;

		private Coroutine _giftRoutine;

		private float _giftSeconds;

		private Tween _tween;

		private InterstitialAdUnit _adUnit;

		public int Id => 0;

		private InterstitialAdConfig Config => null;

		private int LevelNumber => 0;

		public int GiftsThisAttempt => 0;

		private bool CanGift => false;

		public void Bind()
		{
		}

		public void Initialize()
		{
		}

		public void Clear()
		{
		}

		public void ManualUpdate()
		{
		}

		public string TriggerNow()
		{
			return null;
		}

		private void OnRoundStarted()
		{
		}

		private void OnBasketCompleted()
		{
		}

		private void OnRoundCleared()
		{
		}

		private void OnLevelSceneDeactivated()
		{
		}

		private void ReadConfig()
		{
		}

		private void EnsureBadge()
		{
		}

		private void EnsureGiftCover()
		{
		}

		public void RestoreGifts(int count)
		{
		}

		private static T Create<T>(T prefab, Component hud) where T : Component
		{
			return null;
		}

		private string TryStartCountdown(bool isForced)
		{
			return null;
		}

		private void EndWait(string reason)
		{
		}

		private string GetPlayBlocker(bool isStarting)
		{
			return null;
		}

		private string GetEndBlocker()
		{
			return null;
		}

		private static bool IsFreezeReason(string reason)
		{
			return false;
		}

		private string GetFreezeReason()
		{
			return null;
		}

		private string GetRunBlocker(bool isStarting)
		{
			return null;
		}

		private string GetTimingBlocker()
		{
			return null;
		}

		private string GetAdBlocker()
		{
			return null;
		}

		private void StartCountdown(bool isForced)
		{
		}

		private void CancelCountdown(string reason)
		{
		}

		private void HideViews()
		{
		}

		private void HideBadge()
		{
		}

		private void UpdateCountdown()
		{
		}

		private void SetFrozen(string reason)
		{
		}

		private void OnCountdownZero()
		{
		}

		private void ShowAd()
		{
		}

		private void OnAdDisplayed()
		{
		}

		private void OnAdClosed()
		{
		}

		private void EndShow(string reason)
		{
		}

		private void Gift()
		{
		}

		private void PlayGift()
		{
		}

		private void OnGiftDone()
		{
		}

		private void FinishGift()
		{
		}

		private void StopGift(bool isClaiming)
		{
		}

		private void UnsubscribeAd()
		{
		}

		private void EndAd()
		{
		}

		private void HoldLevel()
		{
		}

		private void ReleaseLevel()
		{
		}

		private static Vector3 ScreenCenter(float inFrontOfHud)
		{
			return default(Vector3);
		}

		private static Vector2 ScreenSize()
		{
			return default(Vector2);
		}

		private static float ScreenLeftEdge()
		{
			return 0f;
		}

		private int ReachedSteps()
		{
			return 0;
		}

		private void LogEvent(string status, string reason)
		{
		}
	}
}
