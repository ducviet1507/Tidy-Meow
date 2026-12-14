namespace TidyRoom.Backend.RemoteConfig
{
	public class LevelConditionChecker : IConditionChecker
	{
		private readonly long _level;

		public LevelConditionChecker(long level)
		{
		}

		public bool CheckCondition(string conditionValue)
		{
			return false;
		}
	}
}
