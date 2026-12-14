using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using TidyRoom.Core.Units;
using TidyRoom.Scenes;
using TidyRoom.Scenes.Level.Managers;

namespace TidyRoom.Core.Managers
{
	public class SceneChangeManager : IManagerUnit, IInitializableUnit
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CHideLoadingAfterUnload_003Ed__35 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public SceneChangeManager _003C_003E4__this;

			public float delay;

			private float _003CstartTime_003E5__2;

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
		private struct _003CRunBeforeLoad_003Ed__31 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public SceneChangeManager _003C_003E4__this;

			public Func<Task<bool>> beforeLoad;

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

		private const string LogTag = "[SceneChangeManager]";

		private SceneContainer _sceneContainer;

		private LevelManager _levelManager;

		private CameraManager _cameraManager;

		private LoadingManager _loadingManager;

		private LevelDownloadManager _levelDownloadManager;

		private RemoteConfigManager _remoteConfigManager;

		public GameSceneType CurrentSceneType;

		private GameSceneType _switchedFrom;

		private bool _isFirstLoading;

		private bool _shouldShowLoading;

		private Stopwatch _stopwatch;

		private int MaxLoadTime;

		public int Id => 0;

		public bool IsBusy { get; private set; }

		public event Action<GameSceneType> OnSceneChange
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

		public event Action<GameSceneType> OnSceneReady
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

		public void SwitchToHomeScene(bool shouldShowLoading = false, Action onComplete = null)
		{
		}

		private void LoadHomeScene()
		{
		}

		public void SwitchToLevelScene(bool shouldShowLoading = false, Action onComplete = null, Func<Task<bool>> beforeLoad = null, Action onCancelled = null)
		{
		}

		[AsyncStateMachine(typeof(_003CRunBeforeLoad_003Ed__31))]
		private Task<bool> RunBeforeLoad(Func<Task<bool>> beforeLoad)
		{
			return null;
		}

		private void LoadLevelScene()
		{
		}

		private void BeginSceneSwitch(GameSceneType target, bool shouldShowLoading)
		{
		}

		private void SceneLoaded()
		{
		}

		[AsyncStateMachine(typeof(_003CHideLoadingAfterUnload_003Ed__35))]
		private void HideLoadingAfterUnload(float delay)
		{
		}

		private void SetupLevelSceneActions()
		{
		}

		private void SetupHomeSceneActions()
		{
		}
	}
}
