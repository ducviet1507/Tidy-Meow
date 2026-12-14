using System;
using System.Collections.Generic;
using AdjustSdk;
using Firebase.Analytics;
using TidyRoom.Backend;
using TidyRoom.Core;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Save;
using TidyRoom.Core.Units;
using TidyRoom.Managers;

namespace TidyRoom.Analytics
{
	public class AnalyticsManager : IManagerUnit, ITickingUnit
	{
		private HashSet<int> _levelCompletionEventCheckpoints;

		private int[] _levelCompletionEventCheckDays;

		private const double SessionLogIntervalSeconds = 300.0;

		private const double SessionLogMaxTickSeconds = 5.0;

		private DateTime _lastSessionTickTime;

		private double _sessionLogElapsedSeconds;

		private int _dayCohort;

		private VersionHelper _versionHelper;

		private SaveManager _saveManager;

		private InventoryManager _inventoryManager;

		private CommandManager _commandManager;

		private AdManager _adManager;

		private AppManager _appManager;

		private HelpshiftManager _helpshiftManager;

		public const int ParameterMaxLength = 100;

		public const int ParameterMaxCount = 25;

		private const string LogTag = "[Analytics]";

		private const string AdjustMaxAdRevenueSource = "applovin_max_sdk";

		private const string AdjustAdidUserProperty = "adjust_adid";

		private const string Astc6x6UserProperty = "astc_6x6_supported";

		private readonly HashSet<string> _missingAdjustTokens;

		private const string EventIdParameter = "E_Id";

		private static readonly Random EventIdRandom;

		private bool _isAppOpenLoggedWithoutAdid;

		private bool _isAdjustAdidResolvedLogged;

		private const int DeviceSignalsMaxPieces = 3;

		private const string AdSlotParameter = "AdUnit";

		private const string AdPlacementParameter = "Placement";

		private const string ServedAdUnitParameter = "served_ad_unit";

		public int Id => 0;

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		private void ResumeHandler()
		{
		}

		private void FocusInHandler()
		{
		}

		private void FocusOutHandler()
		{
		}

		private void LogFocusEvent(bool hasFocus)
		{
		}

		private void LogAppQuitEvent()
		{
		}

		private void OnUserIdChanged(long userId)
		{
		}

		public Dictionary<string, object> GetStandardParameters()
		{
			return null;
		}

		private static long NewEventId()
		{
			return 0L;
		}

		public AdImpressionContext CreateAdImpressionContext(AdUnitId slot, string placement, AdFloorImpression floor)
		{
			return null;
		}

		public IEnumerable<Parameter> ToFirebaseParameters(Dictionary<string, object> paramsDict)
		{
			return null;
		}

		public Dictionary<string, object> GetInventoryParameters()
		{
			return null;
		}

		public Dictionary<string, object> GetCurrentLevelParameters()
		{
			return null;
		}

		public void LogEarnResourceEvent(string resource, int amount, EarnSourceType earnSource, string sourceDetail = null)
		{
		}

		public long LogProgressionEvent(ProgressionStatus progressionStatus, ActiveLevelData activeLevelData, ActiveLevelState state = ActiveLevelState.None, int level = 0, float timeSpent = 0f)
		{
			return 0L;
		}

		public void LogLevelResumeEvent(ActiveLevelData activeLevelData)
		{
		}

		public void LogLevelBasketEntriesEvent(ActiveLevelData activeLevelData, ProgressionStatus progressionStatus, long progressionEventId)
		{
		}

		public void LogSpendResourceEvent(string resource, int amount, SpendSourceType spendSource, string sourceDetail = null)
		{
		}

		private static bool IsBoosterCurrency(string resource)
		{
			return false;
		}

		public void LogEarnBoosterEvent(string resource, int amount, EarnSourceType earnSource, string sourceDetail = null)
		{
		}

		public void LogBoosterTutorialEvent(BoosterType boosterType, string status, int tryCount)
		{
		}

		public void LogSessionEvent()
		{
		}

		public void LogSupportEvent(string source = "Support")
		{
		}

		public void LogLanguageChangeEvent(string fromCode, string toCode)
		{
		}

		public void LogSocialLoginEvent(string socialSignInType, string result, long oldUserId)
		{
		}

		public void LogSocialLogoutEvent(string socialSignInType, long oldUserId)
		{
		}

		public void LogAccountInUseShown(string trigger)
		{
		}

		public void LogAccountTransferEvent(string step, string result, string path = null)
		{
		}

		public void LogDeviceSignalsEvent(List<(string Key, string Value)> signals)
		{
		}

		private static void AddSplitParameter(Dictionary<string, object> eventParams, string key, string value)
		{
		}

		public void LogAdEvent(AdjustEventName adjustEventName, string source, AdUnit adUnit, string status)
		{
		}

		public void LogWatchAdClicked(string source, AdUnit adUnit, string status, string reason, bool isReady, string loadState, bool isAdjustEvent)
		{
		}

