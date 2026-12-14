using TidyRoom.Core.Inventory;
using TidyRoom.Core.Lives;

namespace TidyRoom.Backend.RemoteConfig
{
	public class InventoryConditionChecker : IConditionChecker
	{
		private readonly InventoryData _inventory;

		private readonly LivesData _lives;

		private static readonly (string[] Names, BoosterType? Booster)[] BoosterNames;

		public InventoryConditionChecker(InventoryData inventory, LivesData lives)
		{
		}

		public bool CheckCondition(string conditionValue)
		{
			return false;
		}
	}
}
