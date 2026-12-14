using TidyRoom.Core.Profile.UI;
using TidyRoom.Core.UI.Common;
using TidyRoom.Core.UI.Shop;
using TidyRoom.Core.Units;
using TidyRoom.Scenes.Home.NavigationBar;
using TidyRoom.Scenes.Home.Page.Home.New;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Context
{
	public class HomeSceneContextController : MonoBehaviour, IContextController
	{
		private HomeSceneContext _homeSceneContext;

		public HomeBackgroundController BackgroundController;

		public NavigationBarView NavigationBarView;

		public CoinsButton CoinsButton;

		public LivesButton LivesButton;

		public CustomButton PlayButton;

		public ProfileAvatarButton ProfileButton;

		private void Awake()
		{
		}

		public void Activate()
		{
		}

		public void Deactivate()
		{
		}
	}
}
