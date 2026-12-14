using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Google.Protobuf;
using Proto.TidyRoom.Backend;
using TidyRoom.Backend.Command;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.Lives;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Save;
using TidyRoom.Core.Units;
using TidyRoom.Managers;
using TidyRoom.Marketing;
using UnityEngine;

namespace TidyRoom.Backend
{
	public class CommandManager : IManagerUnit, IInitializableUnit
	{
		public enum PendingSyncRun
		{
			NotRun = 0,
			Offline = 1,
			Failed = 2,
			Restarting = 3
		}

		public enum NetworkQuality
		{
			Offline = 0,
			Low = 1,
			Medium = 2,
			Good = 3
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCheckAndHandleLogin_003Ed__74 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public CommandManager _003C_003E4__this;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

			private TaskAwaiter<bool> _003C_003Eu__2;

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
		private struct _003CCheckAndHandleSync_003Ed__71 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public CommandManager _003C_003E4__this;

			public CancellationToken cancellationToken;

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
		private struct _003CExecuteCommand_003Ed__65<TRequest, TResponse> : IAsyncStateMachine where TRequest : IMessage<TRequest> where TResponse : class, IMessage, new()
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<TResponse> _003C_003Et__builder;

			public CommandManager _003C_003E4__this;

			public BackendCommand<TRequest, TResponse> command;

			private TaskAwaiter<TResponse> _003C_003Eu__1;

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
		private struct _003CExecuteCommand_003Ed__66<TRequest, TResponse> : IAsyncStateMachine where TRequest : IMessage<TRequest> where TResponse : class, IMessage, new()
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<TResponse> _003C_003Et__builder;

			public CommandManager _003C_003E4__this;

			public BackendCommand<TRequest, TResponse> command;

			public CancellationToken cancellationToken;

			private TaskAwaiter<bool> _003C_003Eu__1;

			private TaskAwaiter<TResponse> _003C_003Eu__2;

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
		private struct _003CHandleAdStatsUpdated_003Ed__95 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<UpdateAdStatsResponse> _003C_003Et__builder;

			public CommandManager _003C_003E4__this;

			public AdStatsData adStats;

			private TaskAwaiter<UpdateAdStatsResponse> _003C_003Eu__1;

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
		private struct _003CHandleLogin_003Ed__75 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public CommandManager _003C_003E4__this;

			public CancellationToken cancellationToken;

			private LoginResponse _003CloginResponse_003E5__2;

			private TaskAwaiter<LoginResponse> _003C_003Eu__1;

			private TaskAwaiter<bool> _003C_003Eu__2;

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
		private struct _003CHandleMarketingUpdated_003Ed__94 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<UpdateMarketingResponse> _003C_003Et__builder;

			public MarketingData marketingData;

			public CommandManager _003C_003E4__this;

			private TaskAwaiter<UpdateMarketingResponse> _003C_003Eu__1;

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
		private struct _003CHandlePing_003Ed__97 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CancellationToken cancellationToken;

			public CommandManager _003C_003E4__this;

			private TaskAwaiter<bool> _003C_003Eu__1;

			private TaskAwaiter _003C_003Eu__2;

			private CancellationTokenSource _003Ctimeout_003E5__2;

			private DateTime _003CpingStart_003E5__3;

			private TaskAwaiter<PingResponse> _003C_003Eu__3;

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
		private struct _003CHandleSendLevelActionEntries_003Ed__84 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CommandManager _003C_003E4__this;

			public int levelNumber;

			public LevelActionEntries actionEntries;

			private TaskAwaiter<SendLevelActionEntriesResponse> _003C_003Eu__1;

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
		private struct _003CHandleSync_003Ed__76 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public CommandManager _003C_003E4__this;

			public CancellationToken cancellationToken;

			private TaskAwaiter<SyncDataResponse> _003C_003Eu__1;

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
		private struct _003CHandleUpdateLevel_003Ed__83 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public int levelNumber;

			public CommandManager _003C_003E4__this;

			private UpdateLevelCommand _003Ccommand_003E5__2;

