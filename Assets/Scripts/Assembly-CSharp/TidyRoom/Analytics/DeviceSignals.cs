using System.Collections.Generic;
using TidyRoom.Core.Managers;

namespace TidyRoom.Analytics
{
	public static class DeviceSignals
	{
		private const string LogTag = "[DeviceSignals]";

		private const string SentSignatureKey = "DeviceSignalsSentSignature";

		public static void StartAtLaunch(AnalyticsManager analyticsManager, RemoteConfigManager remoteConfigManager)
		{
		}

		private static void TrySend(AnalyticsManager analyticsManager, RemoteConfigManager remoteConfigManager, string trigger)
		{
		}

		private static List<(string, string)> Collect()
		{
			return null;
		}

		private static string Signature(List<(string Key, string Value)> signals)
		{
			return null;
		}
	}
}
