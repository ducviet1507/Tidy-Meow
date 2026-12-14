using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Save;
using TidyRoom.Core.Units;
using TidyRoom.Scenes.Level.Data;
using TidyRoom.Scenes.Level.Room;
using TidyRoom.Scenes.Level.UI.Dialog.Unlock;
using TidyRoom.Scenes.Level.UI.Room;
using TidyRoom.Scenes.Level.UI.Room.ItemFly;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Managers
{
	public class CollectManager : IManagerUnit
	{
		private class Basket
		{
			public bool Open;

			public int Type;

			public int Total;

			public int Reserved;

			public int Got;

			public bool Busy;

			public bool Gone;

			public bool Finished;

			public bool HasOrder => false;
		}

		private class TrayEntry
		{
			public RoomItemModel Item;

			public Vector3 RoomScale;

			public bool Landed;

			public bool CategoryHandled;

			public int BucketSpot;
		}

		public readonly struct TrayIcon
		{
			public readonly Sprite Sprite;

			public readonly bool MirrorX;

			public readonly bool MirrorY;

			public TrayIcon(Sprite sprite, bool mirrorX, bool mirrorY)
			{
				Sprite = null;
				MirrorX = false;
				MirrorY = false;
			}
		}

		private struct FlightPose
		{
			public Vector3 Position;

			public float Rotation;

			public Vector3 Scale;
		}

		[CompilerGenerated]
		private sealed class _003CCollectWaitingBoosterPicks_003Ed__171 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CollectManager _003C_003E4__this;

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
			public _003CCollectWaitingBoosterPicks_003Ed__171(int _003C_003E1__state)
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
		private sealed class _003CPlayIntroWhenShown_003Ed__194 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CollectManager _003C_003E4__this;

			public LevelData level;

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
			public _003CPlayIntroWhenShown_003Ed__194(int _003C_003E1__state)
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

		private const string LogTag = "[CollectManager]";

		private const float FlySpeed = 14.102564f;

		private const float FlyMinDuration = 0.35f;

		private const float FlyMaxDuration = 0.7f;

		private const float FlyJumpPower = 0.3f;

		private const float PunchStrength = 0.2f;

		private const float PunchDuration = 0.24f;

		private const int PunchVibrato = 4;

		private const float PunchElasticity = 0.5f;

		private const float HoverGap = 0.15f;

		private const float EnterStretchY = 1.25f;

		private const float TourDelay = 0.3f;

		private const int TourMinLevel = 3;

		private const float TrayPullStagger = 0.08f;

		private const float LandSoundInterval = 0.05f;

		private const float DenySoundInterval = 0.3f;

		private const float MissSoundInterval = 0.2f;

		private const float FlyOutSoundInterval = 0.2f;

		private static readonly Comparison<(RoomItemModel Item, float Distance)> SmartTouchOrder;

		private readonly List<TrayEntry> _tray;

		private readonly List<TrayEntry> _egoTray;

		private readonly List<EgoBucketView.Item> _egoBucketItems;

		private readonly List<TrayEntry> _popupEntries;

		private readonly List<int> _egoSpots;

		private readonly Dictionary<TrayEntry, int> _shiftOrigins;

		private readonly List<int> _smartTouchTypes;

		private readonly List<(RoomItemModel Item, float Distance)> _smartTouchCandidates;

		private readonly List<int> _rowBaskets;

		private BaseUnlockDialog _basketUnlockDialog;

		private Basket[] _baskets;

		private List<LevelOrderData> _orders;

		private int _nextOrder;

		private int _completedOrders;

		private UnlockConfigData _slotConfig;

		private UnlockConfigData _basketConfig;

		private int _initialSlots;

		private int _openSlots;

		private int _maxSlots;

		private int _initialBaskets;

		private int _openBaskets;

		private int _maxBaskets;

		private List<int> _egoSlotCounts;

		private int _flights;

		private bool _isRoundActive;

		private bool _isTimerStarted;

		private bool _isWarned;

		private bool _isCoverHintShown;

		private bool _isAdShowing;

		private bool _isUnlockDialogOpen;

		private int _endHolds;

		private int _roundEndHolds;

		private bool _isFillActive;

		private bool _isEgoBucketShown;

		private int _trayFlights;

		private bool _isTrayReturnPending;

		private RoomHudView _boundHud;

		private readonly ItemFlyFx _flyFx;

		private Tween _trayShift;

		private Tween _egoJump;

		private bool _isEgoJumpHeld;

		private bool _isEgoBucketIntroDue;

		private readonly List<(TrayEntry Entry, int Slot)> _egoJumpers;

		private RoomManager _roomManager;

		private LevelManager _levelManager;

		private LevelTimeManager _levelTimeManager;

		private LevelOperationManager _levelOperationManager;

		private GameStateManager _gameStateManager;

		private LevelTutorialManager _tutorialManager;

		private LevelBoosterManager _boosterManager;

		private LevelHintManager _hintManager;

		private AdManager _adManager;

		private DialogManager _dialogManager;

		private RemoteConfigManager _remoteConfigManager;

		private AudioManager _audioManager;

		private LoadingManager _loadingManager;

		private Coroutine _intro;

		private readonly List<(RoomItemModel Item, bool ShowCheckmark, Action OnDone)> _waitingBoosterPicks;

		private Coroutine _boosterPickWait;

		public Func<RoomItemModel, bool> TapFilter;

		public Func<Vector3, bool, bool> ShowPickFeedback;

		private const int HudMessageSortingOrder = 1000;

		public int Id => 0;

		private RoomHudView Hud => null;

		private RoomView Room => null;

		public bool CanAddTraySlot => false;

		public bool IsRoundActive => false;

		public IReadOnlyList<int> EgoSlotCounts => null;

		public int OpenSlots => 0;

		public bool IsTrayAlmostFull => false;

		public int TrayCount => 0;

		public int StateVersion { get; private set; }

		private UnlockStepConfig NextSlotStep => null;

		private UnlockStepConfig NextBasketStep => null;

		public bool IsIntroPlaying => false;

		public bool IsAidedPick { get; private set; }

		public float SmartTouchRadius => 0f;

		public float CoverOwn => 0f;

		public float EffectiveSmartTouchRadius => 0f;

		public int CompletedOrderCount => 0;

		public float OrderProgress => 0f;

		private bool IsRowClosing => false;

		public event Action OnItemCollected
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

		public event Action OnItemLanded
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

		public event Action OnBasketCompleted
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

		public event Action OnRoundStarted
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

		public event Action OnRoundCleared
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

		public event Action OnTrayShrunk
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

		public event Action<bool> OnStateChanged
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

		private UnlockStepConfig SlotStepAt(int index)
		{
			return null;
		}

		private UnlockStepConfig BasketStepAt(int index)
		{
			return null;
		}

		public void Bind()
		{
		}

		private void OnLevelEnded()
		{
		}

		private void PrewarmFx()
		{
		}

		public void Clear()
		{
		}

		public void StartRound(LevelData level)
		{
		}

		public void RestoreRound(LevelData level, SavedRoundState state)
		{
		}

		public SavedRoundState CaptureState()
		{
			return null;
		}

		private bool HasValidEgoSpots(SavedRoundState state)
		{
			return false;
		}

		private TrayEntry RestoreEntry(int itemIndex)
		{
			return null;
		}

		private void ApplyUnlockConfigs()
		{
		}

		private void ResetBasketView(int index)
		{
		}

		private void ShowSlots()
		{
		}

		private void NotifyStateChanged(bool isPaid = false)
		{
		}

		public void ClearRound()
		{
		}

		public void TapAt(Vector2 roomPoint)
		{
		}

		private RoomItemModel FindSmartTouchItem(Vector2 roomPoint)
		{
			return null;
		}

		public ReplayTapResult TapItem(int itemIndex)
		{
			return default(ReplayTapResult);
		}

		public bool UnlockSlotForReplay()
		{
			return false;
		}

		public bool UnlockBasketForReplay(int index)
		{
			return false;
		}

		public bool FillBasketForReplay(int index)
		{
			return false;
		}

		private void Tap(RoomItemModel item)
		{
		}

		public void CollectByBooster(RoomItemModel item, bool showCheckmark = true, Action onDone = null)
		{
		}

		private void CollectByBoosterNow(RoomItemModel item, bool showCheckmark)
		{
		}

		[IteratorStateMachine(typeof(_003CCollectWaitingBoosterPicks_003Ed__171))]
		private IEnumerator CollectWaitingBoosterPicks()
		{
			return null;
		}

		private bool HasWaitingBoosterPick(RoomItemModel item)
		{
			return false;
		}

		private void PlayDeny(RoomItemModel item)
		{
		}

		public void RegisterBoosterMove()
		{
		}

		public void RequestSave()
		{
		}

		public void HoldRoundEnd()
		{
		}

		public void ReleaseRoundEnd()
		{
		}

		public RoomItemModel FindMagicHandItem(Vector2 roomPoint, IReadOnlyList<RoomItemModel> marked, HashSet<RoomItemModel> taken)
		{
			return null;
		}

		public ReplayTapResult CollectByBoosterForReplay(int itemIndex)
		{
			return default(ReplayTapResult);
		}

		public BasketView FindOrderBasket(int type)
		{
			return null;
		}

		public int RemainingFor(int type)
		{
			return 0;
		}

		public int NeededFor(int type)
		{
			return 0;
		}

		public bool IsWanted(int type)
		{
			return false;
		}

		public void FillWantedTypes(List<int> types)
		{
		}

		public int ContinueAfterTrayFull(int slotCount, bool isClearAll)
		{
			return 0;
		}

		private void JumpIntoEgoBucket()
		{
		}

		private void AddToEgoBucket(TrayEntry entry)
		{
		}

		private void FlyIntoEgoBucket(TrayEntry entry, FlightPose from, float delay)
		{
		}

		private void FlushEgoJump()
		{
		}

		public List<EgoBucketView.Item> GetEgoBucketItems()
		{
			return null;
		}

		public List<TrayIcon> GetEgoBucketIcons()
		{
			return null;
		}

		private void RefreshEgoBucket()
		{
		}

		private void OnEgoBucketClicked()
		{
		}

		[IteratorStateMachine(typeof(_003CPlayIntroWhenShown_003Ed__194))]
		private IEnumerator PlayIntroWhenShown(LevelData level)
		{
			return null;
		}

		private void PlayIntro(LevelData level)
		{
		}

		private void StartTimerIfNeeded()
		{
		}

		private void Collect(RoomItemModel item, bool isBooster, bool showCheckmark = true)
		{
		}

		public bool IsWaitingForTrayRoom(RoomItemModel item)
		{
			return false;
		}

		private void RecordCollect(RoomItemModel item, bool isBooster)
		{
		}

		private bool WillTrayOverflow()
		{
			return false;
		}

		private void LandInBasket(Basket basket)
		{
		}

		private void LandInTray(TrayEntry entry)
		{
		}

		private void ReturnTrayWhenLanded()
		{
		}

		private void LandInEgo(TrayEntry entry)
		{
		}

		private void ShowEgoBucketIntroWhenLanded()
		{
		}

		private void OnEgoBucketTooltipDismissed()
		{
		}

		private void ShowCategory(TrayEntry entry, TraySlotView slot)
		{
		}

		private void ShowCategory(TrayEntry entry, Bounds anchor)
		{
		}

		private void CompleteBasket(Basket basket)
		{
		}

		private void Reserve(Basket basket, BasketFillSource source)
		{
		}

		private void PullFromTray(Basket basket, BasketFillSource source)
		{
		}

		private void FlushTrayShift()
		{
		}

		private void ShiftTray()
		{
		}

		private void OnFillClicked(int index)
		{
		}

		private void FillBasket(int index)
		{
		}

		private void OnBasketUnlockClicked(int index)
		{
		}

		private static BasketUnlockPayment ToUnlockPayment(UnlockStepConfig step)
		{
			return default(BasketUnlockPayment);
		}

		private void UnlockBasket(int index, BasketUnlockPayment payment)
		{
		}

		private void OnSlotUnlockClicked()
		{
		}

		private T ShowUnlockDialog<T>(T asset, UnlockStepConfig step, InGameAdType adType, int index, Action onUnlock, Func<bool> canUnlock = null) where T : BaseUnlockDialog
		{
			return null;
		}

		private void OnUnlockDialogClosed()
		{
		}

		private void AddTraySlot()
		{
		}

		private void ShowRewardedAd(string placement, string adStatsPlacement, AdUnitId adUnitId, InGameAdType adType, int index, Action onReward)
		{
		}

		private Basket PickBasket(int type)
		{
			return null;
		}

		private void TakeOrder(Basket basket)
		{
		}

		private int CountInTray(int type)
		{
			return 0;
		}

		public bool IsSettled()
		{
			return false;
		}

		private bool IsAllDone()
		{
			return false;
		}

		public void HoldEnd()
		{
		}

		public void ReleaseEnd()
		{
		}

		private void CheckEnd()
		{
		}

		private void Win()
		{
		}

		private void FailTrayFull()
		{
		}

		private void BindHud()
		{
		}

		private void UpdateBasketRow(bool animate, float delay = 0f)
		{
		}

		private void RefreshBaskets()
		{
		}

		private void RefreshBasket(int index)
		{
		}

		private void RefreshTray()
		{
		}

		private static void ShowInSlot(TraySlotView slot, TrayEntry entry)
		{
		}

		public List<TrayIcon> GetTrayIcons()
		{
			return null;
		}

		private static TrayIcon ToIcon(TrayEntry entry)
		{
			return default(TrayIcon);
		}

		private BasketView BasketViewOf(Basket basket)
		{
			return null;
		}

		private static float BasketTargetSize(BasketView view)
		{
			return 0f;
		}

		private static float SlotTargetSize(TraySlotView slot)
		{
			return 0f;
		}

		private static string ItemName(int type)
		{
			return null;
		}

		private static FlightPose SlotIconPose(TraySlotView slot)
		{
			return default(FlightPose);
		}

		private FlightPose EgoBucketPose(int e)
		{
			return default(FlightPose);
		}

		private FlightPose FlightStart(RoomItemModel item)
		{
			return default(FlightPose);
		}

		private void Fly(Sprite sprite, FlightPose from, Vector3 target, float targetSize, Action onLanded, float delay = 0f, bool fade = false, int orderOffset = 0, bool shadow = false)
		{
		}

		private void FlyToBasket(Sprite sprite, FlightPose from, Vector3 roomScale, BasketView view, Action onLanded, float delay = 0f, int orderOffset = 0)
		{
		}

		private SpriteRenderer SpawnFlyer(Sprite sprite, FlightPose from, out Vector3 startScale, int orderOffset = 0)
		{
			startScale = default(Vector3);
			return null;
		}

		private Sequence PunchAndTravel(SpriteRenderer flyer, Vector3 start, Vector3 startScale, Vector3 target, Vector3 endScale, float delay, out float travel)
		{
			travel = default(float);
			return null;
		}

		private void FinishFlight(SpriteRenderer flyer, Action onLanded)
		{
		}

		private static float FitScale(SpriteRenderer flyer, Sprite sprite, float targetSize)
		{
			return 0f;
		}
	}
}
