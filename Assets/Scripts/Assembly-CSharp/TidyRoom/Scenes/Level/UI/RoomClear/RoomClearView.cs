using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TidyRoom.Audio;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Utils.Text;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.RoomClear
{
	public class RoomClearView : MonoBehaviour
	{
		[Serializable]
		public class Emitter
		{
			public ParticleSystem System;

			public float Delay;

			public int Count;

			public bool OverrideColor;

			public Color Color;
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass34_0
		{
			public RoomClearView _003C_003E4__this;

			public LevelHudExit hudExit;

			public AudioManager audioManager;

			internal void _003CPlayRoutine_003Eb__0()
			{
			}

			internal void _003CPlayRoutine_003Eb__1()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CPlayRoutine_003Ed__34 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RoomClearView _003C_003E4__this;

			public LevelHudExit hudExit;

			private _003C_003Ec__DisplayClass34_0 _003C_003E8__1;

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
			public _003CPlayRoutine_003Ed__34(int _003C_003E1__state)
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

		[Header("HUD exit")]
		[SerializeField]
		private float hudExitDelay;

		[SerializeField]
		private float hudExitDuration;

		[SerializeField]
		private Ease hudExitEase;

		[SerializeField]
		private float hudExitOvershoot;

		[Tooltip("World units each HUD element travels.")]
		[SerializeField]
		private float hudExitDistance;

		[SerializeField]
		private float hudExitStagger;

		[Header("Title")]
		[SerializeField]
		private Transform title;

		[SerializeField]
		private CurvedTextAnimator titleText;

		[Tooltip("Point of the screen the title lands on, 0..1 from the bottom left. The UI camera's height is fixed, so a height here lines up with the same part of the top HUD on every screen shape.")]
		[SerializeField]
		private Vector2 titleScreenPoint;

		[SerializeField]
		private float titleScale;

		[SerializeField]
		private float titleDelay;

		[SerializeField]
		private float titleInDuration;

		[SerializeField]
		private Ease titleInEase;

		[Tooltip("How far above its spot the title starts, in world units.")]
		[SerializeField]
		private float titleDropHeight;

		[Tooltip("Scale added at the punch's peak after the title lands; 0 = no punch.")]
		[SerializeField]
		private float titlePunch;

		[SerializeField]
		private float titlePunchDuration;

		[SerializeField]
		private float titleHold;

		[SerializeField]
		private float titleOutDuration;

		[SerializeField]
		private Ease titleOutEase;

		[Header("Particles")]
		[Tooltip("Scaled to the visible screen when the beat plays; particle systems under it use Scaling Mode Shape and are laid out in screen units (-0.5..0.5).")]
		[SerializeField]
		private Transform screenFit;

		[SerializeField]
		private Emitter[] emitters;

		[Header("Sound")]
		[Tooltip("Played once through the AudioManager, so the game's sound setting applies.")]
		[SerializeField]
		private AudioClipType shimmerSound;

		[Tooltip("Seconds after Play.")]
		[SerializeField]
		private float shimmerSoundDelay;

		[Tooltip("Multiplies the clip's own volume.")]
		[SerializeField]
		private float shimmerSoundVolume;

		[Tooltip("Seconds the object lives after the hand-off, for the particles still in the air.")]
		[SerializeField]
		private float lingerAfterHandOff;

		private readonly List<Tween> _tweens;

		private Action _onHandOff;

		private LevelHudExit _hudExit;

		public float HandOffTime => 0f;

		private float TitlePunchTime => 0f;

		public void Play(LevelHudExit hudExit, Action onHandOff)
		{
		}

		[IteratorStateMachine(typeof(_003CPlayRoutine_003Ed__34))]
		private IEnumerator PlayRoutine(LevelHudExit hudExit)
		{
			return null;
		}

		public void Stop()
		{
		}

		private void HandOff()
		{
		}

		private void PlayTitle(UnityEngine.Camera camera)
		{
		}

		private void AppendPunch(Sequence sequence)
		{
		}

		private void PrepareEmitter(Emitter emitter)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
