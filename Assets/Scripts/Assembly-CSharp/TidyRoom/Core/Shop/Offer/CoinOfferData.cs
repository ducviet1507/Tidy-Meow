using System;
using TidyRoom.Core.Inventory;

namespace TidyRoom.Core.Shop.Offer
{
	[Serializable]
	public class CoinOfferData : ShopOfferData
	{
		public readonly int CoinAmount;

		public readonly int IconIndex;

		public readonly string Name;

		public CoinOfferData(string name, string offerId, string defaultPriceText, int coinAmount, int iconIndex)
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
