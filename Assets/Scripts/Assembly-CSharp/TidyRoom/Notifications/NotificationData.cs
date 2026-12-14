using System.Collections.Generic;
using TidyRoom.Core.Managers;
using UnityEngine;

namespace TidyRoom.Notifications
{
	[CreateAssetMenu(fileName = "NotificationData", menuName = "Pixel Crush/Notifications/NotificationData")]
	public class NotificationData : ScriptableObject
	{
		[SerializeField]
		private List<NotificationConfigEntry> _entries;

		private Dictionary<NotificationManager.NotificationIdentifier, NotificationConfig> _lookup;

		public Dictionary<NotificationManager.NotificationIdentifier, NotificationConfig> NotificationConfigs => null;
	}
}
