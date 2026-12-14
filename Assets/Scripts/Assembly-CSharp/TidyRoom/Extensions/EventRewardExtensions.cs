using Proto.TidyRoom.Backend;
using TidyRoom.Core.Save;

namespace TidyRoom.Extensions
{
	public static class EventRewardExtensions
	{
		public static CurrencyType GetRewardType(this EventReward reward)
		{
			return default(CurrencyType);
		}

		public static EventReward FirstShown(this EventReward[] rewards)
		{
			return null;
		}
	}
}
