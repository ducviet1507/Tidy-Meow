using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TMPro;
using TidyRoom.Core.Managers;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Top.Timer
{
	public class TimerView : MonoBehaviour
	{
		private enum TimerFillType
		{
			Normal = 0,
			Freeze = 1
		}

		[CompilerGenerated]
		private sealed class _003CFillTimerCoroutine_003Ed__61 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float oldTime;

			public float oldMaxTime;

			public float duration;

			public TimerView _003C_003E4__this;

			public Action onComplete;

			private float _003CelapsedTime_003E5__2;

			private float _003CstartRatio_003E5__3;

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
			public _003CFillTimerCoroutine_003Ed__61(int _003C_003E1__state)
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

		private static readonly int Radius;

		private static readonly int Progress;

		private static readonly int FillColor;

		[SerializeField]
		private GameObject fillGroup;

		[SerializeField]
		private GameObject freezeFillGroup;

		[SerializeField]
		private SpriteRenderer freezeTimerFrame;

		[SerializeField]
		private SpriteRenderer freezeTimerBackground;

		[SerializeField]
		private GameObject warningGroup;

		[SerializeField]
		private SpriteRenderer[] warningSpriteRenderers;

		[SerializeField]
		private SpriteRenderer warningVignetteSpriteRenderer;

		[SerializeField]
		private TextMeshPro minuteText;

		[SerializeField]
		private TextMeshPro secondsText;

		[SerializeField]
		private Gradient timerShadowGradient;

		[SerializeField]
		private Gradient timerGradient;

		[SerializeField]
		private Gradient freezeTimerGradient;

		[SerializeField]
		private SpriteRenderer newTimerShaderSpriteRenderer;

		[SerializeField]
		private SpriteRenderer newTimerFreezeShaderSpriteRenderer;

		private Material _newTimerShaderSpriteRendererMaterial;

		private Material _newTimerFreezeShaderSpriteRendererMaterial;

		private Material _freezeTimerFrameMaterial;

		private Material _freezeTimerBackgroundMaterial;

		private float _currentTime;

		private float _maxTime;

		private float _lastFreezeTime;

		private bool _isFreezeActive;

		private float _freezeMaxTime;

		private float _freezeCurrentTime;

		private int _isLocked;

		private Tween _freezeUnloadTween;

		private float _freezeUnloadCounter;

		private Tween _fillTween;

		private Coroutine _fillCoroutine;

		private LevelManager _levelManager;

		private LevelTimeManager _levelTimeManager;

		private AudioManager _audioManager;

		private const int FirstWarningTime = 30;

		private const int SecondWarningTime = 20;

		private const int LastWarningTime = 10;

		private int _lastPlayedWarning;

		private bool _allowFirstWarning;

		private bool _allowSecondWarning;

		private bool IsFreezeUnloading => false;

		public void LockTimer()
		{
		}

		public void UnlockTimer()
		{
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void DestroyRuntimeMaterials()
		{
		}

		private static void DestroyRuntimeMaterial(Material material)
		{
		}

		private void UpdateFreezeTimer(float time)
		{
		}

		private void UpdateFreezeTimerState(bool setActive)
		{
		}

		private void ShowFreezeTimer()
		{
		}

		private void HideFreezeTimer()
		{
		}

		private void HandleLevelLoaded()
		{
		}

		public void Initialize(float setMaxTime)
		{
		}

		public void SetTime(float time)
		{
		}

		public void AddTime(float time)
		{
		}

		private void FillTimer()
		{
		}

		public void FillTimer(float addTime)
		{
		}

		public void FillTimer(float oldTime, float oldMaxTime, float duration = 0.4f, Action onComplete = null)
		{
		}

		[IteratorStateMachine(typeof(_003CFillTimerCoroutine_003Ed__61))]
		private IEnumerator FillTimerCoroutine(float oldTime, float oldMaxTime, float duration, Action onComplete)
		{
			return null;
		}

		private void UpdateTimerParts(float time)
		{
		}

		private void RefreshWarningGates(float time)
		{
		}

		private void SetWarning(float time)
		{
		}

		private void UpdateText(float time)
		{
		}

		private void UpdateFill(float ratio, TimerFillType timerFillType)
		{
		}

		private void UpdateTimerText(float time)
		{
		}

		private void SetText(TextMeshPro textMesh, string setText)
		{
		}
	}
}
