namespace TidyRoom.Backend.RemoteConfig
{
	public class CampaignIdConditionChecker : IConditionChecker
	{
		private readonly string _campaignId;

		public CampaignIdConditionChecker(string campaignId)
		{
		}

		public bool CheckCondition(string conditionValue)
		{
			return false;
		}
	}
}
