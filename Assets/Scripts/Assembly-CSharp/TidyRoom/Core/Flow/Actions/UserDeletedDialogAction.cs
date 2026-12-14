using TidyRoom.Core.Managers;
using TidyRoom.Scenes.Home.Managers;

namespace TidyRoom.Core.Flow.Actions
{
	public class UserDeletedDialogAction : DialogAction
	{
		private HomeInputManager _homeInputManager;

		public override GameSceneType SceneType => default(GameSceneType);

		public override bool AllowMultiple => false;

		public override int Type => 0;

		public override void Execute()
		{
		}

		public override void Complete()
		{
		}
	}
}
