using System.Collections.Generic;

namespace TidyRoom.Core.Localization
{
	public static class RoomItemNameTerms
	{
		public enum Change
		{
			None = 0,
			Added = 1,
			Replaced = 2,
			Restored = 3
		}

		private static readonly HashSet<string> Added;

		private static readonly Dictionary<string, string[]> BuildTexts;

		private static readonly Dictionary<string, string> Replaced;

		public static int ReplacedCount => 0;

		public static string Term(string category)
		{
			return null;
		}

		public static Change Add(string category, Dictionary<string, string> texts, string fileHash, bool replaceBuildNames)
		{
			return default(Change);
		}

		public static bool UseBuildNames(string category)
		{
			return false;
		}

		public static string Text(string category)
		{
			return null;
		}

		public static string BuildText(string category)
		{
			return null;
		}

		private static string CurrentLanguageText(string[] texts)
		{
			return null;
		}

		private static void Restore(string term)
		{
		}
	}
}
