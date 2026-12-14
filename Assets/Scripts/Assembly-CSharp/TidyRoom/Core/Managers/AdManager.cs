using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Metica.Ads;
using Newtonsoft.Json.Linq;
using Proto.TidyRoom.Backend;
using TidyRoom.Analytics;
using TidyRoom.Backend;
using TidyRoom.Core.Save;
using TidyRoom.Core.UI.Common;
using TidyRoom.Core.Units;
using TidyRoom.Managers;
using TidyRoom.Marketing;
using UnityEngine;

namespace TidyRoom.Core.Managers
{
	public class AdManager : IManagerUnit, IInitializableUnit
	{
		private sealed class FloorFormatState
		{
			public readonly bool IsRewarded;

			public readonly AdFloorHistory History;

			public bool IsActive;

			public string Source;

			public List<AdFloorSlot> Slots;

			public int SessionShowCount;

			public int SessionExactCount;

			public FloorScriptChoice Script;

			public readonly HashSet<string> BrokenScripts;

			public int ScriptTimeoutsInARow;

			public readonly List<AdFloorScriptCall> ScriptCalls;

			public readonly List<AdFloorScriptCall> UpdateCalls;

			public readonly HashSet<string> BrokenUpdates;

			public int UpdateTimeoutsInARow;

			public readonly Dictionary<string, int> UpdateRebuilds;

			public bool HasSlot0Answered;

			public FloorFormatState(bool isRewarded)
			{
			}
		}

		private sealed class FloorSlotStats
		{
			public int Loads;

			public int Fills;

			public int NoFills;

			public int Errors;

			public int Violations;

			public int Shows;

			public double FloorSum;

			public double LoadedEcpmSum;

			public int LoadedEcpmCount;

			public string LastAnchorSource;

			public int Unfloored;

			public string LastScript;
		}

		private sealed class FloorScriptChoice
		{
			public AdFloorScript Script;

			public string Source;

			public string ParamsJson;

			public string Name => null;

			public string Hash8 => null;

			public string Describe => null;

			public string BrokenKey => null;
		}

		private sealed class MeticaFormatState
		{
			public string InFlightLoadUnitId;

			public string LatestShowUnitId;

			public readonly ConcurrentDictionary<string, string> ShowUnitIds;
		}

		private readonly struct RewardedShowAttempt
		{
			public readonly AdNotReadyReason Reason;

			public readonly bool IsReady;

			public readonly AdLoadState LoadState;

			public readonly AdLoadFailure LoadFailure;

			public RewardedShowAttempt(AdNotReadyReason reason, bool isReady, AdLoadState loadState, AdLoadFailure loadFailure)
			{
				Reason = default(AdNotReadyReason);
				IsReady = false;
				LoadState = default(AdLoadState);
				LoadFailure = default(AdLoadFailure);
			}
		}

		private enum InterstitialGate
		{
			LevelEnd = 0,
			MidLevel = 1,
			Forced = 2
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCloseIfNoLateReward_003Ed__226 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public AdManager _003C_003E4__this;

			public RewardedAdUnit adUnit;

			public int showId;

			public LateRewardSpinner spinner;

			public string networkName;

			private float _003Cwaited_003E5__2;

			private Awaitable.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CDrainFloorScriptUpdates_003Ed__128 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public AdManager _003C_003E4__this;

			private Awaitable.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CLoadFloorSlotAfterDelay_003Ed__74 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public double seconds;

			public AdManager _003C_003E4__this;

			public AdFloorSlot slot;

			public int timerId;

			public AdFloorSlotState waitState;

			private TaskAwaiter _003C_003Eu__1;

			private MainThreadAwaitable _003C_003Eu__2;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CRecordAdRevenueOnMainThread_003Ed__376 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public AdManager _003C_003E4__this;

			public string adUnitId;

			public MaxSdkBase.AdInfo adInfo;

			public AdImpressionContext context;

			private MainThreadAwaitable _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CSaveFloorScriptStatesSoon_003Ed__130 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public AdManager _003C_003E4__this;

			private AdFloorScriptStates _003Cstates_003E5__2;

			private TaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CSyncAdStats_003Ed__369 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public AdManager _003C_003E4__this;

			private TaskAwaiter<UpdateAdStatsResponse> _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CSyncAdStatsAfterDelay_003Ed__366 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public CancellationToken cancellationToken;

			public AdManager _003C_003E4__this;

			private TaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CWaitForConnectivity_003Ed__333 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public AdManager _003C_003E4__this;

			private TaskAwaiter _003C_003Eu__1;

