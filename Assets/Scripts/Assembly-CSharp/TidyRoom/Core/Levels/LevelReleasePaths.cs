using System.Text.RegularExpressions;

namespace TidyRoom.Core.Levels
{
	public static class LevelReleasePaths
	{
		private const string LogTag = "[LevelReleasePaths]";

		public const string ProdBaseUrl = "https://cdn.circlegames.net/tidy-room/levels/prod";

		public const string DevBaseUrl = "https://cdn.circlegames.net/tidy-room/levels/dev";

		public const string DefaultBaseUrl = "https://cdn.circlegames.net/tidy-room/levels/prod";

		public const string CdnUrlOverrideKey = "Debug.LevelCdnUrl";

		public const string FileExtension = ".bytes";

		private static readonly Regex NameRegex;

		private static readonly Regex FileRegex;

		private static readonly string[] ReservedNames;

		public static bool IsReservedName(string name)
		{
			return false;
		}

		public static bool IsValidName(string name)
		{
			return false;
		}

		public static string ResolveBaseUrl(string remoteBaseUrl)
		{
			return null;
		}

		public static string ManifestUrl(string baseUrl, string release)
		{
			return null;
		}

		public static string FileUrl(string baseUrl, int index, string h16)
		{
			return null;
		}

		public static string FileName(int index, string h16)
		{
			return null;
		}

		public static bool TryParseFileName(string fileName, out int index, out string h16)
		{
			index = default(int);
			h16 = null;
			return false;
		}

		public static bool IsHttps(string url)
		{
			return false;
		}

		internal static void Warn(string message)
		{
		}
	}
}