			private TaskAwaiter<UpdateLevelResponse> _003C_003Eu__1;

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
		private struct _003CRetryAndHandleLogin_003Ed__73 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public CommandManager _003C_003E4__this;

			public CancellationToken cancellationToken;

			private TaskAwaiter<LoginResponse> _003C_003Eu__1;

			private TaskAwaiter<bool> _003C_003Eu__2;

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
		private struct _003CRunPendingSyncIfIdle_003Ed__70 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<PendingSyncRun> _003C_003Et__builder;

			public CommandManager _003C_003E4__this;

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
		private struct _003CSendInventoryAndWait_003Ed__90 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public CommandManager _003C_003E4__this;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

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
		private struct _003CSendInventoryChanges_003Ed__92 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CommandManager _003C_003E4__this;

			private float _003CwaitStart_003E5__2;

			private int _003CchangeCount_003E5__3;

			private UpdateInventoryRequest _003Crequest_003E5__4;

			private UpdateInventoryCommand _003Ccommand_003E5__5;

			private TaskAwaiter _003C_003Eu__1;

			private TaskAwaiter<UpdateInventoryResponse> _003C_003Eu__2;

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
		private struct _003CSendLoginCommand_003Ed__77 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<LoginResponse> _003C_003Et__builder;

			public CommandManager _003C_003E4__this;

			public CancellationToken cancellationToken;

			private LoginResponse _003CloginResponse_003E5__2;

			private TaskAwaiter<LoginResponse> _003C_003Eu__1;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CSendRaiseOnlyLevel_003Ed__81 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public int level;

			public bool catchUp;

			public CommandManager _003C_003E4__this;

			private UpdateLevelCommand _003Ccommand_003E5__2;

			private TaskAwaiter<UpdateLevelResponse> _003C_003Eu__1;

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
		private struct _003CSyncAndRestart_003Ed__72 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public CommandManager _003C_003E4__this;

			public CancellationToken cancellationToken;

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
		private struct _003CWaitForFrames_003Ed__99 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public CancellationToken cancellationToken;

			public int frameCount;

			private int _003Ci_003E5__2;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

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

		private const string LogTag = "[CommandManager]";

		private const int InventoryUpdateWaitFrames = 2;

		private const float InventoryUpdateMaxWaitSeconds = 0.5f;

		private const int PingResponsesRequiredForQuality = 5;

		private const int PingIntervalSeconds = 3;

		private SaveManager _saveManager;

		private ABManager _abManager;

		private AppManager _appManager;

		private bool _disableCommandExecution;

		private string _backendToken;

		private bool _syncNeeded;

		private bool _syncOngoing;

		private bool _loginOngoing;

		private int _sessionCommandId;

		private readonly List<(bool succeeded, int responseMs)> _pingResponseTimes;

		private readonly RequestSender _requestSender;

		private CancellationTokenSource _pingCancellationTokenSource;

		private bool _inventorySyncAllowed;

		private bool _inventoryChanged;

		private int _inventoryChangeCount;

		private bool _inventorySendRunning;

		private bool _inventoryRequestInFlight;

		private bool _inventoryResendPending;

		private bool _inventorySyncStopped;

		private bool _inventoryChangedDuringLogin;

		private bool _lastInventorySendLanded;

		private bool _cleared;

		public int Id => 0;

		public NetworkQuality CurrentNetworkQuality { get; private set; }

		public bool HaveOfflineConnection => false;

		public bool IsLoggedIn => false;

		public bool IsAccountInUse { get; private set; }

		public bool IsSessionExpired => false;

		public bool IsLevelSentAfterLogin { get; private set; }

		public bool ReadyToExecuteCommand => false;

		public bool IsLoginApplied => false;

		public Task AccountTransferCatchUp { get; private set; }

		public bool IsSyncOngoing => false;

		public bool IsCleared => false;

		public bool IsSyncPendingIdle => false;

		public event Action OnLoggedIn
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

		public void Initialize()
		{
		}

		public void Clear()
		{
		}

