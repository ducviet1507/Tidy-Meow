using TidyRoom.Core.Managers;
using TidyRoom.Scenes.Level.Data;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Core.Flow.Actions
{
	public class LevelFailDialogAction : DialogAction
	{
		private Coroutine _levelFailRoutine;

		private readonly FailReason _failReason;

		private readonly LevelManager _levelManager;

		public override GameSceneType SceneType => default(GameSceneType);

		public override bool AllowMultiple => false;

		public override int Type => 0;

		public LevelFailDialogAction(FailReason failReason)
		{
		}

		public override void Execute()
		{
		}
	}
}
