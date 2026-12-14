using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TidyRoom.Core.Graphics.Outline;
using TidyRoom.Core.Inventory;
using TidyRoom.Scenes.Level.Boosters.MagicWand;
using TidyRoom.Scenes.Level.Room;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Boosters
{
	public class BoosterEffectsView : MonoBehaviour
	{
		private class Pick
		{
			public Coroutine Routine;

			public SpriteRenderer Renderer;

			public Transform Item;

			public int RestLayer;

			public int RestOrder;

			public Vector3 RestScale;

			public void Restore()
			{
			}
		}

		private class RibbonFlight
		{
			public MagnifierTrailView View;

			public Coroutine Routine;
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass58_0
		{
			public BoosterEffectsView _003C_003E4__this;

			public float endDuration;

			public RoomItemModel item;

			public Vector3 buttonPosition;
		}

		[CompilerGenerated]
		private sealed class _003CMagicHandTake_003Ed__71 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Pick pick;

			public int? uiSortingOrder;

			public BoosterEffectsView _003C_003E4__this;

			public Action collect;

			private SpriteRenderer _003Crenderer_003E5__2;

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
			public _003CMagicHandTake_003Ed__71(int _003C_003E1__state)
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
		private sealed class _003CRibbonMagnifier_003Ed__58 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public BoosterEffectsView _003C_003E4__this;

			public RoomItemModel item;

			public Vector3 buttonPosition;

			public RibbonFlight flight;

			private _003C_003Ec__DisplayClass58_0 _003C_003E8__1;

			public Action mark;

			private MagnifierTrailView _003Cview_003E5__2;

			private float _003CbuttonTop_003E5__3;

			private bool _003Cclear_003E5__4;

			private float _003Celapsed_003E5__5;

			private float _003Clast_003E5__6;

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
			public _003CRibbonMagnifier_003Ed__58(int _003C_003E1__state)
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
		private sealed class _003CWait_003Ed__77 : IEnumerator<object>, IEnumerator, IDisposable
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
			public _003CWait_003Ed__77(int _003C_003E1__state)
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

		[Header("Magnifier: mark")]
		[Tooltip("Seconds the glow and the ring take to fade in (as the head shrinks into the item).")]
		[SerializeField]
		private float markFadeDuration;

		[Tooltip("Seconds the room takes to pan an off-screen marked item to the center.")]
		[SerializeField]
		private float markPanDuration;

		[Tooltip("Colour of the screen-space ring around the marked item.")]
		[SerializeField]
		private Color markOutlineColor;

		[Tooltip("Ring width in pixels of a 1080 px short screen side (OutlineTargets.Thickness).")]
		[SerializeField]
		private float markOutlineThickness;

		[Header("Magnifier: nothing new to mark")]
		[Tooltip("A press that finds nothing new to mark punches every item whose mark shows, all at once, and spends nothing. How much bigger the item gets at the punch's peak (0.1: 10%). The shape matches the tap's punch on a picked item (CollectManager: 0.24 s, vibrato 4, elasticity 0.5) at half its strength.")]
		[SerializeField]
		private float markedPunchStrength;

		[Tooltip("Seconds the punch takes; the item is back at its exact size at the end.")]
		[SerializeField]
		private float markedPunchDuration;

		[Tooltip("How many times the punch swings back and forth.")]
		[SerializeField]
		private int markedPunchVibrato;

		[Tooltip("0: the swing stays on the bigger side; 1: it shrinks below the item's size as much as it grows.")]
		[Range(0f, 1f)]
		[SerializeField]
		private float markedPunchElasticity;

		[Header("Magnifier: flight")]
		[Tooltip("Seconds the head takes from the button to the orbit; it leaves at the press (Cafer, 1.1).")]
		[SerializeField]
		private float streamDuration;

		[Tooltip("How far the star's curve bows up above the straight line as it leaves, in world units.")]
		[SerializeField]
		private float streamArcHeight;

		[Tooltip("Seconds a full turn around the item takes at the orbit's speed (the head joins it at that speed).")]
		[SerializeField]
		private float orbitDuration;

		[Tooltip("The last half turn, from the orbit's top to its bottom: how the head's speed and size run out (an ease-out brakes it softly to a stop as it shrinks to nothing). It enters at the orbit's speed, so its length follows from the ease's start slope (OutQuad: 0.3 s at a 0.3 s turn).")]
		[SerializeField]
		private Ease orbitEndEase;

		[Tooltip("Orbit radius as a share of the item's larger half size; it closes in to the last value as it ends.")]
		[SerializeField]
		private float orbitRadius;

		[SerializeField]
		private float orbitEndRadius;

		[Tooltip("Sorting order of the star and the puffs on the UI layer: above the room, under the HUD's top layers.")]
		[SerializeField]
		private int starSortingOrder;

		[Tooltip("The Magnifier's flight: a green glint at the tip of a green ribbon (MagnifierTrail.prefab). One per flight.")]
		[SerializeField]
		private MagnifierTrailView trailViewPrefab;

		[Tooltip("The ribbon (all the way) and its star (while it comes out) draw this many orders below the Magnifier button's base, so the button hides them until they are clear of its top.")]
		[SerializeField]
		private int ribbonBehindButtonOrders;

		[Tooltip("How far the ribbon's curve leaves along the orbit's direction before it joins it, as a share of the straight line from the button to the orbit (0: it joins head on, with a corner).")]
		[SerializeField]
		private float ribbonJoinShare;

		[Tooltip("The stream starts slowly (no speed at the button) and reaches the orbit at the orbit's own speed, so there is no brake where the two meet (Cafer, round 5). Off: a SmoothStep stream.")]
		[SerializeField]
		private bool ribbonMatchOrbitSpeed;

		[Header("Magic Hand: armed")]
		[Tooltip("Black sprite over the room's background art (under every item) while the Magic Hand is armed.")]
		[SerializeField]
		private SpriteRenderer dim;

		[Tooltip("How dark the background gets: 0 none, 1 black.")]
		[SerializeField]
		private float dimAlpha;

		[SerializeField]
		private float dimFadeDuration;

		[Header("Magic Hand: take")]
		[Tooltip("The ring's colour bands, counter-clockwise from the right.")]
		[SerializeField]
		private Color[] rainbowBands;

		[Tooltip("Ring width in pixels of a 1080 px short screen side.")]
		[SerializeField]
		private float rainbowThickness;

		[Tooltip("Seconds the rainbow ring shows before the item flies.")]
		[SerializeField]
		private float rainbowDuration;

		[SerializeField]
		private float rainbowFadeDuration;

		[Tooltip("Turns per second the bands travel around the item; 0 keeps them still, negative turns clockwise.")]
		[SerializeField]
		private float rainbowTurnsPerSecond;

		[Header("Magic Wand")]
		[Tooltip("The wand's star (round 4's GoldenR4: a gold ribbon, the hit star bursting all around, the item above it all from the hit on).")]
		[SerializeField]
		private MagicWandStarView magicWandStarPrefab;

		[Header("Magic Hand: pop")]
		[Tooltip("One clean pop with no wobble: the tapped item grows to this scale, then eases back to its size.")]
		[SerializeField]
		private float popScale;

		[SerializeField]
		private float popUpDuration;

		[SerializeField]
		private float popDownDuration;

		private readonly List<Pick> _picks;

		private Texture2D _bandTexture;

		private OutlineComposite _rainbow;

		private readonly List<SpriteRenderer> _rainbowTargets;

		private Tween _rainbowFade;

		private Tween _dimFade;

		private readonly List<MagicWandStarView> _magicWandStars;

		private readonly List<MagnifierTrailView> _ribbonViews;

		private readonly List<RibbonFlight> _ribbonFlights;

		public float MarkFadeDuration => 0f;

		public float MarkPanDuration => 0f;

		public Color MarkOutlineColor => default(Color);

		public float MarkOutlineThickness => 0f;

		private static RoomView Room => null;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void StopAll()
		{
		}

		public void PunchMarked(List<RoomItemModel> items)
		{
		}

		public virtual void PlayMagnifier(RoomItemModel item, Vector3 buttonPosition, Action mark)
		{
		}

		[IteratorStateMachine(typeof(_003CRibbonMagnifier_003Ed__58))]
		private IEnumerator RibbonMagnifier(RibbonFlight flight, RoomItemModel item, Vector3 buttonPosition, Action mark)
		{
			return null;
		}

		private Func<float, Vector3> StreamCurve(RoomItemModel item, Vector3 from, out float joinSpeed)
		{
			joinSpeed = default(float);
			return null;
		}

		private float StreamEase(float t, float endSlope)
		{
			return 0f;
		}

		private MagnifierTrailView TakeRibbonView()
		{
			return null;
		}

		private static float OrbitTurns(RoomItemModel item, Vector3 from)
		{
			return 0f;
		}

		private Vector3 OrbitPoint(RoomItemModel item, Vector3 from, float turns, float radius)
		{
			return default(Vector3);
		}

		private static Vector3 Bezier(Vector3 a, Vector3 b, Vector3 c, float t)
		{
			return default(Vector3);
		}

		public virtual void SetMagicHandArmed(bool armed, bool instant = false)
		{
		}

		private void SetDimAlpha(float alpha)
		{
		}

		private void FitDim()
		{
		}

		private void LateUpdate()
		{
		}

		public virtual void PlayCollect(BoosterType type, RoomItemModel item, Vector3 buttonPosition, Action pickStart, Action collect)
		{
		}

		private void StartPick(RoomItemModel item, Action collect, int? uiSortingOrder)
		{
		}

		[IteratorStateMachine(typeof(_003CMagicHandTake_003Ed__71))]
		private IEnumerator MagicHandTake(Pick pick, Action collect, int? uiSortingOrder)
		{
			return null;
		}

		private void ShowRainbow(SpriteRenderer target)
		{
		}

		private void HideRainbow(SpriteRenderer target)
		{
		}

		private void HideRainbows()
		{
		}

		private Bounds RainbowArea()
		{
			return default(Bounds);
		}

		private MagicWandStarView MagicWandStar()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CWait_003Ed__77))]
		private static IEnumerator Wait(float seconds)
		{
			return null;
		}
	}
}
