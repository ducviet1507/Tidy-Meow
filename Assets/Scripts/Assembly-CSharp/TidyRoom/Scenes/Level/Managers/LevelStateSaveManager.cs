using TidyRoom.Analytics;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Save;
using TidyRoom.Core.Units;
using TidyRoom.Managers;
using TidyRoom.Scenes.Level.MidLevelAd;

namespace TidyRoom.Scenes.Level.Managers
{
	public class LevelStateSaveManager : IManagerUnit, IInitializableUnit, ITickingUnit
	{
		private enum DirtyLevel
		{
			None = 0,
			Timer = 1,
			Board = 2
		}

		private AppManager _appManager;

		private SaveManager _saveManager;

		private AnalyticsManager _analyticsManager;

		private LevelManager _levelManager;

		private LevelTimeManager _levelTimeManager;

		private RoomManager _roomManager;

		private CollectManager _collectManager;

		private LevelBoosterManager _boosterManager;

		private LevelHintManager _hintManager;

		private MidLevelAdManager _midLevelAdManager;

		private bool _isSaving;

		private long _timestampId;

		private DirtyLevel _dirty;

		private string _backgroundProgressJson;

		private string _backgroundSessionJson;

		public int Id => 0;

		private ActiveLevelData ActiveLevelData => null;

		public void Bind()
		{
		}

		public void Initialize()
		{
		}

		public void Clear()
		{
		}

		public void ManualUpdate()
		{
		}

		public bool HasSavedLevel()
		{
			return false;
		}

		public bool TryLoad(out SavedLevelData data, out SavedLevelProgress progress)
		{
			data = null;
			progress = null;
			return false;
		}

		public void ClearSavedLevel()
		{
		}

		public void DiscardSavedLevel()
		{
		}

		public void Flush()
		{
		}

		private void FlushOnBackground()
		{
		}

		private void ForgetBackgroundFlush()
		{
		}

		private void OnLevelLoaded()
		{
		}

		private void OnBoardChanged(bool isPaid)
		{
		}

		private void OnTimerTick(float _)
		{
		}

		private void OnTimeAdded(float _)
		{
		}

		private SavedLevelProgress CaptureProgress()
		{
			return null;
		}
	}
}
