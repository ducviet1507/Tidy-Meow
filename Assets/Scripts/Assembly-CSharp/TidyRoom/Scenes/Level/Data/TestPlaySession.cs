using System.Collections.Generic;

namespace TidyRoom.Scenes.Level.Data
{
	public static class TestPlaySession
	{
		private const string DefaultSingleLevelName = "testlevel";

		private const string DefaultSource = "Debug";

		private static readonly List<string> _collectionLevels;

		private static readonly Dictionary<string, TestLevelStats> _stats;

		private static string _setName;

		private static string _singleLevelName;

		private static TestLevelStats _openAttempt;

		public static TestPlayMode Mode { get; private set; }

		public static int CurrentIndex { get; private set; }

		public static IReadOnlyList<string> CollectionLevels => null;

		public static bool IsCollection => false;

		public static bool HasNext => false;

		public static string SingleLevelPath => null;

		public static string CollectionPath => null;

		public static string CurrentLevelId => null;

		public static IEnumerable<TestLevelStats> Stats => null;

		public static float TotalPlayTime => 0f;

		public static int WonCount => 0;

		public static int LevelCount => 0;

		public static string Source => null;

		public static string CurrentLevelPath => null;

		public static void StartSingle(string setName, string levelName)
		{
		}

		public static void StartCollection(IEnumerable<string> levelFiles, int startIndex, string setName)
		{
		}

		public static bool TryMove(int delta)
		{
			return false;
		}

		public static string ReadCurrentLevel()
		{
			return null;
		}

		public static string DecodeLevel(byte[] data, string path)
		{
			return null;
		}

		public static void BeginAttempt(string levelId, int levelNumber)
		{
		}

		public static TestLevelStats EndAttempt(float playTime, bool won)
		{
			return null;
		}

		public static string BuildSummary()
		{
			return null;
		}

		public static string BuildCsv()
		{
			return null;
		}

		public static string FormatTime(float seconds)
		{
			return null;
		}

		private static string Seconds(float value)
		{
			return null;
		}

		private static void ResetStats()
		{
		}
	}
}
