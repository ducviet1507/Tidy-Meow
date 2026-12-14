using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace TidyRoom.Core.Utils.Pooling
{
	public class FxWarmup
	{
		[CompilerGenerated]
		private sealed class _003CReleaseAfterDraw_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public FxWarmup _003C_003E4__this;

			private int _003Ci_003E5__2;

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
			public _003CReleaseAfterDraw_003Ed__5(int _003C_003E1__state)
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

		private const string LogTag = "[FxWarmup]";

		private const int Frames = 2;

		private readonly List<(FxPoolItem Item, int Lease)> _held;

		public static Vector3 ScreenCenter(float z)
		{
			return default(Vector3);
		}

		public T Hold<T>(T component) where T : Component
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CReleaseAfterDraw_003Ed__5))]
		public IEnumerator ReleaseAfterDraw()
		{
			return null;
		}
	}
}
