using System;
using TidyRoom.Core.UI.Common.ShopLoading;
using TidyRoom.Core.Units;
using TidyRoom.Core.Utils;
using TidyRoom.Scenes.Start.Splash;

namespace TidyRoom.Core.Managers
{
	public class LoadingManager : IManagerUnit
	{
		private const string LogTag = "[LoadingManager]";

		public SplashPanel SplashPanel;

		public ShopLoadingPanel ShopLoadingPanel;

		public LoadingPanel LoadingPanel;

		private bool _isSplashActive;

		private readonly DisableCounter _loadingCounter;

		private readonly DisableCounter _shopLoadingCounter;

		public int Id => 0;

		public bool IsActive => false;

		public bool IsSplashActive => false;

		public bool IsClear => false;

		private bool IsLoadingActive => false;

		private bool IsShopLoadingActive => false;

		public LoadingManager(SplashPanel splashPanel)
		{
		}

		public void Bind()
		{
		}

		public void ShowLoading(Action onComplete, bool showSplash = false)
		{
		}

		public void HideLoading(float delay = 0f)
		{
		}

		public void Clear()
		{
		}
	}
}
