using Unity.Notifications;

namespace TidyRoom.Notifications
{
	public class GameNotification
	{
		private Notification _internalNotification;

		public Notification InternalNotification => default(Notification);

		public int? Id
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string Title
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string Body
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string Data
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int BadgeNumber
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public NotificationConfig NotificationConfig { get; set; }

		public GameNotification()
		{
		}

		internal GameNotification(Notification notification)
		{
		}
	}
}
