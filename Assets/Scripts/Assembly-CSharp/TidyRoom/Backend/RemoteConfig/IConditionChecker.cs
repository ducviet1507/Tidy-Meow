namespace TidyRoom.Backend.RemoteConfig
{
	public interface IConditionChecker
	{
		bool CheckCondition(string conditionValue);
	}
}
