using System;

namespace TidyRoom.Core.Save
{
	[Serializable]
	public class AdPlacementStats
	{
		public long Shown;

		public long Rewarded;

		public long NotRewarded;

		public long DisplayFailed;

		public double RevenueUsd;
	}
}
