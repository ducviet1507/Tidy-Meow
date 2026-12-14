using TidyRoom.Core.Save;

namespace TidyRoom.Backend.RemoteConfig
{
	public class KvpExistsConditionChecker : IConditionChecker
	{
		private readonly KeyValueData _keyValueData;

		public KvpExistsConditionChecker(KeyValueData keyValueData)
		{
		}

		public bool CheckCondition(string conditionValue)
		{
			return false;
		}
	}
}
