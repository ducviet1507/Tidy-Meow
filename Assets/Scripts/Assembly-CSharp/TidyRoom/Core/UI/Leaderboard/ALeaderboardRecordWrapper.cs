using TidyRoom.Core.Save;

namespace TidyRoom.Core.UI.Leaderboard
{
	public abstract class ALeaderboardRecordWrapper<TRecordData>
	{
		public TRecordData RecordData;

		public abstract void Init(TRecordData recordData);

		public abstract void InitWithSaveData(SaveData saveData);

		public abstract bool CheckSelfRecord(long userId);

		public abstract bool CheckSameRecord(ALeaderboardRecordWrapper<TRecordData> recordData);
	}
}
