namespace TidyRoom.Backend.RemoteConfig
{
	public class VersionConditionChecker : IConditionChecker
	{
		private readonly string _version;

		public VersionConditionChecker(string version)
		{
		}

		public bool CheckCondition(string conditionValue)
		{
			return false;
		}
	}
}
