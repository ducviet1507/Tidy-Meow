using System.Collections.Generic;

namespace TidyRoom.Backend.RemoteConfig
{
	public class SocialSignInConditionChecker : IConditionChecker
	{
		private readonly string _actualValue;

		public SocialSignInConditionChecker(ICollection<string> linkedProviders)
		{
		}

		public bool CheckCondition(string conditionValue)
		{
			return false;
		}
	}
}
