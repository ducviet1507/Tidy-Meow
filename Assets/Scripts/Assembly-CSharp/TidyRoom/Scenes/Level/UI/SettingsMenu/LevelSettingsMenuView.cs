using TidyRoom.Core.Managers;
using TidyRoom.Core.UI.Common;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.SettingsMenu
{
	public class LevelSettingsMenuView : MonoBehaviour
	{
		private enum PauseRelease
		{
			Resume = 0,
			ResumeUnlogged = 1,
			Forget = 2
		}

		private readonly struct Leg
		{
			private readonly float _start;

			private readonly float _duration;

			private readonly AnimationCurve _curve;

			public float End => 0f;

			public Leg(float start, float duration, AnimationCurve curve)
			{
				_start = 0f;
				_duration = 0f;
				_curve = null;
			}

			public bool IsDone(float time)
			{
				return false;
			}

			public bool IsMoving(float time)
			{
				return false;
			}

			public float Evaluate(float time)
			{
				return 0f;
			}
		}

		[SerializeField]
		private CustomButton gearButton;

		[Tooltip("Spins: the gear's top sprite; its rest rotation is zero. The gear's Shadow sits outside it and turns with it through a RotationConstraint, so the shadow stays below the gear instead of circling it.")]
		[SerializeField]
		private Transform gearIcon;

		[Tooltip("A screen-wide collider behind the menu's buttons, on while the menu is open: a tap there closes it.")]
		[SerializeField]
		private CustomButton outsideBlocker;

		[Tooltip("Dims the level and the HUD while the menu is open; the gear and the menu's buttons draw above it.")]
		[SerializeField]
		private SpriteRenderer blackout;

		[Tooltip("The menu's buttons, in the order they come in. Each rests where it is placed in the prefab.")]
		[SerializeField]
		private Transform[] items;

		[SerializeField]
		private CustomButton quitButton;

		[Tooltip("Keeps the level paused (timer stopped) while the menu is open, as the pause dialog does.")]
		[SerializeField]
		private bool pauseLevelWhileOpen;

		[Header("Open")]
		[Tooltip("The least a button starts right of its place, in world units. On a screen wide enough that this would leave it in view (tablets), it starts further out: just past the screen's right edge.")]
		[SerializeField]
		private float slideDistance;

		[Tooltip("Seconds a button takes for the whole way in. A shorter way (a tap that turns the menu around) takes its share of it.")]
		[SerializeField]
		private float openDuration;

		[Tooltip("Seconds between one button and the next. Only buttons standing still wait their turn; one on its way turns around at once.")]
		[SerializeField]
		private float openStagger;

		[Tooltip("A button's way in over its time: 0 = where it starts, 1 = its place. A peak above 1 overshoots by that share of the way it travels.")]
		[SerializeField]
		private AnimationCurve openCurve;

		[Header("Close")]
		[SerializeField]
		private float closeDuration;

		[SerializeField]
		private float closeStagger;

		[Tooltip("A button's way out over its time: 0 = where it starts, 1 = outside the screen.")]
		[SerializeField]
		private AnimationCurve closeCurve;

		[Header("Blackout")]
		[Tooltip("The blackout's alpha while the menu is open.")]
		[SerializeField]
		private float blackoutAlpha;

		[Tooltip("Seconds the blackout takes to fade in, from the gear tap.")]
		[SerializeField]
		private float blackoutFadeInDuration;

		[Tooltip("Seconds the blackout takes to fade out, from the close.")]
		[SerializeField]
		private float blackoutFadeOutDuration;

		[Tooltip("The blackout's fade over its time, in and out: 0 = the alpha it starts from, 1 = the target. The default is OutQuad, the fade's ease before the hand-made motion.")]
		[SerializeField]
		private AnimationCurve fadeCurve;

		[Header("Gear spin")]
		[Tooltip("Degrees the gear turns from rest while the buttons come in (negative = clockwise); closing turns it back to rest. A multiple of the gear's tooth angle ends it looking as it started.")]
		[SerializeField]
		private float openSpin;

		[Tooltip("The gear's turn over its time: 0 = the angle it starts from, 1 = the target.")]
		[SerializeField]
		private AnimationCurve spinCurve;

		[Tooltip("Spins the gear back to rest while the buttons leave; off, it jumps back to rest.")]
		[SerializeField]
		private bool spinOnClose;

		private LevelManager _levelManager;

		private LevelBoosterManager _boosterManager;

		private GameStateManager _gameStateManager;

		private FlowManager _flowManager;

		private Vector3[] _restPositions;

		private float[] _leftExtents;

		private CustomButton[] _itemButtons;

		private float _time;

		private bool _isMoving;

		private float _staggerStart;

		private Leg[] _itemLegs;

		private Vector3[] _itemFrom;

		private Vector3[] _itemTo;

		private Leg _spinLeg;

		private float _spinFrom;

		private float _spinTo;

		private Leg _fadeLeg;

		private float _fadeFrom;

		private float _fadeTo;

		private bool _isOpen;

		private bool _hasPausedLevel;

		private float _gearAngle;

		public CustomButton GearButton => null;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnLevelLoaded()
		{
		}

		private void OnLevelEnded()
		{
		}

		private void OnGearClicked()
		{
		}

		private void Open()
		{
		}

		private void Close()
		{
		}

		private void StartMotion(bool isOpening)
		{
		}

		private static float Share(float way, float fullWay)
		{
			return 0f;
		}

		private void Update()
		{
		}

		private void Step()
		{
		}

		private void CloseInstantly(PauseRelease release)
		{
		}

		private void ResetState(PauseRelease release)
		{
		}

		private void StopMotion()
		{
		}

		private void ReleasePause(PauseRelease release)
		{
		}

		private void HideMenu()
		{
		}

		private void SetBlackoutAlpha(float alpha)
		{
		}

		private void OnQuitClicked()
		{
		}

		private void SetGearAngle(float angle)
		{
		}

		private Vector3 OutsidePosition(int index)
		{
			return default(Vector3);
		}

		private static float LeftExtent(Transform item)
		{
			return 0f;
		}

		private void SetItemsInteractable(bool isInteractable)
		{
		}

		private void HideItems()
		{
		}

		private void SetLevelPaused(bool isPaused)
		{
		}

		private void RecordAction(string action)
		{
		}
	}
}
