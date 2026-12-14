using TidyRoom.Core.Flow;
using TidyRoom.Core.Managers;
using TidyRoom.Scenes.Home.Managers;

namespace TidyRoom.Scenes.Home.NoAds
{
	public class NoAdsOfferDialogAction : DialogAction
	{
		private HomeInputManager _inputManager;

		public override GameSceneType SceneType => default(GameSceneType);

		public override bool AllowMultiple => false;

		public override void Execute()
		{
		}

		public override void Complete()
		{
		}
	}
}
