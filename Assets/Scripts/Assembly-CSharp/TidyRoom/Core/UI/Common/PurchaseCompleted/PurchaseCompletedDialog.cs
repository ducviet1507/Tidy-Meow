using System;
using TidyRoom.Core.Managers;

namespace TidyRoom.Core.UI.Common.PurchaseCompleted
{
	public class PurchaseCompletedDialog : BaseDialog
	{
		private bool _isAnimationPlaying;

		private IAPManager _iapManager;

		private InventoryManager _inventoryManager;

		private SceneChangeManager _sceneChangeManager;

		public override void Show(bool isInstant = false, Action onClose = null)
		{
		}

		public override void Close()
		{
		}

		public void OnContinueClicked()
		{
		}

		private void PlayRewardAnimation()
		{
		}
	}
}
