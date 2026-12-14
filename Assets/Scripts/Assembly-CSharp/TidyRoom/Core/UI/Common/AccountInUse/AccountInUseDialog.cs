using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace TidyRoom.Core.UI.Common.AccountInUse
{
	public class AccountInUseDialog : BaseDialog
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003COnRestartClicked_003Ed__2 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public AccountInUseDialog _003C_003E4__this;

			private Awaitable.Awaiter _003C_003Eu__1;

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

		private const string LogTag = "[AccountInUseDialog]";

		private bool _isRestarting;

		[AsyncStateMachine(typeof(_003COnRestartClicked_003Ed__2))]
		public void OnRestartClicked()
		{
		}

		public override void Close()
		{
		}
	}
}
