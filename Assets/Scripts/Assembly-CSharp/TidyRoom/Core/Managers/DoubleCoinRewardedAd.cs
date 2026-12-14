namespace TidyRoom.Core.Managers
{
	public class DoubleCoinRewardedAd : RewardedAdUnit
	{
		public override AdUnitId AdUnitId => default(AdUnitId);

		public DoubleCoinRewardedAd(string iosId, string androidId, AdManager adManager)
			: base(null, null, null)
		{
		}
	}
}
