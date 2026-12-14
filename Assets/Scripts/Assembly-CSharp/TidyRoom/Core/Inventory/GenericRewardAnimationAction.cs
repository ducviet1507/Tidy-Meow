using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TidyRoom.Core.Flow;
using TidyRoom.Core.Managers;
using UnityEngine;

namespace TidyRoom.Core.Inventory
{
	public class GenericRewardAnimationAction : FlowAction
	{
		[CompilerGenerated]
		private sealed class _003CGenericRewardAnimationRoutine_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GenericRewardAnimationAction _003C_003E4__this;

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
			public _003CGenericRewardAnimationRoutine_003Ed__17(int _003C_003E1__state)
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

		private Coroutine _rewardAnimationRoutine;

		private GenericRewardAnimationConfig _rewardAnimationConfig;

		private GenericRewardAnimationView _animationObject;

		private GenericRewardAnimationView _animationObjectPrefab;

		private InventoryPackage _packageData;

		private string _title;

		private string _description;

		private int _flowType;

		private Sprite _sprite;

		public override GameSceneType SceneType => default(GameSceneType);

		public override bool AllowMultiple => false;

		public override int Type => 0;

		public GenericRewardAnimationAction(InventoryPackage packageData, GenericRewardAnimationFlowConfig rewardAnimationConfig)
		{
		}

		public override void Execute()
		{
		}

		[IteratorStateMachine(typeof(_003CGenericRewardAnimationRoutine_003Ed__17))]
		private IEnumerator GenericRewardAnimationRoutine()
		{
			return null;
		}

		public override void Kill()
		{
		}

		public override void Complete()
		{
		}
	}
}
