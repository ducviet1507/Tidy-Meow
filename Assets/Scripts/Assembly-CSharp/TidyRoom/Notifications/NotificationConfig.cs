using System;
using TidyRoom.Core.Managers;

namespace TidyRoom.Notifications
{
	[Serializable]
	public class NotificationConfig
	{
		public string TitleKey;

		public string BodyKey;

		public NotificationManager.CategoryIdentifier Category;
	}
}
