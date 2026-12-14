using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace TidyRoom.Scenes.Start.Splash
{
	public class SplashPanel : LoadingPanel
	{
		[CompilerGenerated]
		private sealed class _003CFadeRoutine_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float duration;

			public SplashPanel _003C_003E4__this;

			public float targetAlpha;

			public Action onComplete;

			private float _003CelapsedTime_003E5__2;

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
			public _003CFadeRoutine_003Ed__12(int _003C_003E1__state)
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
		private sealed class _003CShowLoadingText_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SplashPanel _003C_003E4__this;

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
			public _003CShowLoadingText_003Ed__14(int _003C_003E1__state)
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

		private const float DefaultRatio = 1.334f;

		private readonly WaitForSeconds _waitForSeconds;

		private string[] _loadingTexts;

		private string _loadingTextLocalized;

		private bool _playLoadingText;

		private Coroutine _fadeRoutine;

		private void OnDestroy()
		{
		}

		[IteratorStateMachine(typeof(_003CFadeRoutine_003Ed__12))]
		private IEnumerator FadeRoutine(float targetAlpha, float duration, Action onComplete)
		{
			return null;
		}

		private void SetTransparency(float value)
		{
		}

		[IteratorStateMachine(typeof(_003CShowLoadingText_003Ed__14))]
		private IEnumerator ShowLoadingText()
		{
			return null;
		}

		public void SetPlayLoadingText(bool playLoadingText)
		{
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
