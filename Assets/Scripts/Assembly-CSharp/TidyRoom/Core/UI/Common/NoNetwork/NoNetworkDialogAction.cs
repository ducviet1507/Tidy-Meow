using TidyRoom.Core.Flow;
using TidyRoom.Core.Managers;

namespace TidyRoom.Core.UI.Common.NoNetwork
{
	public class NoNetworkDialogAction : DialogAction
	{
		public override GameSceneType SceneType => default(GameSceneType);

		public override bool AllowMultiple => false;

		public override void Execute()
		{
		}
	}
}
