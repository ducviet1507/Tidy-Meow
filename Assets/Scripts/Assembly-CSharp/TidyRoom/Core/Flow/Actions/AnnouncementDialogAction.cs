using TidyRoom.Core.Managers;

namespace TidyRoom.Core.Flow.Actions
{
	public class AnnouncementDialogAction : DialogAction
	{
		public override GameSceneType SceneType => default(GameSceneType);

		public override bool AllowMultiple => false;

		public override int Type => 0;

		public override void Execute()
		{
		}
	}
}
