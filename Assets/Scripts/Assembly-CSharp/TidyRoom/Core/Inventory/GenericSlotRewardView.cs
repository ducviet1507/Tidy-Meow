using TidyRoom.Core.UI.Tooltip;
using UnityEngine;

namespace TidyRoom.Core.Inventory
{
	public class GenericSlotRewardView : MonoBehaviour
	{
		[SerializeField]
		private TooltipView tooltip;

		private InventoryPackage[] _rewardPool;

		public void SetRewardView(InventoryPackage[] rewardPool, bool showTooltip = false)
		{
		}
	}
}
