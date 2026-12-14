using TidyRoom.Analytics;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.Save;
using TidyRoom.Core.Units;

namespace TidyRoom.Core.Managers
{
	public class InventoryManager : IManagerUnit, ITickingUnit
	{
		public CoinHelper CoinHelper;

		public LivesHelper LivesHelper;

		public BoosterHelper BoosterHelper;

		private SaveManager _saveManager;

		public int Id => 0;

		private InventoryData Inventory => null;

		public InventoryAssets Assets { get; private set; }

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		public void ManualUpdate()
		{
		}

		public void AddPackage(InventoryPackage package, EarnSourceType earnSourceType, string sourceDetail = "")
		{
		}

		public void ClaimPackage(InventoryPackage package)
		{
		}

		public void ClaimPackage(InventoryPackage package, CurrencyType currencyType)
		{
		}

		public void ClaimAll()
		{
		}
	}
}
