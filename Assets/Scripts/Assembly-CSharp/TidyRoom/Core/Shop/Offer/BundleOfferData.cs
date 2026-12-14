using System;
using TidyRoom.Core.Inventory;

namespace TidyRoom.Core.Shop.Offer
{
	[Serializable]
	public class BundleOfferData : ShopOfferData
	{
		public readonly string NameLocalizationKey;

		public readonly string RibbonLocalizationKey;

		public readonly int IconIndex;

		public readonly int CoinAmount;

		public readonly int BoosterCount;

		public readonly int InfiniteLivesMinutes;

		public readonly bool HasNoAdsReward;

		private bool _grantsNoAds;

		public bool IncludesNoAds => false;

		public BundleOfferData(string nameLocalizationKey, string offerId, string defaultPriceText, int iconIndex, int coinAmount, int boosterCount, int infiniteLivesMinutes, string ribbonLocalizationKey = "", bool hasNoAdsReward = false)
			: base(null, null)
		{
		}

		public override OfferType GetOfferType()
		{
			return default(OfferType);
		}

		public override InventoryPackage GetInventoryPackage()
		{
			return null;
		}

		public override void ClaimOffer()
		{
		}
	}
}
