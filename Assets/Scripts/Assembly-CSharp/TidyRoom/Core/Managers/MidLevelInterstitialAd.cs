namespace TidyRoom.Core.Managers
{
	public class MidLevelInterstitialAd : InterstitialAdUnit
	{
		public override AdUnitId AdUnitId => default(AdUnitId);

		protected override bool CanLoad => false;

		public MidLevelInterstitialAd(string iosId, string androidId, AdManager adManager)
			: base(null, null, null)
		{
		}
	}
}
