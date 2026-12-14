using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace TidyRoom.Core.Inventory
{
	public class InventoryData
	{
		public int Coins;

		public const int InitialBoosterCount = 1;

		[JsonProperty("BoosterFreezer")]
		public int BoosterMagnifier;

		[JsonProperty("BoosterHammer")]
		public int BoosterMagicHand;

		[JsonProperty("BoosterWand")]
		public int BoosterMagicWand;

		[JsonProperty("InfiniteFreezerBoosterEndTime")]
		public DateTime InfiniteMagnifierBoosterEndTime;

		[JsonProperty("InfiniteHammerBoosterEndTime")]
		public DateTime InfiniteMagicHandBoosterEndTime;

		[JsonProperty("InfiniteWandBoosterEndTime")]
		public DateTime InfiniteMagicWandBoosterEndTime;

		public static event Action OnInventoryUpdated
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

		public void UpdateCoins(int amount)
		{
		}

		public bool HasEnoughCoins(int price)
		{
			return false;
		}

		public int GetBoosterCount(BoosterType boosterType)
		{
			return 0;
		}

		public void UpdateBoosters(BoosterType boosterType, int amount)
		{
		}

		public DateTime GetInfiniteBoosterEndTime(BoosterType boosterType)
		{
			return default(DateTime);
		}

		public void SetInfiniteBoosterEndTime(BoosterType boosterType, DateTime endTime)
		{
		}

		public int HasInfiniteBooster(BoosterType boosterType)
		{
			return 0;
		}
	}
}
