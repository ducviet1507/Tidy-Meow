using System;
using System.Runtime.CompilerServices;
using TidyRoom.Core.Units;
using TidyRoom.Scenes.Level.Data;

namespace TidyRoom.Core.UI.Theming
{
	public class ThemeManager : IManagerUnit
	{
		private const LevelTheme DefaultTheme = LevelTheme.Normal;

		public int Id => 0;

		public static LevelTheme Current { get; private set; }

		public static event Action<LevelTheme> OnThemeChanged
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

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		public void SetTheme(LevelDifficulty difficulty, bool isLeagueLevel)
		{
		}

		public void SetTheme(LevelTheme theme)
		{
		}

		public void ForceReapply()
		{
		}
	}
}
