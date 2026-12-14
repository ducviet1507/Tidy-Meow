using TidyRoom.Core.Managers;

namespace TidyRoom.Analytics
{
	public static class AdQualityInitialization
	{
		private sealed class InitCallback : ISAdQualityInitCallback
		{
			public void adQualitySdkInitSuccess()
			{
			}

			public void adQualitySdkInitFailed(ISAdQualityInitError adQualityInitError, string errorMessage)
			{
			}
		}

		private const string LogTag = "[AdQualityInitialization]";

		private const string IosAppKey = "297230865";

		private const string AndroidAppKey = "2972341ed";

		private const int MinUserIdLength = 2;

		private const int MaxUserIdLength = 100;

		public static bool IsStarted { get; private set; }

		private static string AppKey => null;

		public static void StartAtLaunch(RemoteConfigManager remoteConfigManager)
		{
		}

		private static void Apply(bool isEnabled, string trigger)
		{
		}

		private static void Start(string trigger)
		{
		}

		public static void ApplyConsent(bool hasUserConsent)
		{
		}

		private static void ForwardConsent(bool hasUserConsent)
		{
		}
	}
}
