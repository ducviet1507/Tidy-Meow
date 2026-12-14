using System.Collections.Generic;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI.Common.Scroll;
using TidyRoom.Scenes.Home.Page.Shop.Offers;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Page.Shop
{
	public class ShopController : MonoBehaviour
	{
		public Transform ShopRoot;

		public VerticalScrollArea ScrollArea;

		[SerializeField]
		private NoAdsOfferView noAdsOfferView;

		[SerializeField]
		private ScrollElement coinsScrollElement;

		[SerializeField]
		private CoinOfferView[] coinOfferViews;

		[SerializeField]
		private BundleOfferView bundleOfferPrefab;

		[SerializeField]
		private List<ScrollElement> scrollElements;

		[SerializeField]
		private ShopOrigin origin;

		private ShopManager _shopManager;

		private IAPManager _iapManager;

		private AdManager _adManager;

		private readonly List<AOfferView> _bundleOfferEntries;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnEnable()
		{
		}

		private void InsertScrollElement(ScrollElement element)
		{
		}

		private void UpdateOfferData()
		{
		}
	}
}
