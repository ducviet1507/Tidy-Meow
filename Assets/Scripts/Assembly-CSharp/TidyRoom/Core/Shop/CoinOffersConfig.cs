using System.Collections.Generic;
using TidyRoom.Core.Shop.Offer;

namespace TidyRoom.Core.Shop
{
	public class CoinOffersConfig
	{
		public static readonly List<CoinOfferData> DefaultCoinOffers;

		private static List<CoinOfferData> _cachedOffers;

		private static string _cachedSource;

		public List<CoinOfferData> CoinOffers => null;

		private static List<CoinOfferData> Resolve(string json)
		{
			return null;
		}
	}
}
