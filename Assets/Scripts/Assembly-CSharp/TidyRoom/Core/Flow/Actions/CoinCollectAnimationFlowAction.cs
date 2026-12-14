using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI.Collect.CoinCollect;
using TidyRoom.Core.UI.Shop;
using UnityEngine;

namespace TidyRoom.Core.Flow.Actions
{
	public class CoinCollectAnimationFlowAction : FlowAction
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass13_0
		{
			public CoinCollectAnimationFlowAction _003C_003E4__this;

			public CoinsButton target;

			internal bool _003CCoinCollectAnimation_003Eb__0()
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003CCoinCollectAnimation_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CoinCollectAnimationFlowAction _003C_003E4__this;

			private _003C_003Ec__DisplayClass13_0 _003C_003E8__1;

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
			public _003CCoinCollectAnimation_003Ed__13(int _003C_003E1__state)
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

		private Coroutine _coinCollectCoroutine;

		private CoinCollectAnimation _animationObject;

		private readonly int _amount;

		private readonly Vector3 _startPosition;

		public override GameSceneType SceneType => default(GameSceneType);

		public override bool AllowMultiple => false;

		public override int Type => 0;

		public CoinCollectAnimationFlowAction(int amount)
		{
		}

		public CoinCollectAnimationFlowAction(int amount, Vector3 startPosition)
		{
		}

		public override void Execute()
		{
		}

		[IteratorStateMachine(typeof(_003CCoinCollectAnimation_003Ed__13))]
		private IEnumerator CoinCollectAnimation()
		{
			return null;
		}

		public override void Kill()
		{
		}
	}
}
