using System;
using System.Collections.Generic;
using TidyRoom.Core.Inventory;

namespace TidyRoom.Core.Managers
{
	[Serializable]
	public class AdBoosterConfig
	{
		public const int DefaultCount = 3;

		public List<string> CampaignIds;

		public int UnlockLevel;

		public int MaxShowsPerDay;

		public Dictionary<string, int> Counts;

		public bool IsDisabled;

		public int GetCount(BoosterType type)
		{
			return 0;
		}
	}
}
