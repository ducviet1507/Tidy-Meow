using System;
using System.Diagnostics;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Proto.TidyRoom.Backend;
using UnityEngine;

namespace TidyRoom.Backend
{
	public static class CommandHelper
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CSendClientData_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			private CommandManager _003CcommandManager_003E5__2;

			private SendClientDataRequest _003Crequest_003E5__3;

			private TaskAwaiter<SendClientDataRequest> _003C_003Eu__1;

			private MainThreadAwaitable _003C_003Eu__2;

			private TaskAwaiter<SendClientDataResponse> _003C_003Eu__3;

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
		private struct _003CSendOnException_003Ed__15 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CTrySendDailyClientDataIfPayer_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			private DateTime _003Ctoday_003E5__2;

			private bool _003Csent_003E5__3;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CWaitCooldownThenFlushPending_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			private string _003Cpending_003E5__2;

			private TaskAwaiter _003C_003Eu__1;

			private MainThreadAwaitable _003C_003Eu__2;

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

		private const string LogTag = "[CommandHelper]";

		private const float DefaultExceptionSendCooldownSeconds = 60f;

		private static bool _exceptionCooldownActive;

		private static string _lastSentExceptionSignature;

		private static string _pendingDifferentExceptionSignature;

		private static bool _dailySendInProgress;

		private static float ExceptionSendCooldownSeconds => 0f;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Initialize()
		{
		}

		[AsyncStateMachine(typeof(_003CSendClientData_003Ed__9))]
		public static Task<bool> SendClientData()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CTrySendDailyClientDataIfPayer_003Ed__10))]
		public static Task TrySendDailyClientDataIfPayer()
		{
			return null;
		}

		private static uint AddLogToZip(ZipArchive zip, string logPath)
		{
			return 0u;
		}

		private static void OnLogReceived(string condition, string stackTrace, LogType type)
		{
		}

		private static void StartExceptionCooldown(string signature)
		{
		}

		[AsyncStateMachine(typeof(_003CWaitCooldownThenFlushPending_003Ed__14))]
		private static Task WaitCooldownThenFlushPending()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSendOnException_003Ed__15))]
		private static Task SendOnException()
		{
			return null;
		}

		private static string BuildExceptionSignature(string condition, string stackTrace)
		{
			return null;
		}
	}
}