		[AsyncStateMachine(typeof(_003CExecuteCommand_003Ed__65<, >))]
		public Task<TResponse> ExecuteCommand<TRequest, TResponse>(BackendCommand<TRequest, TResponse> command) where TRequest : IMessage<TRequest> where TResponse : class, IMessage, new()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CExecuteCommand_003Ed__66<, >))]
		public Task<TResponse> ExecuteCommand<TRequest, TResponse>(BackendCommand<TRequest, TResponse> command, CancellationToken cancellationToken) where TRequest : IMessage<TRequest> where TResponse : class, IMessage, new()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CRunPendingSyncIfIdle_003Ed__70))]
		public Task<PendingSyncRun> RunPendingSyncIfIdle()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CCheckAndHandleSync_003Ed__71))]
		private Task<bool> CheckAndHandleSync(CancellationToken cancellationToken)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSyncAndRestart_003Ed__72))]
		private Task<bool> SyncAndRestart(CancellationToken cancellationToken)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CRetryAndHandleLogin_003Ed__73))]
		private Task<bool> RetryAndHandleLogin(CancellationToken cancellationToken)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CCheckAndHandleLogin_003Ed__74))]
		public Task<bool> CheckAndHandleLogin()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CHandleLogin_003Ed__75))]
		public Task<bool> HandleLogin(CancellationToken cancellationToken)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CHandleSync_003Ed__76))]
		private Task<bool> HandleSync(CancellationToken cancellationToken)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSendLoginCommand_003Ed__77))]
		private Task<LoginResponse> SendLoginCommand(CancellationToken cancellationToken)
		{
			return null;
		}

		private void SendLevelAfterLogin(LoginResponse loginResponse)
		{
		}

		private static void ApplyAccountTransferred(LoginResponse loginResponse, long previousUserId)
		{
		}

		private static void LockIfMovedAfterLogin()
		{
		}

		[AsyncStateMachine(typeof(_003CSendRaiseOnlyLevel_003Ed__81))]
		private Task SendRaiseOnlyLevel(int level, bool catchUp)
		{
			return null;
		}

		private bool ApplyProfile(SaveManager saveManager, Profile profile)
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CHandleUpdateLevel_003Ed__83))]
		public void HandleUpdateLevel(int levelNumber)
		{
		}

		[AsyncStateMachine(typeof(_003CHandleSendLevelActionEntries_003Ed__84))]
		public void HandleSendLevelActionEntries(int levelNumber, LevelActionEntries actionEntries)
		{
		}

		public void HandleInventoryUpdated()
		{
		}

		private void MarkInventoryUnsentWhileLoggedOut()
		{
		}

		private void MarkInventoryChangedDuringLogin()
		{
		}

		public void StopInventorySync()
		{
		}

		private void OnLoginApplied()
		{
		}

		[AsyncStateMachine(typeof(_003CSendInventoryAndWait_003Ed__90))]
		public Task<bool> SendInventoryAndWait()
		{
			return null;
		}

		private void ResendLostInventory()
		{
		}

		[AsyncStateMachine(typeof(_003CSendInventoryChanges_003Ed__92))]
		private void SendInventoryChanges()
		{
		}

		private static UpdateInventoryRequest CreateUpdateInventoryRequest(InventoryData inventory, LivesData lives)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CHandleMarketingUpdated_003Ed__94))]
		public Task<UpdateMarketingResponse> HandleMarketingUpdated(MarketingData marketingData)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CHandleAdStatsUpdated_003Ed__95))]
		public Task<UpdateAdStatsResponse> HandleAdStatsUpdated(AdStatsData adStats)
		{
			return null;
		}

		private void OnApplicationFocusInRetryLogin()
		{
		}

		[AsyncStateMachine(typeof(_003CHandlePing_003Ed__97))]
		private void HandlePing(CancellationToken cancellationToken)
		{
		}

		private static void AddAndShift<T>(List<T> list, T value, int maxCount)
		{
		}

		[AsyncStateMachine(typeof(_003CWaitForFrames_003Ed__99))]
		private static Task WaitForFrames(int frameCount, CancellationToken cancellationToken)
		{
			return null;
		}

		public NetworkQuality GetNetworkQuality()
		{
			return default(NetworkQuality);
		}

		public void OnPingReceived()
		{
		}

		public void OnSessionExpired(RequestAction action)
		{
		}
	}
}
