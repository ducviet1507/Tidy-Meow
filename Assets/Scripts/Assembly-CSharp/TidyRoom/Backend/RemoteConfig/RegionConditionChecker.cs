namespace TidyRoom.Backend.RemoteConfig
{
	public class RegionConditionChecker : IConditionChecker
	{
		private readonly string _region;

		public RegionConditionChecker(string region)
		{
		}

		public bool CheckCondition(string conditionValue)
		{
			return false;
		}
	}
}
