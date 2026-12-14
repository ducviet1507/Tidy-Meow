using Proto.TidyRoom.Backend;
using TidyRoom.Core.Save;

namespace TidyRoom.Core.UI.Leaderboard
{
	public class LeaderboardRecordWrapper : ALeaderboardRecordWrapper<LeaderboardRecord>
	{
		public override void Init(LeaderboardRecord recordData)
		{
		}

		public override void InitWithSaveData(SaveData saveData)
		{
		}

		public override bool CheckSelfRecord(long userId)
		{
			return false;
		}

		public override bool CheckSameRecord(ALeaderboardRecordWrapper<LeaderboardRecord> record)
		{
			return false;
		}
	}
}
