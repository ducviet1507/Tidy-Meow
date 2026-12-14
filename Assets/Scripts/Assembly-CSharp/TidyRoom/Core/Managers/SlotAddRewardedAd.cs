namespace TidyRoom.Core.Managers
{
	public class SlotAddRewardedAd : RewardedAdUnit
	{
		public override AdUnitId AdUnitId => default(AdUnitId);

		public SlotAddRewardedAd(string iosId, string androidId, AdManager adManager)
			: base(null, null, null)
		{
		}
	}
}
