using DG.Tweening;
using TidyRoom.Core.Interfaces;
using TidyRoom.Core.UI.Common;
using TidyRoom.Core.UI.Tooltip;
using UnityEngine;

namespace TidyRoom.Core.Inventory
{
	public class ChestRewardView : RewardView
	{
		[SerializeField]
		private CustomButton _customButton;

		[SerializeField]
		[Range(0f, 0.5f)]
		private float _arrowScreenMargin;

		private InventoryAssets _assets;

		private InventoryPackage _inventoryPackage;

		public TooltipView Tooltip;

		public void SetChestView(RewardName rewardName, InventoryPackage inventoryPackage, bool show1X)
		{
		}

		public Sequence PlayStickerAnimation(float initialDelay = 0.6f, int sortingOrder = 600, Transform transformParent = null)
		{
			return null;
		}

		public void ShowTooltip()
		{
		}

		private void SetupTooltip(InventoryPackage inventoryPackage, bool show1X)
		{
		}

		public void ResetTooltipParent()
		{
		}

		public void SetTransferInputOnCancel(IInteractable interactable)
		{
		}

		public void SetInteractable(bool interactable)
		{
		}
	}
}
