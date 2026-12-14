using System.Collections.Generic;
using TidyRoom.Core.UI.Common;
using TidyRoom.Scenes.Level.Context;
using TidyRoom.Scenes.Level.Data;
using TidyRoom.Scenes.Level.Managers;
using TidyRoom.Scenes.Level.Room;
using TidyRoom.Scenes.Level.UI.Tutorial;
using UnityEngine;

namespace TidyRoom.Core.Flow.Actions.LevelTutorial
{
	public class LevelTapTutorialFlowAction : LevelTutorialFlowAction
	{
		private const float ShowDelay = 0.5f;

		private const float HighlightFadeDuration = 0.25f;

		private const float TargetPadding = 1.15f;

		private const float ScreenMargin = 0.2f;

		private const int TextCollectLimit = 3;

		private readonly LevelOrderData _order;

		private readonly int _aliveAtStart;

		private readonly List<RoomItemModel> _targets;

		private readonly List<CustomButton> _blockedButtons;

		private readonly RoomManager _roomManager;

		private readonly CollectManager _collectManager;

		private readonly RoomInputManager _roomInputManager;

		private readonly LevelTimeManager _levelTimeManager;

		private readonly Material _highlightMaterial;

		private LevelTutorialView _view;

		private RoomItemModel _handTarget;

		private bool _hasStarted;

		private bool _isShowing;

		private static LevelSceneContextController Controller => null;

		private static RoomView Room => null;

		private int Collected => 0;

		public LevelTapTutorialFlowAction(LevelOrderData order)
		{
		}

		protected override void Begin()
		{
		}

		protected override void Tick()
		{
		}

		protected override void End()
		{
		}

		private void Show()
		{
		}

		private void PointAtNextTarget()
		{
		}

		private void SetHandTarget(RoomItemModel item)
		{
		}

		private void RefreshTargets()
		{
		}

		private static bool IsOnScreen(RoomItemModel item)
		{
			return false;
		}

		private static float TargetRadius(RoomItemModel item)
		{
			return 0f;
		}

		private static Rect ScreenRect()
		{
			return default(Rect);
		}

		private void BlockButtons()
		{
		}
	}
}
