using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TidyRoom.Core.Managers;
using UnityEngine;

namespace TidyRoom.Core.Flow.Actions
{
	public class LevelWinDialogAction : DialogAction
	{
		[CompilerGenerated]
		private sealed class _003CWinAnimationRoutine_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelWinDialogAction _003C_003E4__this;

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
			public _003CWinAnimationRoutine_003Ed__13(int _003C_003E1__state)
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

		private readonly LevelOperationManager _levelOperationManager;

		private Coroutine _levelWinCoroutine;

		private readonly int _baseCoinCount;

		private readonly int _coinCount;

		private Coroutine _coroutine;

		public override GameSceneType SceneType => default(GameSceneType);

		public override bool AllowMultiple => false;

		public override int Type => 0;

		public LevelWinDialogAction(int baseCoinCount, int coinCount)
		{
		}

		public override void Execute()
		{
		}

		[IteratorStateMachine(typeof(_003CWinAnimationRoutine_003Ed__13))]
		private IEnumerator WinAnimationRoutine()
		{
			return null;
		}

		public override void Complete()
		{
		}
	}
}
