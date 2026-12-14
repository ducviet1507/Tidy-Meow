using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace TidyRoom.Core.Utils.Text
{
	public class TypeWriterAnimator : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CTypewriterEffect_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TypeWriterAnimator _003C_003E4__this;

			private TMP_TextInfo _003CtextInfo_003E5__2;

			private int _003CtotalCharacters_003E5__3;

			private int _003Ci_003E5__4;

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
			public _003CTypewriterEffect_003Ed__11(int _003C_003E1__state)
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

		[SerializeField]
		private TMP_Text textComponent;

		[SerializeField]
		private float delayBetweenLetters;

		[SerializeField]
		private bool playOnEnable;

		private Coroutine _typewriterCoroutine;

		private string _fullText;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		public void Play()
		{
		}

		public void Play(string text)
		{
		}

		public void Stop()
		{
		}

		public void SetSpeed(float delay)
		{
		}

		[IteratorStateMachine(typeof(_003CTypewriterEffect_003Ed__11))]
		private IEnumerator TypewriterEffect()
		{
			return null;
		}

		private void ShowAllCharacters()
		{
		}
	}
}
