using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Proto.TidyRoom.Backend;
using TidyRoom.Analytics;
using TidyRoom.Backend;
using TidyRoom.Backend.Command;
using TidyRoom.Core.Save;
using TidyRoom.Core.Units;
using TidyRoom.Managers;
using TidyRoom.Scenes.Level.Managers;

namespace TidyRoom.Core.Managers
{
	public class SaveManager : IManagerUnit, IInitializableUnit
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CLoad_003Ed__31 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public SaveManager _003C_003E4__this;

			private Stopwatch _003CstopWatch_003E5__2;

			private long _003ClastTime_003E5__3;

			private bool _003CloginSuccess_003E5__4;

			private TaskAwaiter<bool> _003C_003Eu__1;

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
		private struct _003CPushProgressForAccountTransfer_003Ed__59 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public SaveManager _003C_003E4__this;

			private Dictionary<string, string> _003CserverValues_003E5__2;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

			private TaskAwaiter<UpdateLevelResponse> _003C_003Eu__2;

			private TaskAwaiter<GetAllKeyValuePairResponse> _003C_003Eu__3;

			private List<KeyValuePair<string, string>>.Enumerator _003C_003E7__wrap2;

			private TaskAwaiter<UpdateKeyValuePairResponse> _003C_003Eu__4;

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
		private struct _003CRegisterIAP_003Ed__73 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public SaveManager _003C_003E4__this;

			public string offerId;

			public int cent;

			public string currency;

			public IAPManager.ReceiptResponse receipt;

			public long specialOfferId;

			private TaskAwaiter<PurchaseVerificationResult> _003C_003Eu__1;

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
		private struct _003CSendServerLevel_003Ed__55 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public int level;

			public SaveManager _003C_003E4__this;

			public CancellationToken session;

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
		private struct _003CSendServerRound_003Ed__56 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public SaveManager _003C_003E4__this;

			public CancellationToken session;

			public int level;

			private TaskAwaiter<UpdateKeyValuePairResponse> _003C_003Eu__1;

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
		private struct _003CSendUnsentLevel_003Ed__97 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public SaveManager _003C_003E4__this;

			private int _003Clevel_003E5__2;

			private UpdateLevelCommand _003Ccommand_003E5__3;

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
		private struct _003CSetAvatarAsync_003Ed__99 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public string avatarKey;

			public SaveManager _003C_003E4__this;

			private TaskAwaiter<UpdateAvatarResponse> _003C_003Eu__1;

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
		private struct _003CSetUserNameAsync_003Ed__98 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public string userName;

			public bool countAsChange;

			public SaveManager _003C_003E4__this;

			public CancellationToken cancellationToken;

			private TaskAwaiter<UpdateUsernameResponse> _003C_003Eu__1;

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
		private struct _003CSyncSingleLevelToServer_003Ed__54 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public SaveManager _003C_003E4__this;

			private CancellationToken _003Csession_003E5__2;

			private int _003Clevel_003E5__3;

			private bool _003CroundFirst_003E5__4;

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
		private struct _003CVerifyIAP_003Ed__75 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<PurchaseVerificationResult> _003C_003Et__builder;

			public string offerId;

			public IAPManager.ReceiptResponse receipt;

			public int cent;

			public string currency;

			public long specialOfferId;

			public SaveManager _003C_003E4__this;

			private TaskAwaiter<PurchaseVerificationResponse> _003C_003Eu__1;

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

		private const string LogTag = "[SaveManager]";

		public SaveData UserSaveData;

		private AppManager _appManager;

		private LevelManager _levelManager;

		private CommandManager _commandManager;

		private ABManager _abManager;

		private AnalyticsManager _analyticsManager;

		private RemoteConfigManager _remoteConfigManager;

		private bool _cleared;

		public const int LegacyRoundOnlyValue = 1;

		private static readonly (int LastBuild, int Length, bool ParkedOnServer)[] ShippedCampaigns;

		private bool _isSyncingSingleLevel;

		private bool _isSingleLevelSyncRequested;

		public int Id => 0;

		public bool IsLoaded { get; private set; }

		public bool LoginSucceeded { get; private set; }

		private bool IsSingleLevelServerPending => false;

		public int LoginLevel => 0;

		private int ServerRound => 0;

		private bool IsServerRoundPending => false;

		public int DisplayLevel => 0;

		public bool HasUnsentProgress => false;

		public static event Action OnSaveLoaded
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

		public void Initialize()
		{
		}

		public void Save()
		{
		}

		public void OnInventoryUpdated()
		{
		}

		public void OnLivesUpdated(int _)
		{
		}

		public void LevelWin()
		{
		}

		public void LevelLose()
		{
		}

		public void SendLevelEndCommand(bool isWin)
		{
		}

		[AsyncStateMachine(typeof(_003CLoad_003Ed__31))]
		public void Load()
		{
		}

		private void OnLoggedIn()
		{
		}

		private void OnApplicationQuit()
		{
		}

