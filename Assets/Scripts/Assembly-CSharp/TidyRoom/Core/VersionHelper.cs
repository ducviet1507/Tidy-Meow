using TidyRoom.Core.Managers;

namespace TidyRoom.Core
{
	public class VersionHelper
	{
		private const string LogTag = "[VersionHelper]";

		public VersionState VersionState;

		public int CurrentVersion;

		private int OldVersion;

		private bool _announcementShownThisSession;

		private void OnConfigLoaded()
		{
		}

		public bool TryShowAnnouncement()
		{
			return false;
		}

		private static bool IsAnnouncementDue(AnnouncementDialogConfig announcement)
		{
			return false;
		}

		public void UpdateVersion()
		{
		}

		public void CheckEnvironment()
		{
		}

		public void Migrate()
		{
		}

		private void MigrateToSingleLevel()
		{
		}
	}
}
