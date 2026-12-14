using System;
using System.Runtime.CompilerServices;
using TidyRoom.Analytics;
using TidyRoom.Core.Inventory;

namespace TidyRoom.Core.Managers
{
	public class CoinHelper
	{
		private SaveManager _saveManager;

		private RemoteConfigManager _remoteConfigManager;

		private AnalyticsManager _analyticsManager;

		private ConfigData ConfigData => null;

		private InventoryData Inventory => null;

		public int DeltaCoins { get; private set; }

		public static event Action OnCoinsClaimed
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

		public int SetCoinAmount(int amount)
		{
			return 0;
		}

		public void IncreaseCoinAmount(int delta, EarnSourceType earnSourceType, string sourceDetail = "")
		{
		}

		public void DecreaseCoinAmount(int delta, SpendSourceType spendSourceType, string sourceDetail = "")
		{
		}

		public int GetCoinRewardOfLevel()
		{
			return 0;
		}

		public int GetRewardMultiplier()
		{
			return 0;
		}

		public int GetCoins()
		{
			return 0;
		}

		public int GetBeforeCoins()
		{
			return 0;
		}

		public bool TrySpendCoins(int price, SpendSourceType spendSourceType, string sourceDetail = "")
		{
			return false;
		}

		public void ClaimCoins(int amount)
		{
		}

		public void ClaimAll()
		{
		}
	}
}
