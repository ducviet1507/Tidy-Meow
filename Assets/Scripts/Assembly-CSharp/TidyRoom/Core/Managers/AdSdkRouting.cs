using System;
using System.Runtime.CompilerServices;

namespace TidyRoom.Core.Managers
{
	public static class AdSdkRouting
	{
		private const string LogTag = "[AdSdkRouting]";

		private static AdSdk _current;

		private static bool _isMeticaInitialized;

		public static AdSdk Current => default(AdSdk);

		public static bool IsDecided => false;

		public static bool IsMetica => false;

		public static string Reason { get; private set; }

		public static bool IsMeticaInitialized => false;

		public static string MeticaUserGroup { get; private set; }

		public static string MeticaUserId { get; private set; }

		public static event Action OnMeticaInitialized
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

		internal static void Decide(AdSdk sdk, string reason)
		{
		}

		internal static void FallBackToMax(string reason)
		{
		}

		internal static void SetMeticaInitialized(string userGroup, string userId)
		{
		}

		public static void SetHasUserConsent(bool hasUserConsent)
		{
		}

		public static void ShowMediationDebugger()
		{
		}

		public static string Describe()
		{
			return null;
		}
	}
}
