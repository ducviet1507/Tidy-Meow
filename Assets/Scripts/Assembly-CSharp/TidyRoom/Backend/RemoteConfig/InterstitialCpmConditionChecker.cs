namespace TidyRoom.Backend.RemoteConfig
{
	public class InterstitialCpmConditionChecker : IConditionChecker
	{
		private readonly long _interstitialCpm;

		public InterstitialCpmConditionChecker(long interstitialCpm)
		{
		}

		public bool CheckCondition(string conditionValue)
		{
			return false;
		}
	}
}
