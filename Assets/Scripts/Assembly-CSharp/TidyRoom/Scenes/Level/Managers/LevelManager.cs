using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TidyRoom.Analytics;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Save;
using TidyRoom.Core.Units;
using TidyRoom.Managers;
using TidyRoom.Scenes.Level.Data;
using TidyRoom.Scenes.Level.MidLevelAd;

namespace TidyRoom.Scenes.Level.Managers
{
	public class LevelManager : IManagerUnit, ITickingUnit
	{
		private const string LogTag = "[LevelManager]";

		private LevelOperationManager _levelOperationManager;

		private AnalyticsManager _analyticsManager;

		private RemoteConfigManager _remoteConfigManager;

		private LevelDownloadManager _levelDownloadManager;

		private readonly HashSet<int> _artUnavailableLevels;

		private SaveManager _saveManager;

		private GameStateManager _gameStateManager;

		private LevelTimeManager _levelTimeManager;

		private InventoryManager _inventoryManager;

		private AudioManager _audioManager;

		private AppManager _appManager;

		private RoomManager _roomManager;

		private CollectManager _collectManager;

		private LevelBoosterManager _boosterManager;

		private LevelHintManager _hintManager;

		private MidLevelAdManager _midLevelAdManager;

		private AdManager _adManager;

		public LevelData CurrentLevelData;

		public int IsPaused;

		private float _timeSpentTimer;

		private bool _hasRecordedLevelTimerStart;

		public const string LevelSourceFolder = "Assets/TidyRoom/LevelSource";

		public int Id => 0;

		private ActiveLevelData ActiveLevelData => null;

		public float TimeSpentTimer => 0f;

		public float LevelTimeLeft => 0f;

		public bool HasRecordedLevelTimerStart => false;

		public event Action OnLevelLoaded
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void Bind()
		{
		}

		private void OnActiveReleaseChanged()
		{
		}

		public void Clear()
		{
		}

		public void ManualUpdate()
		{
		}

		private static void CollectLoadGarbage()
		{
		}

		public void RestartCurrentLevel()
		{
		}

		public void Pause()
		{
		}

		public void Resume()
		{
		}

		public void LoadCurrentLevel()
		{
		}

		public void LoadCurrentLevelContinuous(Action onComplete)
		{
		}

		public void LoadPlayTestLevel()
		{
		}

		public void ClearLevel()
		{
		}

		public void LoadLevel(int levelNumber, string levelSource = null, bool isLeagueLevel = false, bool isDebug = false)
		{
		}

		public void ResumeSavedLevel(SavedLevelData saved, SavedLevelProgress progress)
		{
		}

		public static bool RefusedByTransferLock(string levelStart)
		{
			return false;
		}

		public void WinLevel()
		{
		}

		public void RecordDetailedLevelActionEntry(string action, float value = -1f, int itemPlaceIndex = -1, long timestamp = -1L)
		{
		}

		public void RecordBasketFillTap()
		{
		}

		public void RecordBasketFill(int itemType, BasketFillSource source)
		{
		}

		public void RecordBasketUnlock(int basketIndex, BasketUnlockPayment payment)
		{
		}

		public void RecordLevelTimerStart()
		{
		}

		public void IncreaseMoveMadeInLevel()
		{
		}

		public void IncreaseMatchMadeInLevel()
		{
		}

		public void SyncBoardStats()
		{
		}

		public void RecordInGameAdWatched(InGameAdType adType, int index)
		{
		}

		private void OnApplicationFocusOut()
		{
		}

		private void OnApplicationFocusIn()
		{
		}

		private void LoadLevelData(int levelNumber, string levelSource, bool isLeagueLevel, bool isDebug)
		{
		}

		public void UseFallbackLevel(int levelIndex)
		{
		}

		public LevelData LoadLevelDataRaw(int levelNumber, string levelSource = null, bool isLeagueLevel = false)
		{
			return null;
		}

		private string ReadOverrideLevel(int levelIndex, out string source)
		{
			source = null;
			return null;
		}

		private static string ReadBundledLevel(int levelIndex, string levelFileName)
		{
			return null;
		}

		public static string DecodeLevel(int levelIndex, byte[] data, string path)
		{
			return null;
		}
	}
}
