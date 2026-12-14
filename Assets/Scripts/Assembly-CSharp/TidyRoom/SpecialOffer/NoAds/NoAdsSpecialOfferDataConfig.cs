using System;
using Proto.TidyRoom.Backend;

namespace TidyRoom.SpecialOffer.NoAds
{
	[Serializable]
	public class NoAdsSpecialOfferDataConfig
	{
		public string OfferId;

		public string PriceText;

		public EventReward[] Rewards;
	}
}