		private SaveData LoadLocalSaveData()
		{
			return null;
		}

		public static int CampaignLengthOfBuild(int buildNumber)
		{
			return 0;
		}

		public static int LevelFromLegacyRound(int level, int round, int writerCampaignLength)
		{
			return 0;
		}

		public static int LevelFromLegacyRound(int level, int round)
		{
			return 0;
		}

		private static bool IsParkedLevel(int level)
		{
			return false;
		}

		public void SetCurrentLevel(int level)
		{
		}

		public static void SetPendingServerPair(int level, int round)
		{
		}

		private static bool TryGetPendingServerPair(out int level, out int round)
		{
			level = default(int);
			round = default(int);
			return false;
		}

		[AsyncStateMachine(typeof(_003CSyncSingleLevelToServer_003Ed__54))]
		private void SyncSingleLevelToServer()
		{
		}

		[AsyncStateMachine(typeof(_003CSendServerLevel_003Ed__55))]
		private Task<bool> SendServerLevel(int level, CancellationToken session)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSendServerRound_003Ed__56))]
		private Task<bool> SendServerRound(int level, CancellationToken session)
		{
			return null;
		}

		private static bool Landed(object response, CancellationToken session, string what)
		{
			return false;
		}

		public bool MaySendRaiseOnlyLevel(bool transferCatchUp)
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CPushProgressForAccountTransfer_003Ed__59))]
		public Task<bool> PushProgressForAccountTransfer()
		{
			return null;
		}

		public void ApplyAdminRound(string value)
		{
		}

		private void ApplySyncedLevel(int localLevel, int serverLevel, int serverRound)
		{
		}

		private static int SyncedRound(SyncDataResponse sync)
		{
			return 0;
		}

		public (int, bool) GetCurrentLevel()
		{
			return default((int, bool));
		}

		public void IncreaseLevel()
		{
		}

		public bool ContainsKeyValue(string key)
		{
			return false;
		}

		public bool TryGetKeyValue(string key, out string value)
		{
			value = null;
			return false;
		}

		public bool TryGetKeyValue<T>(string key, out T value)
		{
			value = default(T);
			return false;
		}

		public bool ForceAddKeyValue(string key, object value)
		{
			return false;
		}

		public bool TryRemoveKeyValue(string key)
		{
			return false;
		}

		public bool TryAddKeyValue(string key, object value)
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CRegisterIAP_003Ed__73))]
		public Task<bool> RegisterIAP(string offerId, int cent, string currency, IAPManager.ReceiptResponse receipt, long specialOfferId = 0L)
		{
			return null;
		}

		public void RecordIAP(string offerId, int cent)
		{
		}

		[AsyncStateMachine(typeof(_003CVerifyIAP_003Ed__75))]
		public Task<PurchaseVerificationResult> VerifyIAP(string offerId, int cent, string currency, IAPManager.ReceiptResponse receipt, long specialOfferId = 0L)
		{
			return null;
		}

		public void DeleteLocalSave(bool shouldQuit = true)
		{
		}

		public int GetSignedCurrentLevelNumber()
		{
			return 0;
		}

		public void HandleSyncData(SyncDataResponse sync)
		{
		}

		private void ApplySyncedProgress(SyncDataResponse sync)
		{
		}

		private void MergeSyncedInventory(SyncDataResponse sync)
		{
		}

		private void MarkLevelKeptAboveServer(int localLevel, int serverLevel)
		{
		}

		private static string DescribeUnsentProgress()
		{
			return null;
		}

		public void MarkLevelUnsent(string what, RequestAction action, RequestFailure failure)
		{
		}

		private void MarkLevelEndUnsent(string what, long firstTryWinCount, RequestFailure failure)
		{
		}

		public void MarkInventoryUnsent(string what, RequestFailure failure)
		{
		}

		private void MarkUnsent(string message)
		{
		}

		private bool ShouldMarkUnsent(RequestAction action, RequestFailure failure)
		{
			return false;
		}

		public void OnLevelLanded(int level, string what)
		{
		}

		private void OnLevelEndLanded(int level, long firstTryWinCount, string what)
		{
		}

		public void OnInventoryLanded()
		{
		}

		private void OnUnsentPartCleared()
		{
		}

		private void ClearUnsentProgress(string reason)
		{
		}

		private (bool, bool) KeepsLocalProgressOnSync(int localLevel, int syncLevel, int syncRound)
		{
			return default((bool, bool));
		}

		private void PushUnsentProgress(string trigger)
		{
		}

		[AsyncStateMachine(typeof(_003CSendUnsentLevel_003Ed__97))]
		private void SendUnsentLevel()
		{
		}

		[AsyncStateMachine(typeof(_003CSetUserNameAsync_003Ed__98))]
		public Task<bool> SetUserNameAsync(string userName, bool countAsChange = false, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSetAvatarAsync_003Ed__99))]
		public Task<bool> SetAvatarAsync(string avatarKey)
		{
			return null;
		}
	}
}
