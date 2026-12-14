using Proto.TidyRoom.Backend;
using TidyRoom.Core.Save;

namespace TidyRoom.Core.UI.Leaderboard
{
	public class LiveOpsLeaderboardRecordWrapper : ALeaderboardRecordWrapper<LiveopsLeaderboardRecord>
	{
		public override void Init(LiveopsLeaderboardRecord recordData)
		{
		}

		public override void InitWithSaveData(SaveData saveData)
		{
		}

		public override bool CheckSelfRecord(long userId)
		{
			return false;
		}

		public override bool CheckSameRecord(ALeaderboardRecordWrapper<LiveopsLeaderboardRecord> record)
		{
			return false;
		}
	}
}
