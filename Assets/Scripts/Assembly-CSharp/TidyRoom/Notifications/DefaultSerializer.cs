using System.Collections.Generic;

namespace TidyRoom.Notifications
{
	public class DefaultSerializer : IPendingNotificationsSerializer
	{
		private const byte Version = 2;

		private readonly string _filename;

		public DefaultSerializer(string filename)
		{
		}

		public void Serialize(IList<PendingNotification> notifications)
		{
		}

		public IList<PendingNotification> Deserialize(GameNotificationsPlatform platform)
		{
			return null;
		}
	}
}
