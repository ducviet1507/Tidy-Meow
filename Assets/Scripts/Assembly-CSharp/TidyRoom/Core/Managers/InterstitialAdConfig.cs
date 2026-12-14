using System;
using System.Collections.Generic;

namespace TidyRoom.Core.Managers
{
	[Serializable]
	public class InterstitialAdConfig
	{
		public List<string> CampaignIds;

		public string LevelEndCondition;

		public int IntervalInSeconds;

		public int LevelPassedCondition;

		public int DayPassedSinceInstallCondition;

		public bool IsDisabled;

		public bool MidLevelEnabled;

		public int MidLevelIntervalSeconds;

		public int MidLevelMaxPerLevel;

		public int MidLevelMinBasketsCompleted;

		public int MidLevelCountdownSeconds;

		public int MidLevelMinLevel;

		public float MidLevelMaxProgress;

		public int MidLevelMinTimeLeftSeconds;

		public bool MidLevelResetByRewarded;

		public bool MidLevelWaitForBasket;

		public string MidLevelTrigger;

		public float[] MidLevelProgressSteps;

		public int MidLevelGiftCoins;

		public int MidLevelGiftMaxPerLevel;

		public const string MidLevelTriggerTime = "Time";

		public const string MidLevelTriggerProgress = "Progress";

		public bool IsMidLevelProgressTrigger => false;

		public bool IsMidLevelTriggerKnown => false;

		public string MidLevelTriggerName => null;
	}
}
