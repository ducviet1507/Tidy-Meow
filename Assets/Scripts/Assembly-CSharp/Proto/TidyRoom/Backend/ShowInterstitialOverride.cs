using Google.Protobuf.Reflection;

namespace Proto.TidyRoom.Backend
{
	public enum ShowInterstitialOverride
	{
		[OriginalName("SHOW_INTERSTITIAL_OVERRIDE_UNKNOWN")]
		Unknown = 0,
		[OriginalName("DEFAULT")]
		Default = 1,
		[OriginalName("NEVER")]
		Never = 2,
		[OriginalName("ALWAYS")]
		Always = 3
	}
}
