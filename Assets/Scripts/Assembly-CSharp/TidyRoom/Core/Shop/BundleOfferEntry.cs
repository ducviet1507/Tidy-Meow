using System;
using TidyRoom.Core.Shop.Offer;

namespace TidyRoom.Core.Shop
{
	[Serializable]
	public class BundleOfferEntry
	{
		public string NameLocalizationKey;

		public string OfferId;

		public string PriceText;

		public int IconIndex;

		public int CoinAmount;

		public int BoosterCount;

		public int InfiniteLivesMinutes;

		public string RibbonLocalizationKey;

		public bool HasNoAdsReward;

		public BundleOfferData ToOfferData()
		{
			return null;
		}
	}
}
