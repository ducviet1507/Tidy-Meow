using UnityEngine;

namespace TidyRoom.Core.Localization
{
	public static class LocalizationBootstrap
	{
		private const string LogTag = "[Localization]";

		public const string SavedLanguageKey = "I2 Language";

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Initialize()
		{
		}

		private static void SelectStartupLanguage()
		{
		}

		public static (string, string) ResolveDeviceLanguage()
		{
			return default((string, string));
		}
	}
}