			private MainThreadAwaitable _003C_003Eu__2;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static readonly Regex MaxAdUnitIdRegex;

		private readonly Dictionary<AdUnitId, string> _remoteUnitIds;

		private string _remoteUnitIdsSource;

		private bool _isRemoteUnitIdsParsed;

		private static readonly Dictionary<string, AdUnitId> RemoteUnitIdHistory;

		private readonly Dictionary<AdUnitId, string> _appliedWantedUnitIds;

		private const string FloorLogTag = "[Ad] [Floor]";

		private const string FloorParameterKey = "jC7Fp";

		private const string DisableAutoRetriesKey = "disable_auto_retries";

		private const string DisableBackToBackKey = "disable_back_to_back";

		private static readonly double[] FloorErrorBackoffSeconds;

		private const double FloorLostLoadSeconds = 120.0;

		internal const double FloorStaleShowSeconds = 120.0;

		private const int FloorMaxConsecutiveErrors = 5;

		private const double FloorStopCooldownSeconds = 300.0;

		private const double LoadAnswerSlackMs = 1000.0;

		private static readonly Dictionary<string, bool> FlooredUnitIds;

		private static readonly Dictionary<string, bool> KnownFloorUnitIds;

		private static readonly HashSet<(string UnitId, string Placement)> FloorShownPlacements;

		private readonly FloorFormatState _rewardedFloor;

		private readonly FloorFormatState _interstitialFloor;

		private readonly Dictionary<string, AdFloorSlot> _floorSlotsById;

		private readonly Dictionary<(string UnitId, string Placement), AdUnit> _floorShowSlots;

		private readonly Dictionary<string, AdUnit> _latestFloorShowSlots;

		private readonly Dictionary<(bool IsRewarded, int Index), FloorSlotStats> _floorStats;

		private readonly System.Random _floorRandom;

		private bool _isAppInForeground;

		private AdFloorConfig _floorConfig;

		private string _floorConfigSource;

		private const string FloorScriptsFolder = "ad_floor_scripts";

		private const int FloorScriptCallsKept = 8;

		private const int FloorScriptTimeoutsToBreak = 3;

		private AdFloorScriptStore _floorScripts;

		private readonly Queue<(bool IsRewarded, AdFloorUpdateEvent Event)> _floorUpdateQueue;

		private bool _isFloorUpdateDrainRunning;

		private bool _isFloorStateSaveScheduled;

		private const int FloorScriptUpdateTimeoutsToBreak = 3;

		private const int FloorScriptUpdateRebuildsMax = 3;

		private const string MeticaLogTag = "[Ad] [Metica]";

		private static readonly MeticaFormatState MeticaRewarded;

		private static readonly MeticaFormatState MeticaInterstitial;

		public const string AdBlockedTerm = "AD_BLOCKED_BY_NETWORK";

		private readonly Dictionary<AdUnitId, RewardedShowAttempt> _lastRewardedShowAttempts;

		private DialogManager _dialogManager;

		private static readonly string[] AppLovinHosts;

		private static readonly string[] BlockedAnswers;

		private const float MaxCountedFrameSeconds = 0.1f;

		public const AdUnitId SharedRewardedUnit = AdUnitId.EgoRewardedAd;

		public const AdUnitId SharedInterstitialUnit = AdUnitId.LevelEndInterstitialAd;

		private const string RewardedKey = "Rewarded";

		private const string InterstitialKey = "Interstitial";

		private string _rewardedUnifiedSource;

		private string _interstitialUnifiedSource;

		private readonly Dictionary<(AdUnit SharedUnit, string Placement), AdUnit> _sharedShowSlots;

		public const string NoAdsOfferId = "tidyroom.noadsoffer1";

		public static readonly string[] NoAdsBundleOfferIds;

		public const string FirstInterstitialShownKey = "FIRST_INTERSTITIAL_SHOWN";

		public const string FirstRewardedCpmLoggedKey = "FIRST_REWARDED_CPM_LOGGED";

		private DateTime _lastAdShownTime;

		private DateTime _lastInterstitialClosedTime;

		private const float AdStatsSyncDelaySeconds = 5f;

		private CancellationTokenSource _adStatsSyncCancellationTokenSource;

		private bool _isAdStatsSyncing;

		private bool _isAdStatsSyncRequested;

		private readonly Dictionary<AdUnitId, AdUnit> _adUnitIdData;

		private readonly Dictionary<string, AdUnitId> _adUnitIdMap;

