using Google.Protobuf.Reflection;

namespace Proto.TidyRoom.Backend
{
	public enum LiveOpsType
	{
		[OriginalName("LIVEOPS_TYPE_UNKNOWN")]
		Unknown = 0,
		[OriginalName("SNACK_FEAST")]
		SnackFeast = 1,
		[OriginalName("DAILY_GIFT")]
		DailyGift = 2,
		[OriginalName("MASTERS_LEAGUE")]
		MastersLeague = 3,
		[OriginalName("MINE_QUEST")]
		MineQuest = 4,
		[OriginalName("SUGAR_RUSH")]
		SugarRush = 5
	}
}
