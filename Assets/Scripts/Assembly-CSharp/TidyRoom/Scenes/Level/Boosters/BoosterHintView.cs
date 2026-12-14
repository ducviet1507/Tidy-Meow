using System.Collections.Generic;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.Managers;
using TidyRoom.Scenes.Level.Managers;
using TidyRoom.Scenes.Level.Room;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Boosters
{
	public class BoosterHintView : MonoBehaviour
	{
		public enum Rule
		{
			Idle = 1,
			Stuck = 2,
			Highlight = 4
		}

		internal const string LogTag = "[BoosterHint]";

		[SerializeField]
		private BoosterBarView bar;

		[Header("Rules")]
		[Tooltip("Rule 1: seconds without a move before the Magnifier shakes.")]
		[SerializeField]
		private float idleDelay;

		[Tooltip("Rule 4: seconds without a move after a Magnifier mark appears on a covered item before the Magic Hand shakes.")]
		[SerializeField]
		private float highlightWait;

		[Tooltip("Rule 2: the tray must be at least this share full: its items over its unlocked slots (0.5: half or more).")]
		[Range(0f, 1f)]
		[SerializeField]
		private float trayFullShare;

		[Tooltip("Rule 2, a covered wanted item on screen: the chance the Magic Hand shakes; else the Magic Wand.")]
		[Range(0f, 1f)]
		[SerializeField]
		private float handShare;

		[Tooltip("Seconds after any shake during which nothing shakes.")]
		[SerializeField]
		private float cooldown;

		[Header("Shake")]
		[Tooltip("The button's size at the shake's peak, as a multiple of its rest size.")]
		[SerializeField]
		private float growScale;

		[Tooltip("How far the button turns each way, in degrees.")]
		[SerializeField]
		private float angle;

		[Tooltip("Swings to one side and back to the other.")]
		[Min(1f)]
		[SerializeField]
		private int wiggles;

		[Tooltip("Seconds the whole shake takes, growing and settling back included.")]
		[SerializeField]
		private float duration;

		[Tooltip("The share of the duration it takes to grow, and again to settle back.")]
		[Range(0f, 0.5f)]
		[SerializeField]
		private float growShare;

		private readonly List<int> _types;

		private LevelBoosterManager _boosterManager;

		private CollectManager _collectManager;

		private RoomManager _roomManager;

		private LevelTutorialManager _tutorialManager;

		private LoadingManager _loadingManager;

		private float _idleTime;

		private float _highlightTime;

		private int _shownCoveredMarks;

		private float _cooldownLeft;

		private readonly List<RoomItemModel> _coveredMarks;

		private int _coveredMarksRemoveCount;

		private int _coveredMarksMarkCount;

		private readonly List<RoomItemModel> _coveredWanted;

		private bool _hasUncoveredWanted;

		private int _wantedScanVersion;

		private int _wantedScanRemoveCount;

		private bool _hasMagnifierTarget;

		private int _magnifierTargetVersion;

		private int _magnifierTargetRemoveCount;

		private int _magnifierTargetMarkCount;

		private readonly HashSet<Rule> _loggedBlocked;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnRoundStarted()
		{
		}

		private void OnBoosterUsed(BoosterType _)
		{
		}

		private void OnMove()
		{
		}

		private void Update()
		{
		}

		private bool CanHint()
		{
			return false;
		}

		private bool CanTry(Rule rule)
		{
			return false;
		}

		private bool TryStuck()
		{
			return false;
		}

		private bool TryShake(Rule rule, BoosterType type, string reason)
		{
			return false;
		}

		private void Shake(Rule rule, BoosterType type, string reason)
		{
		}

		private int CountShownCoveredMarks(out bool isOnScreen)
		{
			isOnScreen = default(bool);
			return 0;
		}

		private bool IsStuck(out bool isVisible)
		{
			isVisible = default(bool);
			return false;
		}

		private void ScanWanted()
		{
		}

		private bool HasMagnifierTarget()
		{
			return false;
		}

		private BoosterType? PickStuckBooster(bool isVisible)
		{
			return null;
		}

		public void Force(Rule rule)
		{
		}

		private bool HasCoveredWantedOnScreen()
		{
			return false;
		}
	}
}
