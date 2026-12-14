using System;
using TidyRoom.Core.Inventory;

namespace TidyRoom.Core.Managers
{
	[Serializable]
	public class BoosterConfigData
	{
		[Serializable]
		public class Entry
		{
			public int? UnlockLevel;

			public int? Price;

			public int? Count;
		}

		private const string LogTag = "[BoosterConfigData]";

		public Entry Magnifier;

		public Entry MagicHand;

		public Entry MagicWand;

		public int GetUnlockLevel(BoosterType type)
		{
			return 0;
		}

		public int GetPrice(BoosterType type)
		{
			return 0;
		}

		public int GetPurchaseCount(BoosterType type)
		{
			return 0;
		}

		private Entry Get(BoosterType type)
		{
			return null;
		}

		public static BoosterConfigData Parse(string json)
		{
			return null;
		}

		private static Entry Validate(Entry entry, BoosterType type, int price, int count)
		{
			return null;
		}

		private static void WarnIfSet(int? value, BoosterType type, string field, int fallback)
		{
		}
	}
}
