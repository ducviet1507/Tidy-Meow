using TidyRoom.Analytics;
using TidyRoom.Core.Inventory;

namespace TidyRoom.Core.Managers
{
	public class BoosterHelper
	{
		private SaveManager _saveManager;

		private AnalyticsManager _analyticsManager;

		private InventoryData Inventory => null;

		public int SetBoosterAmount(BoosterType type, int amount)
		{
			return 0;
		}

		public int IncreaseBoosterAmount(BoosterType type, int delta, EarnSourceType earnSourceType, string sourceDetails = "")
		{
			return 0;
		}

		public void DecreaseBoosterAmount(BoosterType type, int delta, SpendSourceType spendSourceType, string sourceDetails = "")
		{
		}

		public void AddInfiniteBooster(BoosterType type, int minutes, EarnSourceType earnSourceType, string sourceDetails = "")
		{
		}
	}
}
