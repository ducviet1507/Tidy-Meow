using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Proto.TidyRoom.Backend;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Units;
using TidyRoom.Managers;

namespace TidyRoom.Backend
{
	public class DirectiveManager : IManagerUnit, IInitializableUnit
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CProcessDirectives_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public DirectiveManager _003C_003E4__this;

			private TaskAwaiter<ProcessDirectivesResponse> _003C_003Eu__1;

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
		private struct _003CRequestAndProcessDirectives_003Ed__15 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public DirectiveManager _003C_003E4__this;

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
		private struct _003CRequestDirectives_003Ed__16 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public DirectiveManager _003C_003E4__this;

			private TaskAwaiter<GetAllDirectivesResponse> _003C_003Eu__1;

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

		private CommandManager _commandManager;

		private SaveManager _saveManager;

		private InventoryManager _inventoryManager;

		private FlowManager _flowManager;

		private SceneChangeManager _sceneChangeManager;

		private AppManager _appManager;

		private readonly List<Directive> _directives;

		private bool _isProcessing;

		public int Id => 0;

		public void Bind()
		{
		}

		public void Initialize()
		{
		}

		public void Clear()
		{
		}

		private void OnSaveLoaded()
		{
		}

		private void OnSceneChange(GameSceneType nextScene)
		{
		}

		[AsyncStateMachine(typeof(_003CRequestAndProcessDirectives_003Ed__15))]
		private void RequestAndProcessDirectives()
		{
		}

		[AsyncStateMachine(typeof(_003CRequestDirectives_003Ed__16))]
		private Task RequestDirectives()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CProcessDirectives_003Ed__17))]
		private Task ProcessDirectives()
		{
			return null;
		}

		private void ProcessDeltaInventoryDirectives(Directive directive)
		{
		}

		private void ProcessSetInventoryDirectives(Directive directive)
		{
		}

		private void ProcessKVPDirectives(Directive directive)
		{
		}

		private void ProcessDeleteKVPDirectives(Directive directive)
		{
		}

		private void ProcessSetLevelDirective(Directive directive)
		{
		}

		private void ProcessSendClientDataDirective(Directive directive)
		{
		}

		private void ProcessInterstitialOverrideDirective(Directive directive)
		{
		}
	}
}