		private readonly Dictionary<AdUnitId, (AdjustEventName Event, string Source)> _pendingAdWatchLogs;

		private SaveManager _saveManager;

		private RemoteConfigManager _remoteConfigManager;

		private AnalyticsManager _analyticsManager;

		private CommandManager _commandManager;

		private AppManager _appManager;

		private CancellationTokenSource _lifetimeCancellationTokenSource;

		private bool _isSaveLoaded;

		private const float ConnectivityPollSeconds = 5f;

		private bool _isWatchingConnectivity;

		public const string MidLevelWatchSource = "MidLevel";

		private bool _isMidLevelShowGivenUp;

		private readonly ConcurrentDictionary<(string MaxAdUnitId, string Placement), AdImpressionContext> _adImpressionContexts;

		private readonly ConcurrentDictionary<string, AdImpressionContext> _latestAdImpressionContexts;

		private AdImpressionContext _latestAdImpressionContext;

		private const string AdStateKey = "ad_state";

		private const string AdFormatKey = "ad_format";

		private const string AdNetworkKey = "ad_network";

		private const string AdPlacementKey = "ad_placement";

		private const string AdCreativeIdKey = "ad_creative_id";

		private const string AdDspKey = "ad_dsp";

		internal static double FloorClock => 0.0;

		private AdFloorConfig FloorConfig => null;

		private static AdFloorScriptStates FloorScriptStates => null;

		private AdNotReadyConfigData AdNotReadyConfig => null;

		public bool IsUnifiedModeSet { get; private set; }

		public bool IsRewardedUnified { get; private set; }

		public bool IsInterstitialUnified { get; private set; }

		public int Id => 0;

		public bool HasNoAds => false;

		private bool HasShownFirstInterstitial => false;

		public bool AreInterstitialsDisabled => false;

		public bool IsInterstitialsActive => false;

		public bool IsInterstitialsActiveAndReady => false;

		public bool ShouldShowNoAdsOffer => false;

		public bool IsInterstitialAdShowCampaignIdListContainsCurrentCampaignId => false;

		public DateTime LastAdShownTime => default(DateTime);

		private ConfigData ConfigData => null;

		internal CancellationToken LifetimeToken => default(CancellationToken);

		internal bool CanLoadInterstitial { get; private set; }

		private int MaxConsecutiveLoadFails => 0;

		internal bool CanRequestAds => false;

		internal bool IsMidLevelLoadWanted { get; private set; }

		private AdStatsData AdStats => null;

		internal string GetWantedUnitId(AdUnit adUnit)
		{
			return null;
		}

		public string GetAdUnitIdInfo(AdUnitId adUnitId)
		{
			return null;
		}

		private static string GetUnitIdSource(AdUnit adUnit, string maxAdUnitId)
		{
			return null;
		}

		private void OnRemoteConfigsChangedApplyAdUnitIds()
		{
		}

		private void ApplyWantedUnitIdAfterFail(AdUnit adUnit)
		{
		}

		private void EnsureRemoteUnitIdsParsed()
		{
		}

		private Dictionary<AdUnitId, string> ParseRemoteUnitIds(string source)
		{
			return null;
		}

		private string TryAcceptRemoteUnitId(AdUnit adUnit, JToken value, string platformKey)
		{
			return null;
		}

		private FloorFormatState GetFloorState(bool isRewarded)
		{
			return null;
		}

		internal bool IsFloorEngineActive(bool isRewarded)
		{
			return false;
		}

		private void RegisterFloorEngine()
		{
		}

		private void ClearFloorEngine()
		{
		}

		private void ApplyFloorEngineAtStart()
		{
		}

		private bool ApplyFloorEngineChange(string at, string trigger)
		{
			return false;
		}

		private bool TryApplyFloorEngine(bool isRewarded, string at, string trigger)
		{
			return false;
		}

		private (bool, string) GetFloorEngineWanted(bool isRewarded)
		{
			return default((bool, string));
		}

		private List<(string, double, double)> ResolveFloorSlots(bool isRewarded)
		{
			return null;
		}

		private string GetFloorSlotRejection(AdFloorSlotConfig slotConfig, string unitId, bool isRewarded, AdUnit sharedUnit, List<(string UnitId, double Min, double Max)> accepted)
		{
			return null;
		}

		private static void ClearUnusedFloorParameters(FloorFormatState state)
		{
		}

		private AdUnit GetUnitIdOwner(string unitId)
		{
			return null;
		}

		private AdFloorSlot TakeBackRetiredFloorSlot(string unitId, bool isRewarded)
		{
			return null;
		}

