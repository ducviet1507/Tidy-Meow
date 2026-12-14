using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Helpshift;
using TidyRoom.Core.Units;
using TidyRoom.Managers;
using UnityEngine;

namespace TidyRoom.Core.Managers
{
	public class HelpshiftManager : IManagerUnit, IHelpshiftEventsListener
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CHandleHelpshiftEvent_003Ed__29 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public string eventName;

			public Dictionary<string, object> eventData;

			public HelpshiftManager _003C_003E4__this;

			private MainThreadAwaitable _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const string AndroidAppId = "circle-games_platform_20261106082650957-4662cbabe3486c7";

		private const string IOSAppId = "circle-games_platform_20261106082650981-dbea0efa57f3ab0";

		private const string DomainName = "circle-games.helpshift.com";

		private HelpshiftSdk _helpshiftSdk;

		private bool _isInitialized;

		private AppManager _appManager;

		private SaveManager _saveManager;

		public int Id => 0;

		public bool HasUnreadMessages { get; private set; }

		public event Action<bool> OnUnreadMessagesChanged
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

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		public bool IsAvailable()
		{
			return false;
		}

		private void InitializeHelpshift()
		{
		}

		public void LeaveBreadcrumb(string message)
		{
		}

		public void ShowConversation()
		{
		}

		public void ShowFAQs()
		{
		}

		public void ShowFAQSection(string sectionId)
		{
		}

		public void LogoutUser()
		{
		}

		public void RequestUnreadMessageCount(bool shouldFetchFromServer)
		{
		}

		private string GetCurrentPlatformAppId()
		{
			return null;
		}

		private Dictionary<string, string> GetCustomMetadata()
		{
			return null;
		}

		private void SetUnreadMessages(bool hasUnreadMessages)
		{
		}

		[AsyncStateMachine(typeof(_003CHandleHelpshiftEvent_003Ed__29))]
		public void HandleHelpshiftEvent(string eventName, Dictionary<string, object> eventData)
		{
		}

		public void AuthenticationFailedForUser(HelpshiftAuthenticationFailureReason reason)
		{
		}
	}
}
