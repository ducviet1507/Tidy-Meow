using System.Collections.Generic;
using TidyRoom.Core.Managers;

namespace TidyRoom.Backend.RemoteConfig
{
	public class UserAbConditionChecker : IConditionChecker
	{
		private readonly List<ABTestData> _abTests;

		public UserAbConditionChecker(List<ABTestData> abTests)
		{
		}

		public bool CheckCondition(string conditionValue)
		{
			return false;
		}
	}
}