		private void RetireFloorSlot(AdFloorSlot slot)
		{
		}

		private bool IsFormatShowing(bool isRewarded)
		{
			return false;
		}

		internal bool IsFloorSlotShowing(bool isRewarded)
		{
			return false;
		}

		private void TryLoadFloorSlots(string reason)
		{
		}

		private void TryLoadFloorSlots(bool isRewarded, string reason)
		{
		}

		private void OnFloorSlot0Answered(AdUnit adUnit)
		{
		}

		private bool IsSlot0Answered(bool isRewarded)
		{
			return false;
		}

		private void TryLoadFloorSlot(AdFloorSlot slot, string reason)
		{
		}

		private string GetFloorLoadBlocker(AdFloorSlot slot)
		{
			return null;
		}

		private bool TryAdoptFloorAd(AdFloorSlot slot)
		{
			return false;
		}

		private static void MarkAdopted(AdFloorSlot slot)
		{
		}

		private double GetBestReadyEcpm(bool isRewarded, AdFloorSlot except)
		{
			return 0.0;
		}

		private void IssueFloorLoad(AdFloorSlot slot, AdFloorDecision decision, string script, string scriptHash, string reason)
		{
		}

		private static void RequestFloorLoad(AdFloorSlot slot)
		{
		}

		private static void SetFloorParameter(string unitId, bool isRewarded, string key, string value)
		{
		}

		private static void ClearFloorParameters(string unitId, bool isRewarded)
		{
		}

		private void ParkFloorSlot(AdFloorSlot slot, string why, double seconds = -1.0)
		{
		}

		private void ScheduleFloorRetry(AdFloorSlot slot, double seconds, AdFloorSlotState waitState)
		{
		}

		[AsyncStateMachine(typeof(_003CLoadFloorSlotAfterDelay_003Ed__74))]
		private Task LoadFloorSlotAfterDelay(AdFloorSlot slot, double seconds, int timerId, AdFloorSlotState waitState)
		{
			return null;
		}

		private bool TryHandleFloorLoaded(string maxAdUnitId, MaxSdkBase.AdInfo adInfo)
		{
			return false;
		}

		private bool IsOrphanFloorCallback(string maxAdUnitId, string callback)
		{
			return false;
		}

		private bool EndGuestLoadOnFloorId(AdFloorSlot slot)
		{
			return false;
		}

		private void SetFloorSlotReady(AdFloorSlot slot, MaxSdkBase.AdInfo adInfo, bool isEngineLoad)
		{
		}

		private bool TryHandleFloorLoadFailed(string maxAdUnitId, MaxSdkBase.ErrorInfo errorInfo)
		{
			return false;
		}

		private bool HandleRetiredFloorCallback(AdFloorSlot slot, string callback, MaxSdkBase.AdInfo adInfo)
		{
			return false;
		}

		internal AdFloorSlot PickFloorAd(AdUnit adUnit)
		{
			return null;
		}

		internal bool IsFloorEngineShowInProgress(AdUnit adUnit)
		{
			return false;
		}

		internal string LendFloorAd(AdFloorSlot slot, AdUnit borrower, string maxPlacement)
		{
			return null;
		}

		internal void EndFloorShow(AdUnit borrower, bool isShowGivenUp = false)
		{
		}

		private void UncountFloorLoad(AdFloorSlot slot)
		{
		}

		private void ReloadFloorSlotAfterGivenUpShow(string maxAdUnitId, string reason, bool isReloadOn)
		{
		}

		private bool TryGetFloorShowUnit(string maxAdUnitId, MaxSdkBase.AdInfo adInfo, out AdUnit slot)
		{
			slot = null;
			return false;
		}

		private AdFloorImpression GetFloorImpression(AdUnit adUnit, AdFloorSlot floorSlot)
		{
			return null;
		}

		private static bool IsNothingToServe(MaxSdkBase.ErrorCode code)
		{
			return false;
		}

		internal AdFloorLoad NewSlot0FloorLoad(AdUnit adUnit, string maxAdUnitId)
		{
			return null;
		}

		private void OnFloorSlot0LoadAnswered(AdUnit adUnit, MaxSdkBase.AdInfo adInfo, MaxSdkBase.ErrorInfo errorInfo)
		{
		}

		private string SendFloorLoadAnswer(AdFloorLoad load, MaxSdkBase.AdInfo adInfo, MaxSdkBase.ErrorInfo errorInfo, out AdFloorLoad answered)
		{
			answered = null;
			return null;
		}

