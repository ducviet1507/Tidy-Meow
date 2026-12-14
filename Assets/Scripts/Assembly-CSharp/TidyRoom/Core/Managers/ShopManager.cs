using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TidyRoom.Core.Shop;
using TidyRoom.Core.Shop.Offer;
using TidyRoom.Core.Units;

namespace TidyRoom.Core.Managers
{
	public class ShopManager : IManagerUnit
	{
		private const string LogTag = "[Shop]";

		private readonly CoinOffersConfig _coinOffersConfig;

		private readonly BundleOffersConfig _bundleOffersConfig;

		private readonly ShopOfferData _noAdsOfferData;

		private IAPManager _iapManager;

		private SaveManager _saveManager;

		private AdManager _adManager;

		private RemoteConfigManager _remoteConfigManager;

		private string _appliedCoinOffersSource;

		private string _appliedBundleOffersSource;

		private bool _isCoinOffersLoaded;

		public static int LastRequestedCost;

		public static string ShopOpenTrigger;

		private List<CoinOfferData> _coinOffers;

		private List<BundleOfferData> _bundleOffers;

		public int Id => 0;

		public bool IsShopOffersLoaded => false;

		public static event Action OnShopOfferDataUpdated
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		private void OnSaveLoaded()
		{
		}

		private void OnRemoteConfigsChanged()
		{
		}

		private void SetCoinOffersLoaded()
		{
		}

		public List<CoinOfferData> GetCoinOffersConfig()
		{
			return null;
		}

		public List<CoinOfferData> GetCoinOffers()
		{
			return null;
		}

		public List<BundleOfferData> GetBundleOffersConfig()
		{
			return null;
		}

		public List<BundleOfferData> GetBundleOffers()
		{
			return null;
		}

		public ShopOfferData GetOfferFromId(string definitionID)
		{
			return null;
		}

		public bool TryGetOfferFromId(string definitionID, out ShopOfferData offer)
		{
			offer = null;
			return false;
		}

		private bool TryGetBundleOfferFromId(string definitionID, out ShopOfferData offer)
		{
			offer = null;
			return false;
		}

		public ShopOfferData GetNoAdsOfferConfig()
		{
			return null;
		}
	}
}
