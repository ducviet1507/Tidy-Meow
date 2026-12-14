using System;
using System.Runtime.CompilerServices;
using TMPro;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Shop.Offer;
using TidyRoom.Core.UI.Common;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Page.Shop
{
	public abstract class AOfferView : MonoBehaviour
	{
		public TextMeshPro PriceText;

		public CustomButton BuyButton;

		private IAPManager _iapManager;

		private DialogManager _dialogManager;

		private ShopOfferData _offerData;

		public string ProductId;

		public bool? IsSuccessful;

		private bool _isPurchaseUiHeld;

		public event Action OnPurchaseSuccess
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

		public event Action OnPurchaseFail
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

		public event Action OnPurchaseStatusPopUpClosed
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

		public virtual void Initialize(ShopOfferData offerData)
		{
		}

		private void UpdatePriceText()
		{
		}

		public void EnablePurchase()
		{
		}

		public void DisablePurchase()
		{
		}

		protected virtual void OnSuccess()
		{
		}

		protected virtual void OnStatusPopUpClosed()
		{
		}

		protected virtual void OnFail()
		{
		}

		private void OnDestroy()
		{
		}

		protected virtual void OnIAPInitialized()
		{
		}

		public virtual void Purchase()
		{
		}

		private void ReleasePurchaseLock()
		{
		}

		private static void DisableHomeInput()
		{
		}

		private static void EnableHomeInput()
		{
		}
	}
}
