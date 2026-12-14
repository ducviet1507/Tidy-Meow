using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Notifications;

namespace TidyRoom.Notifications
{
	public class GameNotificationsPlatform : IDisposable
	{
		[CompilerGenerated]
		private sealed class _003CRequestNotificationPermission_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GameNotificationsPlatform _003C_003E4__this;

			private NotificationsPermissionRequest _003Crequest_003E5__2;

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
			public _003CRequestNotificationPermission_003Ed__8(int _003C_003E1__state)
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

		public NotificationsPermissionStatus PermissionStatus { get; private set; }

		public event Action<GameNotification> NotificationReceived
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

		public GameNotificationsPlatform(NotificationCenterArgs args)
		{
		}

		[IteratorStateMachine(typeof(_003CRequestNotificationPermission_003Ed__8))]
		public IEnumerator RequestNotificationPermission()
		{
			return null;
		}

		public NotificationAuthorizationStatus GetNotificationPermissionStatus()
		{
			return default(NotificationAuthorizationStatus);
		}

		public void OpenNotificationSettings()
		{
		}

		public GameNotification CreateNotification()
		{
			return null;
		}

		public void ScheduleNotification(GameNotification gameNotification, DateTime deliveryTime)
		{
		}

		public void CancelNotification(int notificationId)
		{
		}

		public void DismissNotification(int notificationId)
		{
		}

		public void CancelAllScheduledNotifications()
		{
		}

		public void DismissAllDisplayedNotifications()
		{
		}

		public GameNotification GetLastNotification()
		{
			return null;
		}

		public void OnForeground()
		{
		}

		public void OnBackground()
		{
		}

		public void Dispose()
		{
		}

		private void OnLocalNotificationReceived(Notification notification)
		{
		}
	}
}
