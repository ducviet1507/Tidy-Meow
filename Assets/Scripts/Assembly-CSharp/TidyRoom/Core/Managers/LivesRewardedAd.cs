namespace TidyRoom.Core.Managers
{
	public class LivesRewardedAd : RewardedAdUnit
	{
		public override AdUnitId AdUnitId => default(AdUnitId);

		public LivesRewardedAd(string iosId, string androidId, AdManager adManager)
			: base(null, null, null)
		{
		}
	}
}
