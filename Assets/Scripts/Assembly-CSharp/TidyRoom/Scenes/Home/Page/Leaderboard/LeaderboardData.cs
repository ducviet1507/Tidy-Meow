using System.Collections.Generic;
using Proto.TidyRoom.Backend;

namespace TidyRoom.Scenes.Home.Page.Leaderboard
{
	public struct LeaderboardData
	{
		public List<LeaderboardRecord> LocalLeaderboardRecordList { get; set; }

		public List<LeaderboardRecord> GlobalLeaderboardRecordList { get; set; }

		public LeaderboardData(string unparsedData)
		{
			LocalLeaderboardRecordList = null;
			GlobalLeaderboardRecordList = null;
		}
	}
}
