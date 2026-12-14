namespace TidyRoom.Backend.RemoteConfig
{
	public class OsConditionChecker : IConditionChecker
	{
		private readonly string _os;

		public OsConditionChecker(string os)
		{
		}

		public bool CheckCondition(string conditionValue)
		{
			return false;
		}
	}
}
