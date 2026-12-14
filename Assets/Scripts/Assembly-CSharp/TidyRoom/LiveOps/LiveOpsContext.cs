using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Proto.TidyRoom.Backend;
using TidyRoom.Backend;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Units;
using TidyRoom.Managers;
using TidyRoom.Scenes.Home.Context;

namespace TidyRoom.LiveOps
{
	public class LiveOpsContext : IManagerUnit, IInitializableUnit, ITickingUnit
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCheckAndProcessLiveOps_003Ed__22 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public LiveOpsContext _003C_003E4__this;

			public bool allowInputDisable;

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
		private struct _003CProcessLiveOps_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public LiveOpsContext _003C_003E4__this;

			public bool shouldSync;

			private TaskAwaiter<GetUserLiveopsDataResponse> _003C_003Eu__1;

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
		private struct _003CRequestActiveLiveops_003Ed__35 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public LiveOpsContext _003C_003E4__this;

			private TaskAwaiter<bool> _003C_003Eu__1;

			private TaskAwaiter<GetActiveLiveopsResponse> _003C_003Eu__2;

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
		private struct _003CRequestAndProcessLiveops_003Ed__34 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public LiveOpsContext _003C_003E4__this;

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
		private struct _003CWaitBackendTimeAndCheckHaveOfflineConnection_003Ed__43 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public int timeoutSeconds;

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

		private static readonly Dictionary<LiveOpsType, ALiveOpsManager> Managers;

		private Dictionary<LiveOpsType, ALiveOpsData> _liveOpsData;

		private LiveOpsDAO _liveOpsDAO;

		private SaveManager _saveManager;

		private CommandManager _commandManager;

		private AppManager _appManager;

		private SceneChangeManager _sceneChangeManager;

		private RemoteConfigManager _remoteConfigManager;

		private HomeSceneContext _homeSceneContext;

		public int Id => 0;

		public static bool IsInitialized { get; private set; }

		public static event Action OnLiveOpsInitialized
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

		public void ManualUpdate()
		{
		}

		private void OnSceneChange(GameSceneType nextScene)
		{
		}

		[AsyncStateMachine(typeof(_003CCheckAndProcessLiveOps_003Ed__22))]
		private Task CheckAndProcessLiveOps(bool allowInputDisable = true)
		{
			return null;
		}

		private void OnApplicationFocus()
		{
		}

		private ALiveOpsManager CreateLiveOpsManager(LiveOpsType type)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CProcessLiveOps_003Ed__25))]
		private Task ProcessLiveOps(bool shouldSync)
		{
			return null;
		}

		private bool TryRemoveExpiredLiveOps(LiveOpsType liveOpsType, long liveOpsId, ALiveOpsData backendALiveOpsData, ALiveOpsManager manager)
		{
			return false;
		}

		public static void PopulateLevelEndRequest(LevelEndRequest request)
		{
		}

		public static bool TryGetManager<T>(LiveOpsType liveOpsType, out T manager) where T : ALiveOpsManager
		{
			manager = null;
			return false;
		}

		public void Initialize()
		{
		}

		public static bool HasLoseWarning(out List<LiveOpsType> types)
		{
			types = null;
			return false;
		}

		public static bool HasLoseAnimation(out List<LiveOpsType> types)
		{
			types = null;
			return false;
		}

		private void OnHomeSceneActivate()
		{
		}

		private void InitializeLiveOps()
		{
		}

		[AsyncStateMachine(typeof(_003CRequestAndProcessLiveops_003Ed__34))]
		public Task RequestAndProcessLiveops()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CRequestActiveLiveops_003Ed__35))]
		private Task RequestActiveLiveops()
		{
			return null;
		}

		public void RemoveLiveOps(LiveOpsType liveOpsType, long liveOpsId)
		{
		}

		private void PushReturnToHomeSceneFlows(bool shouldDisableInput)
		{
		}

		private void PushAppOpenFlows(bool shouldDisableInput)
		{
		}

		private static bool CanPushHomeSceneFlows()
		{
			return false;
		}

		private void SubscribeToNotificationTopics()
		{
		}

		public bool TryGetLiveOpsId(LiveOpsType liveOpsType, out long id)
		{
			id = default(long);
			return false;
		}

		public static bool HaveOfflineConnection(bool checkBackendTime = false)
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CWaitBackendTimeAndCheckHaveOfflineConnection_003Ed__43))]
		public static Task<bool> WaitBackendTimeAndCheckHaveOfflineConnection(int timeoutSeconds)
		{
			return null;
		}
	}
}
