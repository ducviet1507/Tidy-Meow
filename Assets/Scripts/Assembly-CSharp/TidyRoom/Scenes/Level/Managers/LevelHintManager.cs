using System.Collections.Generic;
using DG.Tweening;
using TidyRoom.Core.Database;
using TidyRoom.Core.Graphics.Outline;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI.Common.TutorialHand;
using TidyRoom.Core.Units;
using TidyRoom.Scenes.Level.Room;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Managers
{
	public class LevelHintManager : IManagerUnit, ITickingUnit
	{
		private const string LogTag = "[LevelHintManager]";

		private const float RetryDelay = 1f;

		private const float HighlightFadeDuration = 0.25f;

		private const float PanDuration = 0.4f;

		private const float ScreenMargin = 0.2f;

		private const string HandResource = "TutorialHand";

		private const string HandSortingLayer = "UI";

		private const int HandSortingOrder = 550;

		private readonly List<int> _types;

		private LevelManager _levelManager;

		private GameStateManager _gameStateManager;

		private RoomManager _roomManager;

		private CollectManager _collectManager;

		private LevelTutorialManager _tutorialManager;

		private DatabaseService _databaseService;

		private RemoteConfigManager _remoteConfigManager;

		private LoadingManager _loadingManager;

		private bool? _isEnabled;

		private Material _glowMaterial;

		private TutorialHand _hand;

		private OutlineComposite _outline;

		private Tween _outlineFade;

		private bool _isOutlined;

		private RoomItemModel _target;

		private float _idleTime;

		private bool _isPanning;

		private int _useCount;

		private RoomItemModel _followTarget;

		public int Id => 0;

		public bool IsShowing => false;

		public int ShownCount { get; private set; }

		private static RoomView Room => null;

		public int UseCount => 0;

		private HintConfigData HintConfig => null;

		private float IdleDelay => 0f;

		private bool IsUsedUp => false;

		public void Bind()
		{
		}

		public bool IsHintActive()
		{
			return false;
		}

		public void ActivateHint()
		{
		}

		public void DeactivateHint()
		{
		}

		public void Clear()
		{
		}

		public void BeginAttempt(int useCount)
		{
		}

		public void NotifyCollected(RoomItemModel item)
		{
		}

		public void ManualUpdate()
		{
		}

		public void Stop()
		{
		}

		private bool CanHint()
		{
			return false;
		}

		private void LogUseState(string what)
		{
		}

		private static bool HasInput()
		{
			return false;
		}

		private void ShowHint()
		{
		}

		private RoomItemModel FindTarget()
		{
			return null;
		}

		private bool IsTappable(RoomItemModel item)
		{
			return false;
		}

		private static bool IsReachable(RoomItemModel item)
		{
			return false;
		}

		private void PanTo(RoomItemModel item)
		{
		}

		private void Present(RoomItemModel item)
		{
		}

		private TutorialHand AcquireHand()
		{
			return null;
		}

		private void ShowOutline(SpriteRenderer renderer)
		{
		}

		private void HideOutline()
		{
		}

		private static Rect ScreenRect()
		{
			return default(Rect);
		}
	}
}
