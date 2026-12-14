using TidyRoom.Core.Save;

namespace TidyRoom.Backend.RemoteConfig
{
	public class KvpConditionChecker : IConditionChecker
	{
		private readonly KeyValueData _keyValueData;

		public KvpConditionChecker(KeyValueData keyValueData)
		{
		}

		public bool CheckCondition(string conditionValue)
		{
			return false;
		}
	}
}
