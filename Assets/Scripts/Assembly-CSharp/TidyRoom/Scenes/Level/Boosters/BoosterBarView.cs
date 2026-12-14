using DG.Tweening;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.Managers;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Boosters
{
	public class BoosterBarView : MonoBehaviour
	{
		[SerializeField]
		private BoosterButtonView[] buttons;

		[SerializeField]
		private BoosterEffectsView effects;

		[Tooltip("Decides when a booster button grows and shakes as a hint; its rules' and the shake's values.")]
		[SerializeField]
		private BoosterHintView hint;

		[Header("Corners (docked to the screen's bottom edge)")]
		[Tooltip("The booster in the bottom-left corner.")]
		[SerializeField]
		private BoosterType leftBooster;

		[Tooltip("The booster in the bottom-right corner.")]
		[SerializeField]
		private BoosterType rightBooster;

		[Tooltip("Height of the buttons' centres above the screen's bottom edge, in world units (T8 reference: 0.635).")]
		[SerializeField]
		private float bottomInset;

		[Tooltip("Room from the screen's left edge to the left button's centre, in world units (T8 reference: 0.567).")]
		[SerializeField]
		private float leftInset;

		[Tooltip("Room from the screen's right edge to the right button's centre, in world units (T8 reference: 0.54).")]
		[SerializeField]
		private float rightInset;

		[Header("Entrance (after the level's opening)")]
		[Tooltip("How far below its place a booster button starts, in world units.")]
		[SerializeField]
		private float entranceDistance;

		[SerializeField]
		private float entranceDuration;

		[Tooltip("Seconds after the opening before the first button moves.")]
		[SerializeField]
		private float entranceDelay;

		[Tooltip("Seconds between one button and the next (Magnifier first).")]
		[SerializeField]
		private float entranceStagger;

		[Tooltip("OutBack overshoot (DOTween's default is 1.70158).")]
		[SerializeField]
		private float entranceOvershoot;

		private LevelBoosterManager _boosterManager;

		private CollectManager _collectManager;

		private LoadingManager _loadingManager;

		private bool _isWaitingForOpening;

		private Sequence _entrance;

		public BoosterEffectsView Effects => null;

		public BoosterHintView Hint => null;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnRoundStarted()
		{
		}

		private void Update()
		{
		}

		private void PlayEntrance()
		{
		}

		public BoosterButtonView GetButton(BoosterType type)
		{
			return null;
		}

		private void Dock()
		{
		}
	}
}