		public void LogMidLevelAdEvent(string status, string reason, int levelNumber, float secondsInLevel, float progress, string look, int baskets, int shownInLevel, bool waitForBasket, string trigger, int step, int openSteps)
		{
		}

		public void LogAdLoadFailed(AdUnit adUnit, string maxAdUnitId, MaxSdkBase.ErrorInfo errorInfo, string adFormat, string stage)
		{
		}

		private static string GetFailedNetworkName(MaxSdkBase.WaterfallInfo waterfall)
		{
			return null;
		}

		private static string TruncateParameter(string value)
		{
			return null;
		}

		private static void AddAdSlotParameters(Dictionary<string, object> eventParams, AdUnit adUnit)
		{
		}

		public void LogAdShow(MaxSdkBase.AdInfo adInfo, AdUnit adUnit)
		{
		}

		public void LogAdShowFailed(string adUnitId, string errorCode, string adFormat, AdUnit adUnit)
		{
		}

		public void LogAdShowStale(AdUnit adUnit, string maxAdUnitId, string trigger, double showSeconds)
		{
		}

		public void LogAdClick(MaxSdkBase.AdInfo adInfo, AdUnit adUnit)
		{
		}

		public void LogAdRewardReceived(MaxSdkBase.AdInfo adInfo, AdUnit adUnit)
		{
		}

		public void LogAdImpression(MaxSdkBase.AdInfo adInfo, AdImpressionContext context, string servedAdUnitId)
		{
		}

		private static void TrackAdjustAdRevenue(MaxSdkBase.AdInfo adInfo)
		{
		}

		public void LogBusinessEvent(string currency, decimal price, string offerId, bool isValid, IAPTrigger trigger, string transactionId = null, string specialOfferId = "")
		{
		}

		public void LogPurchaseFailedEvent(string currency, decimal price, string offerId, string trigger, string failureReason, string transactionId = "", string specialOfferId = "")
		{
		}

		public void LogRecoveredPurchaseEvent(string currency, decimal price, string offerId, bool isValid, string trigger, string transactionId = "", string specialOfferId = "")
		{
		}

		public void LogIndeterminatePurchaseResolution(string outcome, double latencySeconds, string offerId, string reason)
		{
		}

		public void LogRestoreEvent(string currency, decimal price, string offerId, bool isValid, string transactionId = null, string receipt = null)
		{
		}

		public void LogRateUsShown(bool status)
		{
		}

		public void LogRoomArtDownloadEvent(string result, int files, int filesFailed, long bytes, int ms, string reason, string trigger, int level, string release)
		{
		}

		public void LogRoomArtLevelEvent(int level, int files, int fromDownload, int fromFallback, int missing, long fallbackBytes, string release)
		{
		}

		public void LogRoomArtErrorEvent(string stage, string file, string error)
		{
		}

		public void LogLevelReleaseArtMissingEvent(string release, IEnumerable<int> levels)
		{
		}

		public void LogUnifiedAdUnitSwitch(bool isRewarded, bool isOn, string trigger, string at)
		{
		}

		public void LogAdFloorSession(bool isRewarded, int slot, int loads, int fills, int noFills, int errors, int violations, int shows, double avgFloor, double avgLoadedEcpm, string anchorSource, int unfloored, string script)
		{
		}

		public void LogAdFloorFilled(AdFloorLoad load, MaxSdkBase.AdInfo adInfo, long answerMs, double sample)
		{
		}

		public void LogAdFloorRejected(AdFloorLoad load, string code, long answerMs, double sample)
		{
		}

		private static Dictionary<string, object> GetAdFloorLoadParameters(AdFloorLoad load, long answerMs, double sample)
		{
			return null;
		}

		private void LogAdFloorLoadEvent(string eventName, Dictionary<string, object> eventParams)
		{
		}

		public void LogAdFloorScriptError(bool isRewarded, string source, string script, string scriptHash, string error, string fallback, string call)
		{
		}

		public void LogAdSdkSessionEvent(string sdk, string reason, float initSeconds, string meticaGroup, string config)
		{
		}

		public void LogAppOpenEvent()
		{
		}

		private void OnAdjustAdidResolved(string adid)
		{
		}

		public void LogABEnter(string abName, string abGroup)
		{
		}

		public void LogABEnterLevelWin(string abName, string abGroup)
		{
		}

		public void LogABEnterLevelLose(string abName, string abGroup)
		{
		}

		private void LogABEnterEvent(AdjustEventName adjustEventName, string abName, string abGroup)
		{
		}

		public void LogFirebaseEvent(string eventName, Dictionary<string, object> eventParams)
		{
		}

		public void LogAdjustEvent(AdjustEventName eventName, Dictionary<string, object> eventParams)
		{
		}

		private void TrackAdjustEvent(AdjustEventName eventName, Dictionary<string, object> eventParams, Action<AdjustEvent> configure)
		{
		}

		private void ReportMissingAdjustToken(AdjustEventName eventName)
		{
		}

		public void ManualUpdate()
		{
		}

		public void LogInterstitialAdShown(AdUnitId adUnitId)
		{
		}
	}
}
