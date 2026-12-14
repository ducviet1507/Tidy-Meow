using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace TidyRoom.Core.Utils.Text
{
	public class CurvedTextAnimator : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CAnimateChar_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CurvedSingleText textMesh;

			public int index;

			public CurvedTextAnimator _003C_003E4__this;

			private float _003CstartScale_003E5__2;

			private float _003CendScale_003E5__3;

			private float _003CelapsedTime_003E5__4;

			private float _003Cduration_003E5__5;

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
			public _003CAnimateChar_003Ed__10(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CAnimateText_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CurvedTextAnimator _003C_003E4__this;

			public CurvedSingleText textMesh;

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
			public _003CAnimateText_003Ed__9(int _003C_003E1__state)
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

		public CurvedSingleText[] texts;

		private int _animatingText;

		public bool IsAnimating => false;

		private void Start()
		{
		}

		private void OnEnable()
		{
		}

		public void Init()
		{
		}

		public void ShowAllLetters()
		{
		}

		public void StartAnimation()
		{
		}

		[IteratorStateMachine(typeof(_003CAnimateText_003Ed__9))]
		private IEnumerator AnimateText(CurvedSingleText textMesh)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CAnimateChar_003Ed__10))]
		private IEnumerator AnimateChar(CurvedSingleText textMesh, int index)
		{
			return null;
		}
	}
}
