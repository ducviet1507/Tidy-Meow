using System.Collections.Generic;
using Proto.TidyRoom.Backend;
using TidyRoom.Core.UI.Common.Scroll;

namespace TidyRoom.Core.UI.Leaderboard
{
	public class LiveOpsLeaderboardScrollArea : APooledLeaderboardScrollArea<LiveOpsLeaderboardEntry, LiveOpsLeaderboardRecordWrapper, LiveopsLeaderboardRecord>
	{
		private Dictionary<int, EventReward[]> _rewards;

		public void SetRewards(Dictionary<int, EventReward[]> rewards)
		{
		}

		protected override void InitializeEntry(LiveOpsLeaderboardEntry entry, int index, bool isSelf)
		{
		}
	}
}
