using System;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.Managers;

namespace TidyRoom.Core.Shop.Offer
{
	[Serializable]
	public abstract class ShopOfferData
	{
		public string OfferId;

		public string PriceText;

		public ShopOrigin Origin;

		protected ShopOfferData(string offerId, string priceText)
		{
		}

		public ShopOfferData()
		{
		}

		public abstract OfferType GetOfferType();

		public abstract void ClaimOffer();

		public abstract InventoryPackage GetInventoryPackage();

		public void SetOrigin(ShopOrigin origin)
		{
		}
	}
}
