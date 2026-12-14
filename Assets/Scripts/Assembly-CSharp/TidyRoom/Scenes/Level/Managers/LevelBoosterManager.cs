using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TidyRoom.Analytics;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Save;
using TidyRoom.Core.Units;
using TidyRoom.Scenes.Level.Boosters;
using TidyRoom.Scenes.Level.Room;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Managers
{
	public class LevelBoosterManager : IManagerUnit, IInitializableUnit, ITickingUnit
	{
		private const string LogTag = "[LevelBoosterManager]";

		private const int DebugLevelBoosterCount = 99;

		private SaveManager _saveManager;

		private InventoryManager _inventoryManager;

		private RemoteConfigManager _remoteConfigManager;

		private DialogManager _dialogManager;

		private LevelManager _levelManager;

		private LevelTimeManager _levelTimeManager;

		private GameStateManager _gameStateManager;

		private CollectManager _collectManager;

		private LevelStateSaveManager _levelStateSaveManager;

		private RoomManager _roomManager;

		private LevelTutorialManager _tutorialManager;

		private AdManager _adManager;

		private AnalyticsManager _analyticsManager;

		private const string AdBuyShownDateKey = "AD_BOOSTER_SHOWN_DATE";

		private const string AdBuyShownCountKey = "AD_BOOSTER_SHOWN_COUNT";

		private MagnifierMark _mark;

		private readonly List<int> _types;

		private readonly List<int> _orderedTypes;

		private readonly List<(int Type, int Remaining, int Tappable, int Rank)> _typeRanks;

		private static readonly Comparison<(int Type, int Remaining, int Tappable, int Rank)> TypeRankOrder;

		private readonly HashSet<BoosterType> _infiniteUsed;

		private readonly HashSet<BoosterType> _tutorialFreeUsed;

		private readonly HashSet<BoosterType> _tutorialShown;

		private DateTime _attemptStartTime;

		private bool _isAttemptRestored;

		private bool _armedIsFree;

		private readonly HashSet<RoomItemModel> _handTargets;

		private int _effectToken;

		private readonly HashSet<RoomItemModel> _wandTargets;

		private readonly HashSet<RoomItemModel> _magnifierTargets;

		private readonly List<RoomItemModel> _punchItems;

		private int _ringSuspends;

		public int Id => 0;

		public BoosterType? ArmedBooster { get; private set; }

		public BoosterType? TutorialBooster { get; private set; }

		public bool IsRoomBlocked { get; set; }

		public bool AreButtonsIn { get; set; }

		public bool IsEffectPlaying => false;

		public bool IsMagicHandPicking => false;

		public bool IsFlightPlaying => false;

		public IReadOnlyList<RoomItemModel> MarkedItems => null;

		private ActiveLevelData ActiveLevelData => null;

		private InventoryData Inventory => null;

		private BoosterConfigData Config => null;

		private bool IsDebugLevel => false;

		private AdBoosterConfig AdBuyConfig => null;

		public long AttemptId => 0L;

		public DateTime AttemptStartTime => default(DateTime);

		private static BoosterEffectsView Effects => null;

		public event Action<BoosterType?> OnArmedBoosterChanged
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

		public event Action<BoosterType> OnBoosterUsed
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

		public event Action OnBoostersChanged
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

		public bool IsMarked(RoomItemModel item)
		{
			return false;
		}

		public bool IsBoosterTarget(RoomItemModel item)
		{
			return false;
		}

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

		public int GetUnlockLevel(BoosterType type)
		{
			return 0;
		}

		public int GetPrice(BoosterType type)
		{
			return 0;
		}

		public int GetPurchaseCount(BoosterType type)
		{
			return 0;
		}

		public static bool IsShownInLevels(BoosterType type)
		{
			return false;
		}

		public bool IsUnlocked(BoosterType type)
		{
			return false;
		}

		public bool IsButtonShown(BoosterType type)
		{
			return false;
		}

		public int GetBoosterCount(BoosterType type)
		{
			return 0;
		}

		public bool HasFreeUse(BoosterType type)
		{
			return false;
		}

		private bool IsInfiniteActive(BoosterType type)
		{
			return false;
		}

		public bool CanUseNow()
		{
			return false;
		}

		public void Press(BoosterType type)
		{
		}

		public BoosterUseResult TryUseBooster(BoosterType type, bool isFree)
		{
			return default(BoosterUseResult);
		}

		private BoosterUseResult UseMagnifier(bool isFree)
		{
			return default(BoosterUseResult);
		}

		private void PunchMarked()
		{
		}

		public bool HasMagnifierTarget()
		{
			return false;
		}

		private bool TryFindMagnifierTarget(out RoomItemModel target)
		{
			target = null;
			return false;
		}

		private void ArmMagicHand(bool isFree)
		{
		}

		public void CancelMagicHand()
		{
		}

		public void CancelArmedBooster()
		{
		}

		public void TapArmed(Vector2 roomPoint)
		{
		}

		private BoosterUseResult UseMagicWand(bool isFree)
		{
			return default(BoosterUseResult);
		}

		private RoomItemModel FindMagicWandTarget()
		{
			return null;
		}

		private RoomItemModel FindUnmarkedMagicWandItem(int type)
		{
			return null;
		}

		private RoomItemModel FindWantedMark(bool reachableOnly, bool skipWandTargets = false)
		{
			return null;
		}

		private int PickWantedType(bool skipFullyMarked = false, bool skipWandFilled = false)
		{
			return 0;
		}

		private void OrderWantedTypes(List<int> order, bool skipFullyMarked, bool skipWandFilled)
		{
		}

		private void PlayCollect(BoosterType type, RoomItemModel item)
		{
		}

		private void EndPick(int token, RoomItemModel item, bool isWand, bool isRingSuspended)
		{
		}

		private void RemoveTarget(RoomItemModel item, bool isWand)
		{
		}

		private void SuspendRing()
		{
		}

		private void ResumeRing()
		{
		}

		private bool AllTaken(IReadOnlyList<RoomItemModel> items, bool marksToo)
		{
			return false;
		}

		private bool IsMarkedOrComing(RoomItemModel item)
		{
			return false;
		}

		private bool IsFilledByWand(int type)
		{
			return false;
		}

		private void ResetEffects()
		{
		}

		private void Consume(BoosterType type, bool isFree, RoomItemModel target)
		{
		}

		public bool IsTutorialShown(BoosterType type)
		{
			return false;
		}

		public bool IsTutorialDone(BoosterType type)
		{
			return false;
		}

		public bool IsTutorialPending(BoosterType type)
		{
			return false;
		}

		public bool TryGetTutorialLevel(BoosterType type, out int levelNumber)
		{
			levelNumber = default(int);
			return false;
		}

		public bool HasTutorialFreeUse(BoosterType type)
		{
			return false;
		}

		public bool IsTutorialFreeUsedThisAttempt(BoosterType type)
		{
			return false;
		}

		public bool IsTutorialShownThisAttempt(BoosterType type)
		{
			return false;
		}

		public void BeginTutorial(BoosterType type)
		{
		}

		public void EndTutorial()
		{
		}

		private void SpendTutorialFreeUse(BoosterType type)
		{
		}

		public void CompleteTutorialsOnWin(int tryCount)
		{
		}

		private void ShowBuyDialog(BoosterType type)
		{
		}

		private void OnBuyDialogClosed()
		{
		}

		public bool TryBuyBooster(BoosterType type)
		{
			return false;
		}

		public bool IsAdBuyOffered(BoosterType type)
		{
			return false;
		}

		public int GetAdBuyCount(BoosterType type)
		{
			return 0;
		}

		public void RecordAdBuyShown()
		{
		}

		private int GetAdBuyShownCountToday()
		{
			return 0;
		}

		private static string GetTodayKey()
		{
			return null;
		}

		public void GrantAdBuy(BoosterType type, int count, long attemptId)
		{
		}

		public List<int> CaptureMarkIndices()
		{
			return null;
		}

		public void RestoreMarks(List<int> indices, int? legacyIndex)
		{
		}

		private void RestoreMark(int index)
		{
		}

		public bool MarkForReplay(int itemIndex)
		{
			return false;
		}

		private void OnLevelLoaded()
		{
		}

		public List<BoosterType> CaptureInfiniteUsed()
		{
			return null;
		}

		public List<BoosterType> CaptureTutorialFreeUsed()
		{
			return null;
		}

		public List<BoosterType> CaptureTutorialShown()
		{
			return null;
		}

		public void RestoreAttempt(DateTime? startTime, List<BoosterType> infiniteUsed, List<BoosterType> tutorialFreeUsed, List<BoosterType> tutorialShown)
		{
		}

		private void OnRoundCleared()
		{
		}

		private static Vector3 ButtonPosition(BoosterType type)
		{
			return default(Vector3);
		}
	}
}
