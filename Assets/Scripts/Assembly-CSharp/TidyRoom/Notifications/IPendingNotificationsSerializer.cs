using System.Collections.Generic;

namespace TidyRoom.Notifications
{
	public interface IPendingNotificationsSerializer
	{
		void Serialize(IList<PendingNotification> notifications);

		IList<PendingNotification> Deserialize(GameNotificationsPlatform platform);
	}
}
