using System;
using System.Collections.Generic;

namespace TidyRoom.Marketing
{
	[Serializable]
	public class InterstitialCpmHistory
	{
		public double InitialCpm;

		public bool HasInitial;

		public double LastCpm;

		public bool HasLast;

		public double TotalCpmSum;

		public int TotalCount;

		public List<InterstitialCpmSample> RecentSamples;
	}
}
