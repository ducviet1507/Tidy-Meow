using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TidyRoom.Core.Database;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI.Common;

namespace TidyRoom.Scenes.Home.Page.Settings
{
	public class NotificationToggle : ToggleButton
	{
		[CompilerGenerated]
		private sealed class _003CInteraction_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public NotificationToggle _003C_003E4__this;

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
			public _003CInteraction_003Ed__8(int _003C_003E1__state)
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

		private NotificationManager _notificationManager;

		private DatabaseService _databaseService;

		protected override void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		internal void OnDestroy()
		{
		}

		public void SetStateFromNotificationManager(bool state)
		{
		}

		public void OnClick()
		{
		}

		[IteratorStateMachine(typeof(_003CInteraction_003Ed__8))]
		protected override IEnumerator Interaction()
		{
			return null;
		}
	}
}
