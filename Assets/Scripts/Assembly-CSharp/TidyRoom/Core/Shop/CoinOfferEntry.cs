using System;
using TidyRoom.Core.Shop.Offer;

namespace TidyRoom.Core.Shop
{
	[Serializable]
	public class CoinOfferEntry
	{
		public string Name;

		public string OfferId;

		public string PriceText;

		public int CoinAmount;

		public int IconIndex;

		public CoinOfferData ToOfferData()
		{
			return null;
		}
	}
}
