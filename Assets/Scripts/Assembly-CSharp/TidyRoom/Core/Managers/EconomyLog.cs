namespace TidyRoom.Core.Managers
{
	public static class EconomyLog
	{
		private const string LogTag = "[Economy]";

		public static void Earn(string currency, int delta, string source, string sourceDetail, int before, int after)
		{
		}

		public static void Spend(string currency, int delta, string source, string sourceDetail, int before, int after)
		{
		}

		public static void Set(string currency, string reason, int before, int after)
		{
		}

		private static void Write(string currency, int signedDelta, string source, string sourceDetail, int before, int after)
		{
		}
	}
}
