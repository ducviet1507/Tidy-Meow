using TidyRoom.Core.Inventory;

namespace TidyRoom.Core.Save
{
	public static class CurrencyTypeExtensions
	{
		public static string ToParameter(this CurrencyType currencyType)
		{
			return null;
		}

		public static BoosterType ToBoosterType(this CurrencyType currencyType)
		{
			return default(BoosterType);
		}

		public static bool IsBooster(this CurrencyType currencyType)
		{
			return false;
		}

		public static bool IsBoosterReward(this CurrencyType currencyType)
		{
			return false;
		}

		public static bool IsShown(this CurrencyType currencyType)
		{
			return false;
		}

		public static bool TryParseName(string name, out CurrencyType type)
		{
			type = default(CurrencyType);
			return false;
		}
	}
}
