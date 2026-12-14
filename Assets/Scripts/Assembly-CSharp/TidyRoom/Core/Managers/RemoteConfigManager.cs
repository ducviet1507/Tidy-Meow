using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Firebase.RemoteConfig;
using Proto.TidyRoom.Backend;
using TidyRoom.Backend;
using TidyRoom.Backend.Command;
using TidyRoom.Backend.RemoteConfig;
using TidyRoom.Core.Units;
using TidyRoom.Marketing;

namespace TidyRoom.Core.Managers
{
	public class RemoteConfigManager : IManagerUnit, IInitializableUnit
	{
		private sealed class LiveApplyEntry
		{
			public string Key;

			public RemoteConfigApplyPoint Points;

			public bool IsSwitchable;

			public Func<string, string, bool> Apply;

			public bool IsPending;

			public string Trigger;
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CFetchAllRemoteConfigsSafe_003Ed__66 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public RemoteConfigManager _003C_003E4__this;

			public string reason;

			private CancellationTokenSource _003CwaitCts_003E5__2;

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
		private struct _003CFetchAndCheckAllRemoteConfigs_003Ed__69 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public RemoteConfigManager _003C_003E4__this;

			public string reason;

			private HashSet<string> _003CchangedConfigKeys_003E5__2;

			private FetchAllRemoteConfigsCommand _003Ccommand_003E5__3;

			private TaskAwaiter<FetchAllRemoteConfigsResponse> _003C_003Eu__1;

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
		private struct _003CFetchAndLoadConfig_003Ed__63 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public RemoteConfigManager _003C_003E4__this;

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
		private struct _003CLoad_003Ed__62 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public RemoteConfigManager _003C_003E4__this;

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
		private struct _003COnSceneChange_003Ed__59 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public RemoteConfigManager _003C_003E4__this;

			public GameSceneType nextScene;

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

		private const string LiveApplySwitchKey = "RemoteConfigLiveApply";

		private readonly Dictionary<string, LiveApplyEntry> _liveApplyEntries;

		private Dictionary<string, bool> _cachedLiveApplySwitches;

		private string _cachedLiveApplySwitchesSource;

		private const string LogTag = "[RemoteConfigManager]";

		private const int BackendWaitSeconds = 10;

		private readonly Dictionary<string, Action> _updateCallbacks;

		private bool _isFetchedThisSession;

		private SaveManager _saveManager;

		private CommandManager _commandManager;

		private SceneChangeManager _sceneChangeManager;

		private RemoteConfigData _remoteConfigData;

		private CancellationToken _session;

		public int Id => 0;

		private FirebaseRemoteConfig rc => null;

		public ConfigData ConfigData { get; private set; }

		public bool IsActive => false;

		public bool IsLoaded { get; private set; }

		public bool IsRemoteFetchCompleted { get; private set; }

		public bool IsBoostersFlagKnown => false;

		public bool IsFetchedThisSession => false;

		private bool IsSessionEnded => false;

		public static event Action OnConfigLoaded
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

		public static event Action OnRemoteConfigsChanged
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

		public event Action<string> OnConfigUpdated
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

		public void RegisterLiveApply(string key, RemoteConfigApplyPoint points, bool isSwitchable, Func<string, string, bool> apply)
		{
		}

		public void QueueLiveApply(string key, string trigger)
		{
		}

		public void RunSafePoint(RemoteConfigApplyPoint point, string at)
		{
		}

		private void QueueChangedLiveApplies(ICollection<string> changedKeys, string trigger)
		{
		}

		private bool TryQueue(string key, string trigger)
		{
			return false;
		}

		public bool IsLiveApplyOn(string key)
		{
			return false;
		}

		private void EnsureLiveApplySwitchesParsed()
		{
		}

		private static Dictionary<string, bool> ParseLiveApplySwitches(string source)
		{
			return null;
		}

		public void Bind()
		{
		}

		public void Initialize()
		{
		}

		private void OnMarketingDataUpdated(MarketingData _)
		{
		}

		public void Clear()
		{
		}

		[AsyncStateMachine(typeof(_003COnSceneChange_003Ed__59))]
		private void OnSceneChange(GameSceneType nextScene)
		{
		}

		private void LoadConfigFromLocalData()
		{
		}

		public void ResetRemoteConfigVersion()
		{
		}

		[AsyncStateMachine(typeof(_003CLoad_003Ed__62))]
		private void Load()
		{
		}

		[AsyncStateMachine(typeof(_003CFetchAndLoadConfig_003Ed__63))]
		private Task FetchAndLoadConfig()
		{
			return null;
		}

		private void LoadConfigData()
		{
		}

		public void RefetchRemoteConfigs(string reason = "refetch")
		{
		}

		[AsyncStateMachine(typeof(_003CFetchAllRemoteConfigsSafe_003Ed__66))]
		private Task FetchAllRemoteConfigsSafe(string reason)
		{
			return null;
		}

		private void LogFetchCancelled()
		{
		}

		private void UseCachedConfigs()
		{
		}

		[AsyncStateMachine(typeof(_003CFetchAndCheckAllRemoteConfigs_003Ed__69))]
		private Task FetchAndCheckAllRemoteConfigs(string reason)
		{
			return null;
		}

		private void ApplyChangedConfigs(ICollection<string> changedConfigKeys, string trigger)
		{
		}

		private List<string> ProcessConditions(string key, string localValue, bool shouldCheckConditions, List<Condition> sortedConditions)
		{
			return null;
		}

		private List<string> ReprocessConditions()
		{
			return null;
		}

		private EvaluationContext BuildEvaluationContext()
		{
			return null;
		}

		private void OnConfigUpdateListener(object _, ConfigUpdateEventArgs e)
		{
		}

		public void SubscribeToUpdateCallbacks(string key, Action callback)
		{
		}

		public bool TryGetBackendRemoteConfigValue<T>(string key, out T configValue)
		{
			configValue = default(T);
			return false;
		}

		private object GetRemoteConfigValue(string key, object defaultValue, Type type)
		{
			return null;
		}

		private object GetRemoteConfigValueBackend(string key, object defaultValue, Type type)
		{
			return null;
		}
	}
}
