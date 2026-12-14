using System;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI;
using TidyRoom.Scenes.Home.Page.Shop.Offers;

namespace TidyRoom.SpecialOffer.NoAds
{
	public class NoAdsOfferDialog : BaseDialog
	{
		public NoAdsCampaignOfferView OfferView;

		private ShopManager _shopManager;

		public override void Show(bool isInstant = false, Action onClose = null)
		{
		}

		private void OfferViewOnOnPurchaseSuccess()
		{
		}
	}
}
