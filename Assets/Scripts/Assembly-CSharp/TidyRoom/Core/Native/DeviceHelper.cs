namespace TidyRoom.Core.Native
{
	public static class DeviceHelper
	{
		private static string _deviceId;

		private const string DEVICE_ID_KEY = "CircleDeviceId";

		public static bool IsDev => false;

		public static bool IsAndroid => false;

		public static bool IsIOS => false;

		public static bool IsEditor => false;

		public static string DeviceId => null;

		private static string GetDeviceId()
		{
			return null;
		}

		public static string GetEnvironment()
		{
			return null;
		}

		public static string GetOs()
		{
			return null;
		}
	}
}
