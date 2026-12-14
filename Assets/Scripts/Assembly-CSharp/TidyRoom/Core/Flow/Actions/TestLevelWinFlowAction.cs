using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TidyRoom.Core.Managers;
using TidyRoom.Scenes.Level.Data;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Core.Flow.Actions
{
	public class TestLevelWinFlowAction : FlowAction
	{
		[CompilerGenerated]
		private sealed class _003CNextLevelRoutine_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TestLevelWinFlowAction _003C_003E4__this;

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
			public _003CNextLevelRoutine_003Ed__14(int _003C_003E1__state)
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

		private const float SettleDelay = 0.8f;

		private const float ClearedTextDuration = 2f;

		private readonly LevelManager _levelManager;

		private Coroutine _coroutine;

		private bool _completed;

		public override GameSceneType SceneType => default(GameSceneType);

		public override bool AllowMultiple => false;

		public override int Type => 0;

		public override void Execute()
		{
		}

		private static string FormatStats(TestLevelStats stats)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CNextLevelRoutine_003Ed__14))]
		private IEnumerator NextLevelRoutine()
		{
			return null;
		}

		public override void Complete()
		{
		}
	}
}
