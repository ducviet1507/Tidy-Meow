using System;
using System.Collections.Generic;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.Lives;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Profile;
using TidyRoom.Core.Save;
using TidyRoom.Core.Shop;
using TidyRoom.LiveOps;
using TidyRoom.Marketing;
using TidyRoom.SpecialOffer;
using TidyRoom.SpecialOffer.NoAds;

namespace TidyRoom.Core.Database
{
	public static class UserKeyValues
	{
		private static DatabaseService _databaseService;

		public static DatabaseService DatabaseService => null;

		public static string LevelCollection
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string LevelCollectionChecksum
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string LevelReleaseActive
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string LevelReleasePrevious
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static int CurrentLevel
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static string SingleLevelServerPair
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static bool SingleLevelServerConfirmed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static string UnsentLevelProgress
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string UnsentInventory
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string UnsentFirstTryWins
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static long UnsentProgressUserId
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public static int CurrentRound
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static string UserName
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static ProfileInfo ProfileInfo
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static Dictionary<string, string> SocialSignInData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static long UserId
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public static string Region
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string Version
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string AdvertisingId
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static int BuildVersion
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static bool IsPreEgoBucketPlayer
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool IsEgoBucketTooltipSeen
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static DateTime InstallDate
		{
			get
			{
				return default(DateTime);
			}
			set
			{
			}
		}

		public static bool IsPrivacyAccepted
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static int FirstTryWinCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static SessionData SessionData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static SavedLevelData SavedLevelData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static SavedLevelProgress SavedLevelProgress
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static InventoryData Inventory
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static KeyValueData KeyValueData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static LivesData LivesData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static PurchaseDataModel PurchaseData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static int SessionCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int AnnouncementShownCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static string LastAnnouncementConfig
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static bool AccountTransferred
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool AccountTransferLocked
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool AccountTransferScreenShown
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool AccountTransferCatchUpLanded
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool HasNoAds
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool LiveOpsSyncNeeded
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static LiveOpsDataModel LiveOpsData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static bool SpecialOfferSyncNeeded
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static SpecialOfferDataModel SpecialOfferData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static NoAdsDataModel NoAdsData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static RemoteConfigData RemoteConfigData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static MarketingData MarketingData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static InterstitialCpmHistory InterstitialCpmHistory
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static ABTestDataModel ABTestData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static AdStatsData AdStats
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string GetWholeDatabase()
		{
			return null;
		}

		public static bool HasKey(string key)
		{
			return false;
		}

		public static void SetString(string key, string value)
		{
		}

		public static string GetString(string key, string defaultValue = "")
		{
			return null;
		}

		public static void SetInt(string key, int value)
		{
		}

		public static int GetInt(string key, int defaultValue)
		{
			return 0;
		}

		public static bool TryGetInt(string key, out int value)
		{
			value = default(int);
			return false;
		}

		public static void SetLong(string key, long value)
		{
		}

		public static long GetLong(string key, long defaultValue)
		{
			return 0L;
		}

		public static bool TryGetLong(string key, out long value)
		{
			value = default(long);
			return false;
		}

		public static void SetBool(string key, bool value)
		{
		}

		public static bool GetBool(string key, bool defaultValue)
		{
			return false;
		}

		public static bool TryGetBool(string key, out bool value)
		{
			value = default(bool);
			return false;
		}

		public static void DeleteKey(string key)
		{
		}

		public static void SetDateTime(string key, DateTime value)
		{
		}

		public static DateTime GetDateTime(string key, DateTime defaultValue)
		{
			return default(DateTime);
		}

		public static bool TryGetDateTime(string key, out DateTime value)
		{
			value = default(DateTime);
			return false;
		}

		public static void SetJson<T>(string key, T value)
		{
		}

		public static bool TryGetJson<T>(string key, out T value)
		{
			value = default(T);
			return false;
		}

		public static T GetJson<T>(string key, T defaultValue)
		{
			return default(T);
		}

		public static void SetSessionDataIfChanged(SessionData value, ref string lastJson)
		{
		}

		public static void SetSavedLevelProgressIfChanged(SavedLevelProgress value, ref string lastJson)
		{
		}

		public static void ClearSavedLevel()
		{
		}

		public static void Commit()
		{
		}
	}
}
