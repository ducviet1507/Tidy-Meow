using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using TidyRoom.Core.Database;
using TidyRoom.Core.Units;
using TidyRoom.Managers;
using TidyRoom.Notifications;

namespace TidyRoom.Core.Managers
{
	public class NotificationManager : IManagerUnit, ITickingUnit
	{
		[Flags]
		public enum OperatingMode
		{
			NoQueue = 0,
			Queue = 1,
			ClearOnForegrounding = 2,
			RescheduleAfterClearing = 4,
			QueueAndClear = 3,
			QueueClearAndReschedule = 7
		}

		public enum NotificationIdentifier
		{
			ReminderNotification1 = 0,
			ReminderNotification2 = 10,
			ReminderNotification3 = 20,
			ReminderNotification4 = 30,
			AllLivesRestoredNotification = 40,
			OneLifeRestoredNotification = 50
		}

		public enum CategoryIdentifier
		{
			ReminderCategory = 0,
			LivesCategory = 10
		}

		[Obfuscation(Exclude = true)]
		private struct NotificationTimes
		{
			public DateTime LastSuccessfulDeliveryTime;

			public DateTime NextDeliveryTime;
		}

		[CompilerGenerated]
		private sealed class _003CInitialize_003Ed__54 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public NotificationManager _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CInitialize_003Ed__54(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003COnForegrounding_003Ed__70 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public NotificationManager _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003COnForegrounding_003Ed__70(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CRequestAuthorization_003Ed__77 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public NotificationManager _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CRequestAuthorization_003Ed__77(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private const string DefaultFilename = "notifications.bin";

		private static readonly TimeSpan MinimumNotificationTime;

		private readonly OperatingMode _mode;

		private readonly bool _autoBadging;

		private DatabaseService _databaseService;

		private AppManager _appManager;

		private RemoteConfigManager _remoteConfigManager;

		private InventoryManager _inventoryManager;

		private NotificationData _notificationData;

		private Dictionary<int, NotificationTimes> _sentNotificationTimes;

		private bool _inForeground;

		public int Id => 0;

		public GameNotificationsPlatform Platform { get; private set; }

		public List<PendingNotification> PendingNotifications { get; private set; }

		public IPendingNotificationsSerializer Serializer { get; set; }

		public OperatingMode Mode => default(OperatingMode);

		public bool AutoBadging => false;

		public bool Initialized { get; private set; }

		private ConfigData ConfigData => null;

		private bool MaySchedule => false;

		public event Action<PendingNotification> LocalNotificationDelivered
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

		public event Action<PendingNotification> LocalNotificationExpired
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

		public static event Action<bool> OnNotificationActiveChanged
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

		public void SubscribeToTopic(string topic)
		{
		}

		public void Bind()
		{
		}

		private void BindInternal()
		{
		}

		public void Clear()
		{
		}

		public void ManualUpdate()
		{
		}

		private void OnApplicationFocusIn()
		{
		}

		private void OnApplicationFocusOut()
		{
		}

		[IteratorStateMachine(typeof(_003CInitialize_003Ed__54))]
		public IEnumerator Initialize()
		{
			return null;
		}

		private void ApplicationFocus(bool hasFocus)
		{
		}

		public void SendNotification(NotificationIdentifier notificationIdentifier, DateTime deliveryTime, int? badgeNumber = null, bool reschedule = false, int? uniqueSuffix = null)
		{
		}

		public void CancelPendingNotificationItem(PendingNotification itemToCancel)
		{
		}

		public GameNotification CreateNotification()
		{
			return null;
		}

		private PendingNotification ScheduleNotification(GameNotification notification, DateTime deliveryTime)
		{
			return null;
		}

		public void CancelNotification(int notificationId)
		{
		}

		public void CancelNotificationsWithCategory(CategoryIdentifier categoryIdentifier)
		{
		}

		public void CancelAllNotifications()
		{
		}

		public void DismissNotification(int notificationId)
		{
		}

		public void DismissNotificationsWithCategory(CategoryIdentifier categoryIdentifier)
		{
		}

		public void DismissAllNotifications()
		{
		}

		public GameNotification GetLastNotification()
		{
			return null;
		}

		private void OnNotificationReceived(GameNotification deliveredNotification)
		{
		}

		public NotificationAuthorizationStatus GetNotificationPermissionStatus()
		{
			return default(NotificationAuthorizationStatus);
		}

		public void OpenNotificationSettings()
		{
		}

		[IteratorStateMachine(typeof(_003COnForegrounding_003Ed__70))]
		private IEnumerator OnForegrounding()
		{
			return null;
		}

		public bool IsNotificationActive()
		{
			return false;
		}

		public bool IsUserSetNotificationActive()
		{
			return false;
		}

		public void SetNotificationActive(bool active, bool noEvoke = false)
		{
		}

		public void SetUserSetNotificationActive(bool active)
		{
		}

		[IteratorStateMachine(typeof(_003CRequestAuthorization_003Ed__77))]
		public IEnumerator RequestAuthorization()
		{
			return null;
		}

		private void SetLivesNotifications(int lives)
		{
		}

		private void SetReminderNotifications()
		{
		}

		private static List<List<DateTime>> GetReminderNotificationTimes()
		{
			return null;
		}

		private bool CheckAndUpdateLastSuccessfulDay(NotificationIdentifier notificationId, DateTime newDeliveryTime)
		{
			return false;
		}

		public void UpdateLastSuccessfulDeliveryTimes()
		{
		}
	}
}
