using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.Lives;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Profile;
using TidyRoom.Core.Shop;
using TidyRoom.LiveOps;
using TidyRoom.Marketing;
using TidyRoom.SpecialOffer;
using TidyRoom.SpecialOffer.NoAds;

namespace TidyRoom.Core.Save
{
	[Serializable]
	public class SaveData
	{
		public int CurrentLevel;

		public int CurrentRound;

		public string UserName;

		public ProfileInfo ProfileInfo;

		public long UserId;

		public string Region;

		public int BuildVersion;

		public bool IsPrivacyAccepted;

		public bool HasNoAds;

		public int FirstTryWinCount;

		public SessionData SessionData;

		public InventoryData Inventory;

		public LivesData LivesData;

		public KeyValueData KeyValueData;

		public PurchaseDataModel PurchaseData;

		public LiveOpsDataModel LiveOpsData;

		public SpecialOfferDataModel SpecialOfferData;

		public NoAdsDataModel NoAdsData;

		public MarketingData MarketingData;

		public ABTestDataModel ABTestData;

		public AdStatsData AdStats;

		public Dictionary<string, string> SocialSignInData;

		[JsonIgnore]
		public bool IsAllLevelsCompleted => false;

		public event Action<long> OnUserIdChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void UpdateLevel(int level)
		{
		}

		public void UpdateRound(int round)
		{
		}

		public void SetUserName(string userName)
		{
		}

		public void SetProfileInfo(ProfileInfo profileInfo)
		{
		}

		public void SetUserId(long userId)
		{
		}

		public void SetRegion(string region)
		{
		}

		public void SetSocialSignInData(Dictionary<string, string> data)
		{
		}

		public void SetSocialSignInLinked(string provider, bool linked)
		{
		}

		public void SetHasNoAds(bool value)
		{
		}

		public void SetBuildVersion(int buildVersion)
		{
		}

		public void SetIsPrivacyAccepted(bool isPrivacyAccepted)
		{
		}

		public void SetFirstTryWinCount(int firstTryWinCount)
		{
		}

		public static string GetUserId()
		{
			return null;
		}
	}
}
