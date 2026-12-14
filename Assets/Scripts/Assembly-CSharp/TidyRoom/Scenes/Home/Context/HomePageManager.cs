using TidyRoom.Core.Managers;
using TidyRoom.Core.Units;
using TidyRoom.Scenes.Home.NavigationBar;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Context
{
	public class HomePageManager : IManagerUnit
	{
		private CameraManager _cameraManager;

		private HomeSceneContext _homeSceneContext;

		private HelpshiftManager _helpshiftManager;

		public int Id => 0;

		private static Vector2 CameraSize => default(Vector2);

		private NavigationBarView NavigationBarView => null;

		public void Bind()
		{
		}

		private void OnHomeSceneActivated()
		{
		}

		private void OnNavigationButtonClicked(HomeScenePages pageIndex)
		{
		}

		public void ChangeHomePage(HomeScenePages pageIndex, bool instant = false)
		{
		}

		public void Clear()
		{
		}
	}
}
