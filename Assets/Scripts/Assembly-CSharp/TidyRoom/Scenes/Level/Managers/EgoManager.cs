using System.Collections.Generic;
using TidyRoom.Analytics;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Save;
using TidyRoom.Core.Units;
using TidyRoom.Scenes.Level.Data;

namespace TidyRoom.Scenes.Level.Managers
{
	public class EgoManager : IManagerUnit
	{
		private InventoryManager _inventoryManager;

		private LevelManager _levelManager;

		private LevelTimeManager _levelTimeManager;

		private GameStateManager _gameStateManager;

		private SaveManager _saveManager;

		private AdManager _adManager;

		private AnalyticsManager _analyticsManager;

		private ShopManager _shopManager;

		private DialogManager _dialogManager;

		private RemoteConfigManager _remoteConfigManager;

		private CollectManager _collectManager;

		private LevelStateSaveManager _levelStateSaveManager;

		private AudioManager _audioManager;

		private const string FreeEgoKey = "FREE_EGO_USED";

		private const string AdEgoShownDateKey = "AD_EGO_SHOWN_DATE";

		private const string AdEgoShownCountKey = "AD_EGO_SHOWN_COUNT";

		public int Id => 0;

		private ActiveLevelData ActiveLevelData => null;

		public bool IsFreeEgoAvailable => false;

		private int EgoUseCount => 0;

		private int EgoSlotStep => 0;

		private IReadOnlyList<int> AdEgoSlotCounts => null;

		public void Bind()
		{
		}

		public int GetEgoPrice()
		{
			return 0;
		}

		public int GetAddTimeEgoBaseAmount()
		{
			return 0;
		}

		private int SlotStep(IReadOnlyList<int> counts)
		{
			return 0;
		}

		public bool IsEgoClearAll()
		{
			return false;
		}

		public int GetEgoSlotCount()
		{
			return 0;
		}

		public AdEgoConfig GetActiveAdEgoConfig()
		{
			return null;
		}

		public bool ShouldShowAdEgo(FailReason failReason)
		{
			return false;
		}

		public int GetAdEgoTimeDuration()
		{
			return 0;
		}

		public bool IsAdEgoClearAll()
		{
			return false;
		}

		public int GetAdEgoSlotCount()
		{
			return 0;
		}

		public void RecordAdEgoShown()
		{
		}

		private int GetAdEgoShownCountToday()
		{
			return 0;
		}

		private static string GetAdEgoTodayKey()
		{
			return null;
		}

		private int PlayOn(FailReason failReason, int extraTime, int extraSlots, bool isClearAll, EgoPlayOnKind kind)
		{
			return 0;
		}

		public int ReplayPlayOn(FailReason failReason, float recordedValue, int recordedSeconds)
		{
			return 0;
		}

		private int ReplayTimeoutSeconds(int recordedSeconds)
		{
			return 0;
		}

		public void AdPlayOn(FailReason failReason)
		{
		}

		public bool TryPlayOn(FailReason failReason)
		{
			return false;
		}

		public void Clear()
		{
		}
	}
}