		private bool IsFloorLoadEventsOn(out double sample)
		{
			sample = default(double);
			return false;
		}

		internal static bool IsInFloorLoadEventSample(string id, double sample)
		{
			return false;
		}

		private void RecordFloorHistory(string maxAdUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		private FloorSlotStats GetFloorStats(AdFloorSlot slot)
		{
			return null;
		}

		private void OnApplicationPauseFloorEngine()
		{
		}

		private void FlushFloorStats()
		{
		}

		public string GetFloorEngineInfo(bool isRewarded)
		{
			return null;
		}

		private static string DescribeFloorSlot(AdFloorSlot slot)
		{
			return null;
		}

		internal IEnumerable<AdFloorSlot> GetFloorSlots(bool isRewarded)
		{
			return null;
		}

		internal string GetFloorEngineSource(bool isRewarded)
		{
			return null;
		}

		internal double? GetFloorAnchor(bool isRewarded)
		{
			return null;
		}

		private void RegisterFloorScripts()
		{
		}

		private void ClearFloorScripts()
		{
		}

		private void OnRemoteConfigsChangedFloorScript()
		{
		}

		private void EnsureFloorScriptDownload(string trigger)
		{
		}

		private void SelectFloorScript(FloorFormatState state, string at)
		{
		}

		private static string BrokenKeyOf(AdFloorScript script, string paramsJson)
		{
			return null;
		}

		private FloorScriptChoice PickFloorScript(FloorFormatState state)
		{
			return null;
		}

		private (AdFloorDecision, string, string) DecideFloor(AdFloorSlot slot)
		{
			return default((AdFloorDecision, string, string));
		}

		private void MarkFloorScriptBroken(FloorFormatState state, FloorScriptChoice choice, AdFloorSlot slot, string error)
		{
		}

		private static bool CanRebuildFloorScriptState(FloorFormatState state, AdFloorScript script, string storedJson)
		{
			return false;
		}

		private void RunFloorScriptUpdate(bool isRewarded, AdFloorUpdateEvent updateEvent, bool defer = false)
		{
		}

		private bool TryGetFloorScriptUpdate(bool isRewarded, out FloorFormatState state, out FloorScriptChoice choice)
		{
			state = null;
			choice = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CDrainFloorScriptUpdates_003Ed__128))]
		private void DrainFloorScriptUpdates()
		{
		}

		private void RunFloorScriptUpdateNow(bool isRewarded, AdFloorUpdateEvent updateEvent)
		{
		}

		[AsyncStateMachine(typeof(_003CSaveFloorScriptStatesSoon_003Ed__130))]
		private void SaveFloorScriptStatesSoon()
		{
		}

		private void FlushFloorScriptStates()
		{
		}

		private void OnFloorScriptStatesCleared()
		{
		}

		private static AdFloorUpdateEvent NewLoadUpdateEvent(AdFloorLoad load, MaxSdkBase.AdInfo adInfo, MaxSdkBase.ErrorInfo errorInfo, long answerMs)
		{
			return null;
		}

		private static void SetLoadFields(AdFloorUpdateEvent updateEvent, AdFloorLoad load)
		{
		}

		private void RunFloorScriptShownUpdate(string maxAdUnitId, MaxSdkBase.AdInfo adInfo, AdFloorImpression floor)
		{
		}

		private void OnPurchaseRecordedFloorScript(long purchaseMs)
		{
		}

		private AdFloorScriptInput BuildFloorUpdateInput(bool isRewarded, AdFloorUpdateEvent updateEvent, AdFloorConfig config)
		{
			return null;
		}

		private AdFloorScriptInput BuildFloorInput(AdFloorSlot slot, AdFloorConfig config)
		{
			return null;
		}

		private AdFloorScriptInput BuildFloorInput(bool isRewarded, int slotIndex, int trial, double bandMin, double bandMax, AdFloorSlot except, AdFloorConfig config)
		{
			return null;
		}

		private void AddFloorPlayerInput(AdFloorScriptInput input, bool isRewarded)
		{
		}

		private static void RecordFloorScriptCall(FloorFormatState state, AdFloorSlot slot, FloorScriptChoice choice, string result, bool isError, double ms)
		{
		}

		private static void RecordFloorScriptUpdateCall(FloorFormatState state, AdFloorUpdateEvent updateEvent, FloorScriptChoice choice, string result, bool isError, double ms)
		{
		}

		private string DescribeFloorScriptDownload()
		{
			return null;
		}

		internal string GetFloorScriptSummary(bool isRewarded)
		{
			return null;
		}

