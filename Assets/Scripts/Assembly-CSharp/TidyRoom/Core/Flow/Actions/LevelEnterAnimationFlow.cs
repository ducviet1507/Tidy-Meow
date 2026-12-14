using TidyRoom.Core.Managers;

namespace TidyRoom.Core.Flow.Actions
{
	public class LevelEnterAnimationFlow : FlowAction
	{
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
