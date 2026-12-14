using System;
using TidyRoom.Core.Managers;

namespace TidyRoom.Notifications
{
	[Serializable]
	public class NotificationConfigEntry
	{
		public NotificationManager.NotificationIdentifier Identifier;

		public NotificationConfig Config;
	}
}
