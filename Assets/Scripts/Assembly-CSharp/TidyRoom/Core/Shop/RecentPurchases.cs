using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace TidyRoom.Core.Shop
{
	public static class RecentPurchases
	{
		private const string LogTag = "[RecentPurchases]";

		private const string Key = "RECENT_PURCHASES_MS";

		private const string UserKey = "RECENT_PURCHASES_USER";

		public const int Limit = 10;

		public static event Action<long> OnRecorded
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

		public static void Record(long userId, long purchaseMs)
		{
		}

		public static List<long> Get(long userId)
		{
			return null;
		}

		public static void Clear()
		{
		}
	}
}
