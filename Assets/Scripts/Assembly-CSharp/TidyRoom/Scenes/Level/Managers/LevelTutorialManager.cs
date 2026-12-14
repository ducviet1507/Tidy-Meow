using TidyRoom.Core.Flow.Actions.LevelTutorial;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Units;
using TidyRoom.Scenes.Level.Data;
using TidyRoom.Scenes.Level.UI.Tutorial;

namespace TidyRoom.Scenes.Level.Managers
{
	public class LevelTutorialManager : IManagerUnit
	{
		public const string TapTutorialKey = "LEVEL_TAP_TUTORIAL";

		public const string PinchTutorialKey = "LEVEL_PINCH_TUTORIAL";

		private const string LogTag = "[LevelTutorialManager]";

		private const int TapTutorialLevel = 1;

		private const int PinchTutorialLevel = 2;

		private const string ViewResource = "LevelTutorialView";

		private FlowManager _flowManager;

		private SaveManager _saveManager;

		private LevelTapTutorialFlowAction _tapAction;

		private LevelPinchTutorialFlowAction _pinchAction;

		private BoosterTutorialFlowAction _boosterAction;

		private LevelBoosterManager _boosterManager;

		private LevelTutorialView _view;

		private string _pendingDoneKey;

		public int Id => 0;

		public bool ReplacesTour => false;

		public BoosterType? PreparedBooster => null;

		public bool IsShowing => false;

		public string ActiveTutorialKey => null;

		public bool IsDonePending => false;

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		public void Prepare(LevelData level)
		{
		}

		public void PrepareRestored(LevelData level)
		{
		}

		private void PrepareBoosterTutorial(int levelNumber)
		{
		}

		private void PushBoosterTutorial(BoosterType boosterType, int levelNumber, string why)
		{
		}

		public void QueuePinchTutorial()
		{
		}

		public void Stop()
		{
		}

		public void MarkDone(string key)
		{
		}

		public void SaveDoneOnWin(int tryCount)
		{
		}

		public LevelTutorialView AcquireView()
		{
			return null;
		}

		public void ReleaseView()
		{
		}
	}
}
