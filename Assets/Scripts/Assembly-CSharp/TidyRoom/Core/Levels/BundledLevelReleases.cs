using System.Collections.Generic;

namespace TidyRoom.Core.Levels
{
	public static class BundledLevelReleases
	{
		public class Index
		{
			public Dictionary<string, List<int>> Releases;
		}

		private const string LogTag = "[BundledLevelReleases]";

		public const string SourceFolder = "Assets/TidyRoom/LevelReleases";

		public const string StreamingFolder = "LevelReleases";

		public const string IndexFileName = "index.json";

		private const float IndexRetrySeconds = 30f;

		private static Dictionary<string, HashSet<int>> _releases;

		private static float _indexReadFailedAt;

		private static readonly Dictionary<string, HashSet<int>> NoReleases;

		public static bool HasRelease(string release)
		{
			return false;
		}

		public static bool Has(string release, int levelIndex)
		{
			return false;
		}

		public static bool TryRead(string release, int levelIndex, out string json)
		{
			json = null;
			return false;
		}

		private static string Decode(int levelIndex, byte[] data, string path)
		{
			return null;
		}

		private static Dictionary<string, HashSet<int>> Releases()
		{
			return null;
		}

		private static Dictionary<string, HashSet<int>> Load()
		{
			return null;
		}

		public static Dictionary<string, List<int>> ScanSources()
		{
			return null;
		}
	}
}
