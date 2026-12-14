using System.Collections.Generic;
using TidyRoom.Core.Managers;

namespace TidyRoom.Backend.RemoteConfig
{
	public class UserAbVariantConditionChecker : IConditionChecker
	{
		private readonly List<ABTestData> _abTests;

		public UserAbVariantConditionChecker(List<ABTestData> abTests)
		{
		}

		public bool CheckCondition(string conditionValue)
		{
			return false;
		}
	}
}
