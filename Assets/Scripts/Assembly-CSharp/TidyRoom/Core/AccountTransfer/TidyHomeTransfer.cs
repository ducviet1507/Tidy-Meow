using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Proto.TidyRoom.Backend;
using TidyRoom.Backend;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI.Common.Announcement;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Core.AccountTransfer
{
	public static class TidyHomeTransfer
	{
		private enum LoginWait
		{
			Applied = 0,
			NotApplied = 1,
			Restarting = 2
		}

		private enum CodeOutcome
		{
			Made = 0,
			Failed = 1,
			Restarting = 2,
			Moved = 3
		}

		[Serializable]
		private class HandedCode
		{
			public long UserId;

			public string BindingHash;

			public string Code;

			public long MadeAt;

			public long ExpiresAt;
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCreateCode_003Ed__57 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<(string code, CodeOutcome outcome)> _003C_003Et__builder;

			public CommandManager commandManager;

			public AccountTransferConfigData config;

			private string _003Cbinding_003E5__2;

			private SaveManager _003CsaveManager_003E5__3;

			private CodeOutcome _003CstopAfterLogin_003E5__4;

			private CodeOutcome _003CstopAfterPush_003E5__5;

			private CodeOutcome _003CstopAfterInventory_003E5__6;

			private long _003CuserId_003E5__7;

			private CodeOutcome _003CstopAfterCreate_003E5__8;

			private TaskAwaiter<bool> _003C_003Eu__1;

			private TaskAwaiter<LoginWait> _003C_003Eu__2;

			private TaskAwaiter<CreateAccountTransferCodeResponse> _003C_003Eu__3;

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
		private struct _003CRestartAfterLogin_003Ed__28 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			private CommandManager _003CcommandManager_003E5__2;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CRestartIntoLock_003Ed__29 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			private CommandManager _003CcommandManager_003E5__2;

			private Awaitable.Awaiter _003C_003Eu__1;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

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
		private struct _003CTransfer_003Ed__52 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public AccountTransferConfigData config;

			private TaskAwaiter _003C_003Eu__1;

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
		private struct _003CTransferOnce_003Ed__53 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public AccountTransferConfigData config;

			private CommandManager _003CcommandManager_003E5__2;

			private string _003Ccode_003E5__3;

			private CodeOutcome _003Coutcome_003E5__4;

			private float _003Cstart_003E5__5;

			private TaskAwaiter<(string code, CodeOutcome outcome)> _003C_003Eu__1;

			private MainThreadAwaitable _003C_003Eu__2;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__3;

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
		private struct _003CWaitForLoginApplied_003Ed__49 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<LoginWait> _003C_003Et__builder;

			public CommandManager commandManager;

			private float _003Cstart_003E5__2;

			private TaskAwaiter<CommandManager.PendingSyncRun> _003C_003Eu__1;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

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

		private const string LogTag = "[TidyHomeTransfer]";

		public const string TransferToTidyHomeAction = "TransferToTidyHome";

		public const string OpenTidyHomeAction = "OpenTidyHome";

		private static bool _transferRunning;

		private const float OpenWaitSeconds = 15f;

		private static float _openWaitStart;

		private static readonly HashSet<RequestAction> SendsAllowedAfterTransfer;

		private static AnnouncementDialog _migratedScreen;

		private const string StepButtonTapped = "ButtonTapped";

		private const string StepProgressSync = "ProgressSync";

		private const string StepCodeCreate = "CodeCreate";

		private const string StepHandOver = "HandOver";

		private const string StepMigratedScreenShown = "MigratedScreenShown";

		private const string StepOpenTidyHomeTapped = "OpenTidyHomeTapped";

		private const string ResultOk = "Ok";

		private const string ResultFailed = "Failed";

		private const string ResultWithoutCode = "WithoutCode";

		private const float LoginAppliedWaitSeconds = 10f;

		private const float SyncWaitSeconds = 30f;

		private const float HandOverCooldownSeconds = 5f;

		internal const string HandedCodeKey = "TidyHomeTransferHandedCode";

		private const string ResultReused = "Reused";

		private const long ReuseExpiryMarginSeconds = 3600L;

		private static bool IsAvailable => false;

		public static bool AppliesHere => false;

		private static CommandManager CurrentCommandManager => null;

		public static bool SendLevelAfterLoginEnabled => false;

		public static bool IsLocked => false;

		private static bool MigratedScreenUp => false;

		private static bool OpenReady(CommandManager commandManager)
		{
			return false;
		}

		public static bool BlocksSend(RequestAction action)
		{
			return false;
		}

		private static AccountTransferConfigData CurrentConfig()
		{
			return null;
		}

		public static bool HandleButtonAction(string action)
		{
			return false;
		}

		public static string CurrentDeviceIdForLogin()
		{
			return null;
		}

		public static void LockIfMovedAfterLogin()
		{
		}

		public static bool LockIfMoved(AccountTransferConfigData config)
		{
			return false;
		}

		private static void FreezeLevelIfLocked(LevelManager levelManager)
		{
		}

		public static bool LockIfMovedAtStart()
		{
			return false;
		}

		private static bool SceneUp()
		{
			return false;
		}

		public static void LeaveMigratedScreenIfUnlocked()
		{
		}

		[AsyncStateMachine(typeof(_003CRestartAfterLogin_003Ed__28))]
		private static void RestartAfterLogin()
		{
		}

		[AsyncStateMachine(typeof(_003CRestartIntoLock_003Ed__29))]
		private static void RestartIntoLock()
		{
		}

		public static void StartLocked()
		{
		}

		private static void ShowMigratedScreen()
		{
		}

		private static void LogStep(string step, string result, string path = null)
		{
		}

		[AsyncStateMachine(typeof(_003CWaitForLoginApplied_003Ed__49))]
		private static Task<LoginWait> WaitForLoginApplied(CommandManager commandManager)
		{
			return null;
		}

		public static AnnouncementDialogConfig MigratedScreenConfig()
		{
			return null;
		}

		private static Dictionary<string, string> Texts(string term)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CTransfer_003Ed__52))]
		private static void Transfer(AccountTransferConfigData config)
		{
		}

		[AsyncStateMachine(typeof(_003CTransferOnce_003Ed__53))]
		private static Task TransferOnce(AccountTransferConfigData config)
		{
			return null;
		}

		private static void ShowRetryToast()
		{
		}

		private static CodeOutcome? StopReason(CommandManager commandManager)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CCreateCode_003Ed__57))]
		private static Task<(string, CodeOutcome)> CreateCode(CommandManager commandManager, AccountTransferConfigData config)
		{
			return null;
		}

		private static void RememberCode(long userId, string binding, string code, long expiresAt)
		{
		}

		private static string ReusableCode(long userId, string binding, AccountTransferConfigData config)
		{
			return null;
		}

		public static void ForgetHandedCode()
		{
		}

		private static string HashBinding(string binding)
		{
			return null;
		}
	}
}
