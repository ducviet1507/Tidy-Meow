using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using TidyRoom.Backend;
using TidyRoom.Core.UI.Common.NoNetwork;
using TidyRoom.Core.Units;
using TidyRoom.Managers;

namespace TidyRoom.Core.Managers
{
	public class NetworkManager : IManagerUnit, IInitializableUnit
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCheckReachabilityLoop_003Ed__20 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CancellationToken cancellationToken;

			public NetworkManager _003C_003E4__this;

			private TaskAwaiter _003C_003Eu__1;

			private TaskAwaiter<Task> _003C_003Eu__2;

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

		private const int CHECK_INTERVAL_MS = 3000;

		private CancellationTokenSource _cancellationTokenSource;

		private DialogManager _dialogManager;

		private AppManager _appManager;

		private AdManager _adManager;

		private NoNetworkDialog _noNetworkDialog;

		private SceneChangeManager _sceneChangeManager;

		private CommandManager _commandManager;

		private bool _isActive;

		public int Id => 0;

		public bool IsOnline { get; private set; }

		public void Bind()
		{
		}

		private void OnSceneReady(GameSceneType sceneType)
		{
		}

		private void OnApplicationStart()
		{
		}

		public void Initialize()
		{
		}

		public void Clear()
		{
		}

		[AsyncStateMachine(typeof(_003CCheckReachabilityLoop_003Ed__20))]
		private void CheckReachabilityLoop(CancellationToken cancellationToken)
		{
		}

		private Task ShowNoNetworkDialog()
		{
			return null;
		}
	}
}
