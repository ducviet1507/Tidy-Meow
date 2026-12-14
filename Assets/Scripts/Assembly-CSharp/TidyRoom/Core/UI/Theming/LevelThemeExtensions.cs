using TidyRoom.Scenes.Level.Data;

namespace TidyRoom.Core.UI.Theming
{
	public static class LevelThemeExtensions
	{
		public static LevelTheme ResolveLevelTheme(LevelDifficulty difficulty, bool isLeagueLevel)
		{
			return default(LevelTheme);
		}

		public static LevelTheme ResolveHomeTheme(bool isMastersLeagueActive)
		{
			return default(LevelTheme);
		}

		public static bool IsMastersLeague(this LevelTheme theme)
		{
			return false;
		}

		public static LevelDifficulty ToDifficulty(this LevelTheme theme)
		{
			return default(LevelDifficulty);
		}
	}
}
