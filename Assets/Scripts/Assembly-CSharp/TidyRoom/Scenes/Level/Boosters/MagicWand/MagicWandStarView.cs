using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TidyRoom.Core.Managers;
using TidyRoom.Scenes.Level.Room;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Boosters.MagicWand
{
	public class MagicWandStarView : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass33_0
		{
			public Vector3 start;
		}

		[CompilerGenerated]
		private sealed class _003CRun_003Ed__33 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public BoosterButtonView button;

			public MagicWandStarView _003C_003E4__this;

			public RoomItemModel item;

			private _003C_003Ec__DisplayClass33_0 _003C_003E8__1;

			public Action hit;

			private float _003Cz_003E5__2;

			private float _003CbuttonTop_003E5__3;

			private float _003Celapsed_003E5__4;

			private float _003Clast_003E5__5;

			private bool _003Cclear_003E5__6;

			private float _003Cside_003E5__7;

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
			public _003CRun_003Ed__33(int _003C_003E1__state)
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
		private sealed class _003CWait_003Ed__43 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float seconds;

			private float _003Celapsed_003E5__2;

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
			public _003CWait_003Ed__43(int _003C_003E1__state)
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

		private const string UiSortingLayer = "UI";

		[Header("Parts")]
		[Tooltip("Moves from the button to the item. Its particle systems (head and trail) and sprites are the star.")]
		[SerializeField]
		private Transform star;

		[Tooltip("The star's particle systems' root; played as the star appears, stopped (its trail fades) on impact.")]
		[SerializeField]
		private ParticleSystem starParticles;

		[Tooltip("Bursts on the item as the star hits it. Not under the star.")]
		[SerializeField]
		private ParticleSystem hitBurst;

		[Tooltip("Trails under the star, drawn from the launch to the hit (none: just the star's own stars).")]
		[SerializeField]
		private MagicWandTrail[] trails;

		[Header("Sizes (world units)")]
		[Tooltip("The star's scale. The head is about half the Magic Wand button's icon across (round 1 report: star size).")]
		[SerializeField]
		private float starScale;

		[Tooltip("The hit burst's scale for an item this many world units across (its larger side); bigger items get a bigger burst, within hitBurstScaleRange.")]
		[SerializeField]
		private float hitBurstScalePerUnit;

		[SerializeField]
		private Vector2 hitBurstScaleRange;

		[Header("Coming out of the button")]
		[Tooltip("Seconds the star takes to grow from nothing as it leaves the button's middle (it is already flying).")]
		[SerializeField]
		private float growDuration;

		[Tooltip("The star's tilt in degrees as it starts to come out (positive: counter-clockwise); it turns upright while it grows.")]
		[SerializeField]
		private float riseStartAngle;

		[Header("Flight")]
		[Tooltip("Seconds from the button's middle to the item, with no wait before (Cafer, round 5: full speed from the button into the hit).")]
		[SerializeField]
		private float flyDuration;

		[Tooltip("Linear: the star leaves the button already fast and hits at full speed.")]
		[SerializeField]
		private Ease flyEase;

		[Tooltip("The arc: how far its weight point lies from the middle of the straight line, at a right angle to it, as a share of the line's length (0: straight). It lies on the side that starts the star off upward, so the star swings out before it comes in to the item.")]
		[SerializeField]
		private float arcBend;

		[Tooltip("Turns the star spins on its way (0: none).")]
		[SerializeField]
		private float spinTurns;

		[Header("Sorting (UI layer)")]
		[Tooltip("While it comes out, the star draws this many orders below the button's base, so the button hides its lower part.")]
		[SerializeField]
		private int behindButtonOrders;

		[Tooltip("From the launch on: above the room and its items, under the HUD's top layers (the Magnifier's stars: 40).")]
		[SerializeField]
		private int flyingSortingOrder;

		[Tooltip("From the hit on, the item draws above every part of this view (star, trail, hit burst) during its pick: on the UI sorting layer, this many orders above the highest of them (Cafer, round 4). The parts' sorting groups go on the UI layer at flyingSortingOrder for it (the hit's own would draw it on the Particles layer, above everything).")]
		[SerializeField]
		private int itemAboveFxOrders;

		private Renderer[] _starRenderers;

		private int[] _starOrderOffsets;

		private Renderer[] _bodyRenderers;

		private int[] _bodyOrderOffsets;

		private Coroutine _play;

		private AudioManager _audioManager;

		public bool IsPlaying => false;

		public int ItemSortingOrder { get; private set; }

		private void Awake()
		{
		}

		private void LiftOverFx()
		{
		}

		public void Play(BoosterButtonView button, RoomItemModel item, Action hit)
		{
		}

		public void Stop()
		{
		}

		[IteratorStateMachine(typeof(_003CRun_003Ed__33))]
		private IEnumerator Run(BoosterButtonView button, RoomItemModel item, Action hit)
		{
			return null;
		}

		private Vector3 Control(Vector3 from, Vector3 to, float side)
		{
			return default(Vector3);
		}

		private static float ArcSide(Vector3 from, Vector3 to)
		{
			return 0f;
		}

		private static Vector3 ItemCenter(RoomItemModel item, float z)
		{
			return default(Vector3);
		}

		private static Vector3 Bezier(Vector3 a, Vector3 b, Vector3 c, float t)
		{
			return default(Vector3);
		}

		private static void PlayBurst(ParticleSystem burst, Vector3 position, float scale)
		{
		}

		private void ShowStarSprites(bool show)
		{
		}

		private void SetLayer(int layer)
		{
		}

		private static void CaptureOrders(Transform root, out Renderer[] renderers, out int[] offsets)
		{
			renderers = null;
			offsets = null;
		}

		private static void SetSorting(Renderer[] renderers, int[] offsets, int order)
		{
		}

		[IteratorStateMachine(typeof(_003CWait_003Ed__43))]
		private static IEnumerator Wait(float seconds)
		{
			return null;
		}
	}
}