		internal (string, string, string, string, IReadOnlyCollection<string>, IReadOnlyList<AdFloorScriptCall>, IReadOnlyList<AdFloorScriptCall>) GetFloorScriptState(bool isRewarded)
		{
			return default((string, string, string, string, IReadOnlyCollection<string>, IReadOnlyList<AdFloorScriptCall>, IReadOnlyList<AdFloorScriptCall>));
		}

		internal (string, string, long, string, int, string) GetFloorScriptUpdateState(bool isRewarded)
		{
			return default((string, string, long, string, int, string));
		}

		private string DescribeFloorScriptUpdate(bool isRewarded)
		{
			return null;
		}

		internal string GetFloorScriptUpdateSummary(bool isRewarded)
		{
			return null;
		}

		internal void ClearFloorScriptStates()
		{
		}

		internal (string, string, string, string, string) GetFloorScriptDownload()
		{
			return default((string, string, string, string, string));
		}

		private void OnInterstitialLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		public long GetInterstitialCpm()
		{
			return 0L;
		}

		private void OnMarketingDataUpdated(MarketingData _)
		{
		}

		private void TryPushComputedInterstitialCpm()
		{
		}

		private void OnInterstitialLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
		{
		}

		private void OnInterstitialDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		private void OnInterstitialAdFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
		{
		}

		private void OnInterstitialClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		private void OnInterstitialHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		public bool ShouldShowLevelEndInterstitialAd(bool isWin)
		{
			return false;
		}

		private void SubscribeMetica()
		{
		}

		private void UnsubscribeMetica()
		{
		}

		private void OnMeticaInitialized()
		{
		}

		private void OnMaxAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		private static MeticaFormatState MeticaStateOf(bool isRewarded)
		{
			return null;
		}

		internal void MeticaLoad(AdUnit adUnit, string maxAdUnitId)
		{
		}

		internal void MeticaShow(AdUnit slot, string maxAdUnitId, string maxPlacement)
		{
		}

		private string ResolveMeticaLoadUnitId(bool isRewarded, string reportedUnitId, string callback)
		{
			return null;
		}

		private void SettleMeticaLoad(bool isRewarded, string unitId)
		{
		}

		private bool IsOwnMaxUnitId(string maxAdUnitId)
		{
			return false;
		}

		private string MeticaShowUnitId(bool isRewarded, MeticaAd ad)
		{
			return null;
		}

		private string SharedUnitIdOf(bool isRewarded)
		{
			return null;
		}

		private static void RunMeticaCallback(string callback, Action action)
		{
		}

		private void HandleMeticaShowCallback(bool isRewarded, string callback, MeticaAd ad, Action<string, MaxSdkBase.AdInfo> handler)
		{
		}

		private void OnMeticaRewardedLoaded(MeticaAd ad)
		{
		}

		private void OnMeticaRewardedLoadFailed(MeticaAdError error)
		{
		}

		private void OnMeticaRewardedDisplayed(MeticaAd ad)
		{
		}

		private void OnMeticaRewardedDisplayFailed(MeticaAd ad, MeticaAdError error)
		{
		}

		private void OnMeticaRewardedHidden(MeticaAd ad)
		{
		}

		private void OnMeticaRewardedClicked(MeticaAd ad)
		{
		}

		private void OnMeticaRewardedReward(MeticaAd ad)
		{
		}

		private void OnMeticaRewardedRevenue(MeticaAd ad)
		{
		}

		private void OnMeticaInterstitialLoaded(MeticaAd ad)
		{
		}

		private void OnMeticaInterstitialLoadFailed(MeticaAdError error)
		{
		}

		private void OnMeticaInterstitialDisplayed(MeticaAd ad)
		{
		}

		private void OnMeticaInterstitialDisplayFailed(MeticaAd ad, MeticaAdError error)
		{
		}

		private void OnMeticaInterstitialHidden(MeticaAd ad)
		{
		}

		private void OnMeticaInterstitialClicked(MeticaAd ad)
		{
		}

		private void OnMeticaInterstitialRevenue(MeticaAd ad)
		{
		}

		private static void LogMeticaLoaded(string format, string unitId, MeticaAd ad)
		{
		}

		private static void LogMeticaShowCallback(string format, string callback, MeticaAd ad)
		{
		}

		private static string MeticaServedUnitId(MeticaAd ad)
		{
			return null;
		}

		private static MaxSdkBase.AdInfo ToMaxAdInfo(MeticaAd ad, string unitId)
		{
			return null;
		}

