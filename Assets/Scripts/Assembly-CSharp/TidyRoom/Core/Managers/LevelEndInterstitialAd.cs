namespace TidyRoom.Core.Managers
{
	public class LevelEndInterstitialAd : InterstitialAdUnit
	{
		public override AdUnitId AdUnitId => default(AdUnitId);

		public LevelEndInterstitialAd(string iosId, string androidId, AdManager adManager)
			: base(null, null, null)
		{
		}
	}
}
