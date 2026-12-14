using System;

namespace TidyRoom.Scenes.Level.Feedback
{
	public static class LevelFeedbackSettings
	{
		public static event Action Changed
		{
			add
			{
			}
			remove
			{
			}
		}

		public static bool IsEnabled(LevelFeedbackFeature feature)
		{
			return false;
		}
	}
}