		private static MaxSdkBase.ErrorInfo ToMaxErrorInfo(MeticaAdError error)
		{
			return null;
		}

		private static Dictionary<string, object> ToMaxWaterfall(MeticaAdWaterfallInfo waterfall)
		{
			return null;
		}

		private AdLoadFailure ClassifyLoadFailure(MaxSdkBase.ErrorInfo errorInfo)
		{
			return default(AdLoadFailure);
		}

		private static bool IsBlockedHostMessage(string message)
		{
			return false;
		}

		public AdNotReadyReason GetNotReadyReason(AdUnit adUnit)
		{
			return default(AdNotReadyReason);
		}

		public bool CanShowRewardedOffline(AdUnitId adUnitId)
		{
			return false;
		}

		private void CaptureShowAttempt(AdUnit adUnit)
		{
		}

		public void HandleRewardedTap(string source, AdUnitId adUnitId, bool isShown, Action showNotReadyText, bool isAdjustEvent = false)
		{
		}

		public void HandleNoConnectionTap(string source, AdUnitId adUnitId, Action showNoConnectionText)
		{
		}

		private string GetNotReadyDialogTerm(AdNotReadyReason reason)
		{
			return null;
		}

		private void ShowNoNetworkDialog(string statusTerm, bool isOverlay)
		{
		}

		private void OnRewardedAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		private void OnRewardedAdLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
		{
		}

		private void OnRewardedAdDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		private void OnRewardedAdFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
		{
		}

		private void OnRewardedAdClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		private void OnRewardedAdHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		private static void ShowLateRewardSpinner(RewardedAdUnit adUnit)
		{
		}

		private static void HideLateRewardSpinner(RewardedAdUnit adUnit)
		{
		}

		[AsyncStateMachine(typeof(_003CCloseIfNoLateReward_003Ed__226))]
		private Task CloseIfNoLateReward(RewardedAdUnit adUnit, string networkName, int showId, LateRewardSpinner spinner)
		{
			return null;
		}

		private void CloseNotRewarded(RewardedAdUnit adUnit)
		{
		}

		private void CloseRewardedAd(RewardedAdUnit adUnit)
		{
		}

		private void ReloadAfterLateRewardWait(RewardedAdUnit adUnit)
		{
		}

		private void OnRewardedAdReceivedRewardEvent(string adUnitId, MaxSdkBase.Reward reward, MaxSdkBase.AdInfo adInfo)
		{
		}

		internal bool TrySetUnifiedMode()
		{
			return false;
		}

		private static bool ForceUnifiedForMetica(bool isOn, ref string source)
		{
			return false;
		}

		private void ShareUnit(AdUnit sharedUnit)
		{
		}

		private void UnshareUnit(AdUnit sharedUnit)
		{
		}

		private void RegisterUnifiedAdUnitLiveApply()
		{
		}

		internal void OnAdShowEnded(AdUnit adUnit)
		{
		}

		private bool ApplyUnifiedModeChange(string at, string trigger)
		{
			return false;
		}

		private bool TrySwitchUnifiedMode(bool isRewarded, bool isOn, string source, string at, string trigger)
		{
			return false;
		}

		private void SetUnifiedSource(bool isRewarded, string source)
		{
		}

		internal void RegisterSharedShow(AdUnit sharedUnit, AdUnit slot, string maxPlacement)
		{
		}

		private bool TryGetShowUnit(string maxAdUnitId, MaxSdkBase.AdInfo adInfo, string callback, out AdUnit slot)
		{
			slot = null;
			return false;
		}

		private static (bool, bool) ParseUnifiedAdUnit(string source)
		{
			return default((bool, bool));
		}

		private static bool ReadUnifiedType(JObject root, string key)
		{
			return false;
		}

		public string GetUnifiedAdUnitInfo(bool isRewarded)
		{
			return null;
		}

		public static bool IsNoAdsOffer(string offerId)
		{
			return false;
		}

		public InterstitialAdConfig GetActiveInterstitialAdConfig()
		{
			return null;
		}

		public string GetActiveLevelEndCondition()
		{
			return null;
		}

		internal InterstitialAdConfig GetEffectiveInterstitialAdConfig()
		{
			return null;
		}

		public string GetCampaignId()
		{
			return null;
		}

		public void Bind()
		{
		}

		private void OnAdClosed()
		{
		}

		private void OnMidLevelAdClosed()
		{
		}

		private void OnAdClosed(bool rewardReceived)
		{
		}

		public void Initialize()
		{
		}

