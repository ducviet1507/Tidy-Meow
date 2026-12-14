using System.Text.RegularExpressions;

namespace TidyRoom.Core.Levels
{
	public static class LevelFileNames
	{
		private static readonly Regex CanonicalName;

		public static string FileName(int levelIndex)
		{
			return null;
		}

		public static bool TryParseIndex(string path, out int levelIndex)
		{
			levelIndex = default(int);
			return false;
		}
	}
}
