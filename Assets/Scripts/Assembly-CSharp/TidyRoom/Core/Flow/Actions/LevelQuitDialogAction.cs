using TidyRoom.Core.Managers;

namespace TidyRoom.Core.Flow.Actions
{
	public class LevelQuitDialogAction : DialogAction
	{
		private readonly bool _isInstant;

		public override GameSceneType SceneType => default(GameSceneType);

		public override bool AllowMultiple => false;

		public override int Type => 0;

		public LevelQuitDialogAction(bool isInstant = false)
		{
		}

		public override void Execute()
		{
		}
	}
}