		private void OnSdkInitialized(MaxSdkBase.SdkConfiguration sdkConfiguration)
		{
		}

		private void LoadAdUnits()
		{
		}

		private void OnConfigLoadedLoadAdUnits()
		{
		}

		private void RestartLoadChains(string reason)
		{
		}

		internal void LogAdShowStale(AdUnit adUnit, string maxAdUnitId, string trigger, double showSeconds)
		{
		}

		private void ReloadAfterGivenUpShow(string maxAdUnitId, string reason)
		{
		}

		internal void WatchConnectivity()
		{
		}

		[AsyncStateMachine(typeof(_003CWaitForConnectivity_003Ed__333))]
		private Task WaitForConnectivity()
		{
			return null;
		}

		private void RefreshInterstitialGate(string reason)
		{
		}

		private void OnSaveLoadedRefreshInterstitialGate()
		{
		}

		private void OnRemoteConfigsChangedRefreshInterstitialGate()
		{
		}

		private void OnApplicationResumeRestartLoads()
		{
		}

		public void OnLevelStarted()
		{
		}

		private void HandleAdLoadFailed(string maxAdUnitId, MaxSdkBase.ErrorInfo errorInfo, string adFormat)
		{
		}

		public void Clear()
		{
		}

		public AdUnit GetAdUnit(AdUnitId adUnitId)
		{
			return null;
		}

		public AdUnit GetAdUnit(string adUnitId)
		{
			return null;
		}

		public bool TryShowAd(AdUnitId adUnitId, string placement, AdjustEventName watchEvent = default(AdjustEventName), string watchSource = null, LateRewardSpinner lateRewardSpinner = null)
		{
			return false;
		}

		public void GiveUpMidLevelShow()
		{
		}

		public bool TryShowMidLevelInterstitial(bool isForced)
		{
			return false;
		}

		public InterstitialAdConfig GetMidLevelConfig(int levelNumber, bool isTurnedOnBySr, out string blocker)
		{
			blocker = null;
			return null;
		}

		public string GetMidLevelShowBlocker(InterstitialAdConfig config, bool isForced)
		{
			return null;
		}

		public void SetMidLevelLoadsWanted(bool isWanted)
		{
		}

		private bool TryShowAd(AdUnitId adUnitId, string placement, AdjustEventName watchEvent, string watchSource, string maxPlacement, InterstitialGate gate, LateRewardSpinner lateRewardSpinner)
		{
			return false;
		}

		private void LogPendingAdWatch(AdUnit adUnit, string status)
		{
		}

		private void RecordAdShown(AdUnit adUnit)
		{
		}

		private void RecordAdRewarded(AdUnit adUnit)
		{
		}

		private void RecordAdNotRewarded(AdUnit adUnit)
		{
		}

		private void RecordAdDisplayFailed(AdUnit adUnit)
		{
		}

		private void RecordAdRevenue(AdUnit adUnit, double revenueUsd)
		{
		}

		private void ScheduleAdStatsSync()
		{
		}

		[AsyncStateMachine(typeof(_003CSyncAdStatsAfterDelay_003Ed__366))]
		private Task SyncAdStatsAfterDelay(CancellationToken cancellationToken)
		{
			return null;
		}

		private void OnApplicationPauseSyncAdStats()
		{
		}

		private bool IsAdOnScreen()
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CSyncAdStats_003Ed__369))]
		private void SyncAdStats()
		{
		}

		private void SetAdImpressionContext(string maxAdUnitId, string maxPlacement, AdImpressionContext context)
		{
		}

		private AdImpressionContext GetAdImpressionContext(string maxAdUnitId, MaxSdkBase.AdInfo adInfo)
		{
			return null;
		}

		private void OnAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo adInfo, string servedAdUnitId)
		{
		}

		[AsyncStateMachine(typeof(_003CRecordAdRevenueOnMainThread_003Ed__376))]
		private void RecordAdRevenueOnMainThread(string adUnitId, MaxSdkBase.AdInfo adInfo, AdImpressionContext context)
		{
		}

		private static void SetAdShowingBreadcrumb(AdUnit adUnit, MaxSdkBase.AdInfo adInfo, string adEvent)
		{
		}

		private static void ClearAdBreadcrumb(AdUnit adUnit, string networkName, string adEvent, string state)
		{
		}

		private static void LogAdBreadcrumb(AdUnit adUnit, string networkName, string adEvent)
		{
		}

		public void ClaimNoAds()
		{
		}

		private void LogFirstAdRevenueEvent(MaxSdkBase.AdInfo adInfo)
		{
		}
	}
}
