using TidyRoom.Core.Interfaces;
using TidyRoom.Core.Managers;
using TidyRoom.Scenes.Level.Managers;

namespace TidyRoom.Core.Flow.Actions
{
	public class LevelPauseDialogAction : DialogAction
	{
		private readonly bool _isInstant;

		private readonly string _pauseAction;

		private IDialog _dialog;

		private LevelManager _levelManager;

		public override GameSceneType SceneType => default(GameSceneType);

		public override bool AllowMultiple => false;

		public override int Type => 0;

		public LevelPauseDialogAction(bool isInstant = false, string pauseAction = "GP")
		{
		}

		public override void Execute()
		{
		}

		private void OnDialogClosed()
		{
		}

		public override void Kill()
		{
		}
	}
}
