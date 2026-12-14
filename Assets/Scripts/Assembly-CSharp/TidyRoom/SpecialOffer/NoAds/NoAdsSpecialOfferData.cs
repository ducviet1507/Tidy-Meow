using System;
using Proto.TidyRoom.Backend;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.Shop.Offer;

namespace TidyRoom.SpecialOffer.NoAds
{
	[Serializable]
	public class NoAdsSpecialOfferData : ASpecialOfferData
	{
		public EventReward[] Rewards;

		public override SpecialOfferType Type => default(SpecialOfferType);

		public override OfferType GetOfferType()
		{
			return default(OfferType);
		}

		public NoAdsSpecialOfferData()
			: base(null, null, null)
		{
		}

		public static NoAdsSpecialOfferData CreateDefault(string offerId = "tidyroom.noadsoffer1")
		{
			return null;
		}

		public NoAdsSpecialOfferData(Proto.TidyRoom.Backend.SpecialOffer specialOffer)
			: base(null, null, null)
		{
		}

		public override void ClaimOffer()
		{
		}

		public override InventoryPackage GetInventoryPackage()
		{
			return null;
		}
	}
}
