using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace TidyRoom.Core.Managers
{
	[Serializable]
	public class AdEgoConfig
	{
		private const string LogTag = "[AdEgoConfig]";

		public List<string> CampaignIds;

		public int UnlockLevel;

		public int MaxShowsPerDay;

		public int TimeDuration;

		public JToken SlotCounts;

		public int MinCoins;

		public int MaxCoins;

		public int TimeoutSeenCount;

		public int TrayFullSeenCount;

		public bool IsDisabled;

		public List<int> ParsedSlotCounts { get; private set; }

		public void ParseSlotCounts()
		{
		}
	}
}
