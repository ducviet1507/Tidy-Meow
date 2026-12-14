using System;
using UnityEngine;

namespace TidyRoom.Core.Managers
{
	public static class MeticaAbAssignment
	{
		private const string LogTag = "[MeticaAbAssignment]";

		public const string MeticaTestExperimentId = "circlegames_tidyroom_metica_test";

		public const string MeticaQaExperimentId = "circlegames_tidyroom_metica_qa";

		private const string PlayerIdSource = "player_id";

		private static bool _isActive;

		public static bool IsActive => false;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
		private static void SetClientManagedAtLoad()
		{
		}

		public static string GetExperimentId(MeticaConfigData config, bool isMetica)
		{
			return null;
		}

		public static void ReportGroup(string appId, string apiKey, string experimentId, bool isMetica, string providerUserId)
		{
		}

		public static void ApplyConsent(AdConsentState state)
		{
		}

		private static void SetConsent(AdConsentState state)
		{
		}

		public static void ReportMeticaUserId(string userId)
		{
		}

		public static void ReportPlayerId(long userId)
		{
		}

		public static void ReportAdsInitStarted()
		{
		}

		public static void ReportAdsInitSucceeded(string meticaGroup = null, bool? isForcedHoldout = null)
		{
		}

		public static void ReportAdsInitFailed(string error)
		{
		}

		public static string TagPlacement(string placement)
		{
			return null;
		}

		public static string UntagPlacement(string placement)
		{
			return null;
		}

		private static void Try(string call, Action action)
		{
		}
	}
}
