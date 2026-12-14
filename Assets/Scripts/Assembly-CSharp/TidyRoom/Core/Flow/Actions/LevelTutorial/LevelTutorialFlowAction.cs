using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TidyRoom.Core.Managers;
using TidyRoom.Scenes.Level.Managers;

namespace TidyRoom.Core.Flow.Actions.LevelTutorial
{
	public abstract class LevelTutorialFlowAction : FlowAction
	{
		[CompilerGenerated]
		private sealed class _003CTickRoutine_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelTutorialFlowAction _003C_003E4__this;

			public int runId;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CTickRoutine_003Ed__22(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		protected readonly LevelTutorialManager TutorialManager;

		private readonly FlowManager _flowManager;

		private readonly GameStateManager _gameStateManager;

		private bool _isRunning;

		private bool _isCancelled;

		private int _runId;

		public override GameSceneType SceneType => default(GameSceneType);

		public override bool AllowMultiple => false;

		public override int Type => 0;

		public override void Execute()
		{
		}

		public override void Kill()
		{
		}

		public void Cancel()
		{
		}

		protected void Finish()
		{
		}

		protected abstract void Begin();

		protected abstract void Tick();

		protected abstract void End();

		protected virtual void Detach()
		{
		}

		private void Suspend()
		{
		}

		[IteratorStateMachine(typeof(_003CTickRoutine_003Ed__22))]
		private IEnumerator TickRoutine(int runId)
		{
			return null;
		}
	}
}
