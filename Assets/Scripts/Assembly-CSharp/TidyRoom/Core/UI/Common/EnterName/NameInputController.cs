using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using TMPro;
using TidyRoom.Backend;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Profile;
using UnityEngine;

namespace TidyRoom.Core.UI.Common.EnterName
{
	public class NameInputController : MonoBehaviour
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CSetUserNameAsync_003Ed__16 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public NameInputController _003C_003E4__this;

			private TaskAwaiter<bool> _003C_003Eu__1;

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

		public Canvas InputCanvas;

		public TMP_InputField InputField;

		public GameObject LoadingIcon;

		public GameObject EnterText;

		private SaveManager _saveManager;

		private CommandManager _commandManager;

		private ProfileManager _profileManager;

		private bool _isEnterClicked;

		public ProfileNameSource Source;

		public static event Action OnNameEntered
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

		private void Awake()
		{
		}

		private void OnDisable()
		{
		}

		public void OnEnterClicked()
		{
		}

		private void ShowFloatingText(string message)
		{
		}

		[AsyncStateMachine(typeof(_003CSetUserNameAsync_003Ed__16))]
		private void SetUserNameAsync()
		{
		}

		private bool IsNameValid(string inputFieldText, out string errorMessage)
		{
			errorMessage = null;
			return false;
		}
	}
}
