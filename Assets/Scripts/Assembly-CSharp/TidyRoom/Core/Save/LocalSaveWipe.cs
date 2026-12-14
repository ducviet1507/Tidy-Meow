using TidyRoom.Core.Database;

namespace TidyRoom.Core.Save
{
	public static class LocalSaveWipe
	{
		private const string LogTag = "[LocalSaveWipe]";

		private const string PendingKey = "LocalSaveWipePending";

		private static readonly string[] DeviceKeys;

		private const string AccountLoadPendingKey = "AccountLoadPending";

		private const string AccountChangeInFlightKey = "AccountChangeInFlight";

		public static bool AccountLoadPending => false;

		public static bool IsAccountChangeInFlight => false;

		public static bool LastBootWasWipe { get; private set; }

		public static void WipeAndRestart()
		{
		}

		public static void MarkAccountChangeInFlight()
		{
		}

		public static void ClearAccountChangeInFlight()
		{
		}

		public static void OnLoginSucceeded()
		{
		}

		public static void ApplyIfPending(KeyValuesDAO keyValues)
		{
		}
	}
}
