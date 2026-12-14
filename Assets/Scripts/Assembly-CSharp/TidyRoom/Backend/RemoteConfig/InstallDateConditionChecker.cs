namespace TidyRoom.Backend.RemoteConfig
{
	public class InstallDateConditionChecker : IConditionChecker
	{
		private readonly long _installDate;

		public InstallDateConditionChecker(long installDate)
		{
		}

		public bool CheckCondition(string conditionValue)
		{
			return false;
		}
	}
}
