using System;
using System.Collections.Generic;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.Profile;
using TidyRoom.Scenes.Level.Data;
using UnityEngine;

namespace TidyRoom.Core.Managers
{
	[Serializable]
	public class ConfigData
	{
		private const string LogTag = "[ConfigData]";

		public const int BundledLevelCount = 200;

		public static int? MaxLevelCountOverride;

		public const string DefaultInterstitialAdCampaignId = "DEFAULT";

		private List<InterstitialAdConfig> _cachedInterstitialAdConfigs;

		private Dictionary<string, InterstitialAdConfig> _cachedInterstitialAdConfigByCampaignId;

		private string _cachedInterstitialAdConfigsSource;

		public string InterstitialAdConfigs;

		public const string DefaultAdEgoCampaignId = "DEFAULT";

		private List<AdEgoConfig> _cachedAdEgoConfigs;

		private Dictionary<string, AdEgoConfig> _cachedAdEgoConfigByCampaignId;

		private string _cachedAdEgoConfigsSource;

		public string AdEgoConfigs;

		public string AdBoosterConfigs;

		private string _cachedAdBoosterConfigsSource;

		private Dictionary<string, AdBoosterConfig> _cachedAdBoosterConfigByCampaignId;

		public string InterstitialCpmWindow;

		public int InterstitialCpmWindowDays;

		[Header("Level Win")]
		public int BaseCoinReward;

		public int NormalLevelCoinRewardMultiplier;

		public int HardLevelCoinRewardMultiplier;

		public int SuperHardLevelCoinRewardMultiplier;

		public bool IsDoubleRewardActive;

		public int DoubleRewardUnlockLevel;

		public bool IsLevelTimerActive;

		public float SmartTouchRadius;

		public float CoverOwn;

		public bool IsRoomHeightFitActive;

		public int ContinuousFlowMaxLevel;

		[Header("Boosters")]
		public bool IsBoostersEnabled;

		public string BoosterConfig;

		private BoosterConfigData _cachedBoosterConfig;

		private string _cachedBoosterConfigJson;

		[Header("Level Hint")]
		public string HintConfig;

		private HintConfigData _cachedHintConfig;

		private string _cachedHintConfigJson;

		[Header("Metica")]
		public string Metica;

		private MeticaConfigData _cachedMetica;

		private string _cachedMeticaJson;

		[Header("FTUE Reward")]
		public string FtueRewards;

		public bool EnableFreeEGO;

		public int EGOPrice1;

		public int EGOPrice2;

		public int EGOPrice3;

		public int TimeEGODuration1;

		public int TimeEGODuration2;

		public int TimeEGODuration3;

		public string EgoSlotCounts;

		private const string DefaultEgoSlotCounts = "[3]";

		public const int EgoSlotCountAll = -2;

		public int MaxLifeAmount;

		public float LifeRegenerationTimeInMinutes;

		public int RefillLivesPrice;

		public int MaxLevelCount;

		public int ForceUpdateNeeded;

		public string AnnouncementDialogConfig;

		public string AccountTransferConfig;

		public bool ShouldShowRateUsPopUp;

		public string RateUsPopUpShowLevels;

		public string LevelOverrideFolder;

		public string LevelRelease;

		public string RoomArtConfig;

		public int MinHoursBetweenNoAdsOffer;

		public int TargetFrameRate;

		public string IdleFrameRateConfig;

		private IdleFrameRateConfigData _cachedIdleFrameRateConfig;

		private string _cachedIdleFrameRateConfigJson;

		public string AdNotReadyConfig;

		private AdNotReadyConfigData _cachedAdNotReadyConfig;

		private string _cachedAdNotReadyConfigJson;

		public int AdLoadMaxConsecutiveFails;

		public bool AdReloadOnStaleClose;

		public string AdUnitIds;

		public string UnifiedAdUnit;

		public bool IsAdQualityEnabled;

		public string AdFloorEngine;

		public string RemoteConfigLiveApply;

		[Header("Shop")]
		public string CoinOffers;

		public string BundleOffers;

		public bool IsBundleOffersActive;

		[Header("Sign-in")]
		public bool IsSocialSignInActive;

		public bool IsAccountInUseDialogEnabled;

		public bool DeviceSignalsEnabled;

		public bool KeepUnsentProgressOnSync;

		private List<int> _cachedLoopingLevelIndices;

		private string _cachedLoopingLevelIndicesSource;

		private int _cachedLoopingLevelIndicesCampaignSize;

		private List<float> _cachedLoopingLevelsTimeReductionRates;

		private string _cachedLoopingLevelsTimeReductionRatesSource;

		public string LoopingLevelsIndices;

		public string LoopingLevelsTimeReductionRates;

		public int LoopingLevelsMinTime;

		public float ExceptionSendCooldownSeconds;

		public int GameLoggerMaxSizeMB;

		public float GameLoggerTrimRatio;

		public int HapticEngineMaxStartFailures;

