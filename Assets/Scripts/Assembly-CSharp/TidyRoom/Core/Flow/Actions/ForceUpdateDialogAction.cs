using TidyRoom.Core.Managers;

namespace TidyRoom.Core.Flow.Actions
{
	public class ForceUpdateDialogAction : DialogAction
	{
		public override GameSceneType SceneType => default(GameSceneType);

		public override bool AllowMultiple => false;

		public override void Execute()
		{
		}
	}
}
