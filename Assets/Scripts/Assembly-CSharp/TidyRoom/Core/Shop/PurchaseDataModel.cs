using System;
using System.Collections.Generic;
using UnityEngine.Purchasing;

namespace TidyRoom.Core.Shop
{
	[Serializable]
	public class PurchaseDataModel
	{
		public int TotalSpent;

		public Dictionary<string, int> PurchasedOffers;

		public void RegisterPurchase(string offerId, int cent, ProductType productType = ProductType.Consumable)
		{
		}

		public bool HasAnyPurchase()
		{
			return false;
		}

		public bool HasAnyPaidPurchase()
		{
			return false;
		}

		public int GetPurchaseCount(string offerId)
		{
			return 0;
		}
	}
}
