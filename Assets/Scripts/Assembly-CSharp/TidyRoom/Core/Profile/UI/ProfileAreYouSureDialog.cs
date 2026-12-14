using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using TMPro;
using TidyRoom.Core.UI;
using TidyRoom.Core.UI.Common;
using UnityEngine;

namespace TidyRoom.Core.Profile.UI
{
	public class ProfileAreYouSureDialog : BaseDialog
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003COnYesClicked_003Ed__12 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ProfileAreYouSureDialog _003C_003E4__this;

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

		[SerializeField]
		private TextMeshPro userNameText;

		[Header("Buttons")]
		[SerializeField]
		private CustomButton closeButton;

		[SerializeField]
		private CustomButton yesButton;

		[SerializeField]
		private CustomButton noButton;

		private ProfileManager _profileManager;

		private string _userName;

		private bool _isConfirming;

		private ProfileManager ProfileManager => null;

		protected override void Awake()
		{
		}

		public void Initialize(string userName)
		{
		}

		public override void Close()
		{
		}

		[AsyncStateMachine(typeof(_003COnYesClicked_003Ed__12))]
		public void OnYesClicked()
		{
		}
	}
}
