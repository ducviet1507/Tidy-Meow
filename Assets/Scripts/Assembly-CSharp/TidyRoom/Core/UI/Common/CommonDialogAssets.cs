using TidyRoom.Core.UI.Common.AccountInUse;
using TidyRoom.Core.UI.Common.Announcement;
using TidyRoom.Core.UI.Common.EnterName;
using TidyRoom.Core.UI.Common.ForceRestart;
using TidyRoom.Core.UI.Common.ForceUpdate;
using TidyRoom.Core.UI.Common.MoreLives;
using TidyRoom.Core.UI.Common.NoNetwork;
using TidyRoom.Core.UI.Common.PurchaseCompleted;
using TidyRoom.Core.UI.Common.PurchaseFailed;
using TidyRoom.Core.UI.Common.PurchaseProcess;
using TidyRoom.Core.UI.Common.PurchaseRestored;
using TidyRoom.Core.UI.Common.ShopLoading;
using TidyRoom.Core.UI.Common.UserDeleted;
using TidyRoom.Core.UI.Tooltip;
using TidyRoom.Scenes.Home.Page.Shop;
using UnityEngine;

namespace TidyRoom.Core.UI.Common
{
	[CreateAssetMenu(fileName = "CommonDialogAssets", menuName = "Pixel Crush/Scenes/Common Dialog Assets")]
	public class CommonDialogAssets : ScriptableObject
	{
		public MoreLivesDialog MoreLivesDialog;

		public NoNetworkDialog NoNetworkDialog;

		public RoomArtOfflineDialog RoomArtOfflineDialog;

		public PurchaseFailedDialog PurchaseFailedDialog;

		public PurchaseCompletedDialog PurchaseCompletedDialog;

		public PurchaseRestoredDialog PurchaseRestoredDialog;

		public ShopLoadingPanel ShopLoadingPanel;

		public PurchaseProcessPanel PurchaseProcessPanel;

		public ShopDialog ShopDialog;

		public ForceUpdateDialog ForceUpdateDialog;

		public UserDeletedDialog UserDeletedDialog;

		public ForceRestartDialog ForceRestartDialog;

		public EnterNameDialog EnterNameDialog;

		public AnnouncementDialog AnnouncementDialog;

		public AccountInUseDialog AccountInUseDialog;

		public SpriteRenderer Blackout;

		public TooltipView TooltipView;
	}
}
