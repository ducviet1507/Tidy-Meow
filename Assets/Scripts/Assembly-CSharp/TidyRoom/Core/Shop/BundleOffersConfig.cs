using System.Collections.Generic;
using TidyRoom.Core.Shop.Offer;

namespace TidyRoom.Core.Shop
{
	public class BundleOffersConfig
	{
		public static readonly List<BundleOfferData> DefaultBundleOffers;

		private static List<BundleOfferData> _cachedOffers;

		private static string _cachedSource;

		private static HashSet<string> _noAdsOfferIds;

		private static string _noAdsOfferIdsSource;

		public List<BundleOfferData> BundleOffers => null;

		public static bool GrantsNoAds(string offerId)
		{
			return false;
		}

		private static string GetRemoteSource()
		{
			return null;
		}

		private static List<BundleOfferData> Resolve(string json)
		{
			return null;
		}
	}
}
