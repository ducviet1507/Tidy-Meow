using UnityEngine;

namespace TidyRoom.Analytics
{
	public class CrashlyticsInit : MonoBehaviour
	{
		private const string LogTag = "[CrashlyticsInit]";

		private static CrashlyticsInit _instance;

		public static bool IsActive { get; private set; }

		public static bool IsFirebaseReady { get; private set; }

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Start()
		{
		}

		private void HandleLog(string logString, string stackTrace, LogType type)
		{
		}

		public static void SetUserId()
		{
		}

		public static void SetDeviceKeys()
		{
		}

		private static string GetWebViewVersion()
		{
			return null;
		}
	}
}
