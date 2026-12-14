using System;
using System.Collections.Generic;
using Proto.TidyRoom.Backend;

namespace TidyRoom.Core.Save
{
	[Serializable]
	public class AdStatsData
	{
		public Dictionary<string, AdPlacementStats> Placements;

		public bool HasUnsentChanges;

		public void RecordShown(string placement)
		{
		}

		public void RecordRewarded(string placement)
		{
		}

		public void RecordNotRewarded(string placement)
		{
		}

		public void RecordDisplayFailed(string placement)
		{
		}

		public void AddRevenue(string placement, double revenueUsd)
		{
		}

		public void Clear()
		{
		}

		public AdStats ToProto()
		{
			return null;
		}

		public void MergeFromServer(AdStats server)
		{
		}

		private void Update(string placement, Action<AdPlacementStats> change)
		{
		}
	}
}
