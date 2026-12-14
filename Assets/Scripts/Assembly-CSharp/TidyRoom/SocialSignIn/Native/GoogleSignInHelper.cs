using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace TidyRoom.SocialSignIn.Native
{
	public static class GoogleSignInHelper
	{
		private class CallbackProxy : AndroidJavaProxy
		{
			[StructLayout((LayoutKind)3)]
			[CompilerGenerated]
			private struct _003CDispatchError_003Ed__6 : IAsyncStateMachine
			{
				public int _003C_003E1__state;

				public AsyncVoidMethodBuilder _003C_003Et__builder;

				public CallbackProxy _003C_003E4__this;

				public string code;

				public string message;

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

			[StructLayout((LayoutKind)3)]
			[CompilerGenerated]
			private struct _003CDispatchSuccess_003Ed__5 : IAsyncStateMachine
			{
				public int _003C_003E1__state;

				public AsyncVoidMethodBuilder _003C_003Et__builder;

				public CallbackProxy _003C_003E4__this;

				public string idToken;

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

			private readonly Action<string> _onSuccess;

			private readonly Action<string, string> _onError;

			public CallbackProxy(Action<string> onSuccess, Action<string, string> onError)
				: base((string)null)
			{
			}

			public void onSuccess(string idToken)
			{
			}

			public void onError(string code, string message)
			{
			}

			[AsyncStateMachine(typeof(_003CDispatchSuccess_003Ed__5))]
			private void DispatchSuccess(string idToken)
			{
			}

			[AsyncStateMachine(typeof(_003CDispatchError_003Ed__6))]
			private void DispatchError(string code, string message)
			{
			}
		}

		private const string LogTag = "[GoogleSignInHelper]";

		public const string IosCanceledErrorCode = "-5";

		public const string AndroidCanceledErrorCode = "CANCELED";

		private const string PluginClass = "com.circlegames.tidyroom.signin.TidyRoomGoogleSignIn";

		private static readonly HashSet<CallbackProxy> PendingRequests;

		private static AndroidJavaObject CurrentActivity()
		{
			return null;
		}

		public static void SignIn(string webClientId, string iosClientId, string nonce, Action<string> onSuccess, Action<string, string> onError)
		{
		}

		public static void SignOut()
		{
		}
	}
}
