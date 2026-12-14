using System.Collections.Generic;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.Lives;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Save;
using TidyRoom.Core.Shop;

namespace TidyRoom.Backend.RemoteConfig
{
	public class EvaluationContext
	{
		public string Region;

		public string Version;

		public string Os;

		public InventoryData Inventory;

		public LivesData Lives;

		public long InstallDate;

		public long Level;

		public string CampaignId;

		public long InterstitialCpm;

		public PurchaseDataModel PurchaseData;

		public KeyValueData KeyValueData;

		public List<ABTestData> AbTests;

		public ICollection<string> SocialSignInProviders;

		private readonly Dictionary<string, IConditionChecker> _conditionCheckers;

		public EvaluationContext(string region, string version, string os, InventoryData inventory, LivesData lives, long installDate, long level, string campaignId, PurchaseDataModel purchaseData, KeyValueData keyValueData, List<ABTestData> abTests = null, long interstitialCpm = 0L, ICollection<string> socialSignInProviders = null)
		{
		}

		public IConditionChecker GetConditionChecker(string conditionType)
		{
			return null;
		}
	}
}
