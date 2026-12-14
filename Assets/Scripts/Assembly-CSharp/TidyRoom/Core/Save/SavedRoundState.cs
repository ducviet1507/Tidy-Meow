using System;
using System.Collections.Generic;
using TidyRoom.Core.Managers;

namespace TidyRoom.Core.Save
{
	[Serializable]
	public class SavedRoundState
	{
		public List<int> TrayItemIndices;

		public List<int> EgoTrayItemIndices;

		public List<int> EgoTraySpots;

		public List<SavedBasketState> Baskets;

		public int NextOrder;

		public int CompletedOrders;

		public int OpenSlots;

		public int OpenBaskets;

		public List<int> EgoSlotCounts;

		public int EgoSlotCount;

		public UnlockConfigData SlotConfig;

		public UnlockConfigData BasketConfig;

		public bool IsFillActive;

		public bool IsCoverHintShown;
	}
}
