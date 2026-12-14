namespace TidyRoom.Core.Managers
{
	public class ObjectiveFillRewardedAd : RewardedAdUnit
	{
		public override AdUnitId AdUnitId => default(AdUnitId);

		public ObjectiveFillRewardedAd(string iosId, string androidId, AdManager adManager)
			: base(null, null, null)
		{
		}
	}
}
