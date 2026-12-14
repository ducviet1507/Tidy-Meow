using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace TidyRoom.Scenes.Start.Splash
{
	public class LevelLoadingPanel : LoadingPanel
	{
		[CompilerGenerated]
		private sealed class _003CFadeRoutine_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float delay;

			public LevelLoadingPanel _003C_003E4__this;

			public float targetAlpha;

			public float duration;

			public Action onComplete;

			private float _003CelapsedTime_003E5__2;

			private float _003CstartAlpha_003E5__3;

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
			public _003CFadeRoutine_003Ed__11(int _003C_003E1__state)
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
		private sealed class _003CShowLoadingText_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelLoadingPanel _003C_003E4__this;

			private int _003Cindex_003E5__2;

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
			public _003CShowLoadingText_003Ed__13(int _003C_003E1__state)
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
		private BoxCollider inputBlocker;

		[SerializeField]
		private TextMeshPro loadingText;

		[SerializeField]
		private SpriteRenderer logoSpriteRenderer;

		[SerializeField]
		private SpriteRenderer logoGlowSpriteRenderer;

		[SerializeField]
		private SpriteRenderer splashSpriteRenderer;

		private readonly WaitForSeconds _waitForSeconds;

		private string[] _loadingTexts;

		private string _loadingTextLocalized;

		private bool _playLoadingText;

		private Coroutine _fadeRoutine;

		private void OnDestroy()
		{
		}

		[IteratorStateMachine(typeof(_003CFadeRoutine_003Ed__11))]
		private IEnumerator FadeRoutine(float targetAlpha, float duration, float delay, Action onComplete)
		{
			return null;
		}

		private void SetTransparency(float value)
		{
		}

		[IteratorStateMachine(typeof(_003CShowLoadingText_003Ed__13))]
		private IEnumerator ShowLoadingText()
		{
			return null;
		}

		public override void Init()
		{
		}

		public override void FadeIn(Action onComplete)
		{
		}

		public override void FadeOut(float delay = 0f)
		{
		}
	}
}
