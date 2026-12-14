using System;
using TidyRoom.Core.Flow;
using TidyRoom.Core.Managers;

namespace TidyRoom.SocialSignIn
{
	public class SocialSignInResultAction : DialogAction
	{
		private readonly Action<Action> _show;

		public override GameSceneType SceneType => default(GameSceneType);

		public override bool AllowMultiple => false;

		public override int Type => 0;

		public SocialSignInResultAction(Action<Action> show)
		{
		}

		public override void Execute()
		{
		}
	}
}
