using System.Collections.Generic;

namespace TidyRoom.Core.Localization
{
	public static class DeviceLanguageResolver
	{
		public const string FallbackCode = "en";

		private static readonly Dictionary<string, string> LanguageAliases;

		private static readonly Dictionary<string, string> RegionFallbacks;

		private static readonly HashSet<string> TraditionalChineseRegions;

		public static string Resolve(IReadOnlyList<string> preferredTags, string deviceRegion, ICollection<string> availableCodes)
		{
			return null;
		}

		public static string ToLanguageCode(string tag, out string region)
		{
			region = null;
			return null;
		}
	}
}
