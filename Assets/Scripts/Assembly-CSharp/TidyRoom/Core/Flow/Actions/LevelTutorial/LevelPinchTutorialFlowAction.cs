using TidyRoom.Scenes.Level.Managers;
using TidyRoom.Scenes.Level.Room;
using TidyRoom.Scenes.Level.UI.Tutorial;

namespace TidyRoom.Core.Flow.Actions.LevelTutorial
{
	public class LevelPinchTutorialFlowAction : LevelTutorialFlowAction
	{
		private const string LogTag = "[LevelPinchTutorial]";

		private const float ZoomGoal = 1.15f;

		private readonly RoomInputManager _roomInputManager;

		private readonly CollectManager _collectManager;

		private LevelTutorialView _view;

		private bool _wasShown;

		private bool _isShowing;

		private static RoomView Room => null;

		protected override void Begin()
		{
		}

		protected override void Tick()
		{
		}

		protected override void End()
		{
		}

		protected override void Detach()
		{
		}

		private void Show()
		{
		}

		private void OnZoomed()
		{
		}

		private void OnItemCollected()
		{
		}

		private void Close(string reason)
		{
		}
	}
}
