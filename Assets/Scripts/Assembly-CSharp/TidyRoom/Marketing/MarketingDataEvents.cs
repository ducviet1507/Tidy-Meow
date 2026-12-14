using System;
using System.Runtime.CompilerServices;

namespace TidyRoom.Marketing
{
	public static class MarketingDataEvents
	{
		public static event Action<MarketingData> OnMarketingDataUpdated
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

		public static void Notify(MarketingData marketingData)
		{
		}
	}
}