		public string HapticOverrides;

		private Dictionary<HapticType, string> _cachedHapticOverrides;

		private string _cachedHapticOverridesSource;

		public string HapticHardnessOverrides;

		private Dictionary<HapticType, int> _cachedHapticHardnessOverrides;

		private string _cachedHapticHardnessOverridesSource;

		[Header("Profile")]
		public string ProfileConfig;

		private ProfileConfigData _cachedProfileConfig;

		private string _cachedProfileConfigJson;

		private const string DefaultSlotConfig = "{\"InitialCount\":5,\"Unlocks\":[{\"Type\":\"Ad\"},{\"Type\":\"Ad\"}]}";

		private const string DefaultBucketConfig = "{\"InitialCount\":2,\"Unlocks\":[{\"Type\":\"Ad\"}]}";

		[Header("Unlocks")]
		public string SlotConfig;

		public string BucketConfig;

		public bool IsFillButtonActive;

		private UnlockConfigData _cachedSlotConfig;

		private string _cachedSlotConfigJson;

		private UnlockConfigData _cachedBucketConfig;

		private string _cachedBucketConfigJson;

		private FtueRewardConfig[] _cachedFtueRewards;

		private string _cachedFtueRewardsJson;

		public static int ClientMaxLevelCount { get; private set; }

		public int RequestedLevelCount => 0;

		public static void UpdateCampaignSize(int requestedLevelCount, int highestLoadableLevel)
		{
		}

		public BoosterConfigData GetBoosterConfig()
		{
			return null;
		}

		public HintConfigData GetHintConfig()
		{
			return null;
		}

		public MeticaConfigData GetMeticaConfig()
		{
			return null;
		}

		public List<int> GetEgoSlotCounts()
		{
			return null;
		}

		public static List<int> ParseSlotCounts(string json, string name, string fallback)
		{
			return null;
		}

		public IdleFrameRateConfigData GetIdleFrameRateConfig()
		{
			return null;
		}

		public AdNotReadyConfigData GetAdNotReadyConfig()
		{
			return null;
		}

		public bool TryGetHapticOverride(HapticType hapticType, out string ahapJson)
		{
			ahapJson = null;
			return false;
		}

		public bool TryGetHapticHardnessOverride(HapticType hapticType, out int hardness)
		{
			hardness = default(int);
			return false;
		}

		private Dictionary<HapticType, int> ParseHapticHardnessOverrides()
		{
			return null;
		}

		private Dictionary<HapticType, string> ParseHapticOverrides()
		{
			return null;
		}

		public ProfileConfigData GetProfileConfig()
		{
			return null;
		}

		public UnlockConfigData GetSlotConfig()
		{
			return null;
		}

		public UnlockConfigData GetBucketConfig()
		{
			return null;
		}

		public int GetMultiplier(LevelDifficulty levelDifficulty)
		{
			return 0;
		}

		private FtueRewardConfig[] GetFtueRewards()
		{
			return null;
		}

		public bool TryGetFtueRewardPackage(int level, out InventoryPackage package)
		{
			package = null;
			return false;
		}

		public bool ShouldShowRateUsAtLevel(int level)
		{
			return false;
		}

		public (int, int) GetLoopingLevelIndex(int levelNumber)
		{
			return default((int, int));
		}

		public int GetFallbackLevelIndex(int levelNumber)
		{
			return 0;
		}

		private List<int> LoopingLevelIndices()
		{
			return null;
		}

		public float GetLoopingLevelTimeReductionRate(int loopCount)
		{
			return 0f;
		}

		private List<int> ResolveLoopingLevelIndices()
		{
			return null;
		}

		private List<float> ResolveLoopingLevelTimeReductionRates()
		{
			return null;
		}

		private List<int> ParseLoopingLevelIndices()
		{
			return null;
		}

		private List<float> ParseLoopingLevelTimeReductionRates()
		{
			return null;
		}

		public InterstitialAdConfig GetInterstitialAdConfig(string campaignId)
		{
			return null;
		}

		public InterstitialAdConfig GetDefaultInterstitialAdConfig()
		{
			return null;
		}

		public void InvalidateInterstitialAdConfigsCache()
		{
		}

		private void EnsureInterstitialAdConfigsParsed()
		{
		}

		private void ParseInterstitialAdConfigs()
		{
		}

		public AdEgoConfig GetAdEgoConfig(string campaignId)
		{
			return null;
		}

		public AdBoosterConfig GetAdBoosterConfig(string campaignId)
		{
			return null;
		}

		private static Dictionary<string, int> NormalizeAdBoosterCounts(Dictionary<string, int> counts, HashSet<string> warnedKeys)
		{
			return null;
		}

		private static Dictionary<string, AdBoosterConfig> ParseAdBoosterConfigs(string json)
		{
			return null;
		}

		public void InvalidateAdEgoConfigsCache()
		{
		}

		private void EnsureAdEgoConfigsParsed()
		{
		}
	}
}
