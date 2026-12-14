using TidyRoom.Core.Managers;
using TidyRoom.Scenes.Level.UI.RoomClear;

namespace TidyRoom.Core.Flow.Actions
{
	public class RoomClearFlowAction : FlowAction
	{
		private const string LogTag = "[RoomClearFlowAction]";

		private const string PrefabPath = "RoomClear";

		private RoomClearView _view;

		private bool _completed;

		public override GameSceneType SceneType => default(GameSceneType);

		public override bool AllowMultiple => false;

		public override int Type => 0;

		public override void Execute()
		{
		}

		public override void Kill()
		{
		}

		public override void Complete()
		{
		}
	}
}
