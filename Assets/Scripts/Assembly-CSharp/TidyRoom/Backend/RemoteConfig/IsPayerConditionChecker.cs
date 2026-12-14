using TidyRoom.Core.Shop;

namespace TidyRoom.Backend.RemoteConfig
{
	public class IsPayerConditionChecker : IConditionChecker
	{
		private readonly PurchaseDataModel _purchaseData;

		public IsPayerConditionChecker(PurchaseDataModel purchaseData)
		{
		}

		public bool CheckCondition(string conditionValue)
		{
			return false;
		}
	}
}
