using System.Collections.Generic;
using Proto.TidyRoom.Backend;
using TidyRoom.Core.Save;

namespace TidyRoom.Core.Inventory
{
	public class InventoryPackage
	{
		private readonly Dictionary<CurrencyType, int> _currency;

		public InventoryPackage Add(CurrencyType type, int amount)
		{
			return null;
		}

		public InventoryPackage AddPackage(InventoryPackage package)
		{
			return null;
		}

		public InventoryPackage AddBoosters(int count)
		{
			return null;
		}

		public int GetCoins()
		{
			return 0;
		}

		public bool HasCoins()
		{
			return false;
		}

		public bool HasInfiniteLives()
		{
			return false;
		}

		public int GetAmount(CurrencyType currencyType)
		{
			return 0;
		}

		public InventoryPackage Shown()
		{
			return null;
		}

		public Dictionary<CurrencyType, int> GetItems()
		{
			return null;
		}

		public string GetAmountText(CurrencyType currencyType, bool isSticker, bool show1X)
		{
			return null;
		}

		public int GetRewardCount()
		{
			return 0;
		}

		public static InventoryPackage GetInventoryPackageFromArray(EventReward[] rewards)
		{
			return null;
		}

		public static string RewardText(CurrencyType type, int amount, bool isSticker, bool show1X)
		{
			return null;
		}

		public static string FormatCoinsText(int amount, bool isSticker)
		{
			return null;
		}

		public static string FormatInfiniteBoosterText(CurrencyType currencyType, int minutes)
		{
			return null;
		}

		public static string FormatBoosterText(CurrencyType currencyType, int amount, bool isSticker, bool show1X)
		{
			return null;
		}

		public static string FormatLivesText(int minutes)
		{
			return null;
		}
	}
}
