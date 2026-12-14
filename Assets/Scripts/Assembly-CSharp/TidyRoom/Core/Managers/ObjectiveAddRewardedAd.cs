namespace TidyRoom.Core.Managers
{
	public class ObjectiveAddRewardedAd : RewardedAdUnit
	{
		public override AdUnitId AdUnitId => default(AdUnitId);

		public ObjectiveAddRewardedAd(string iosId, string androidId, AdManager adManager)
			: base(null, null, null)
		{
		}
	}
}
