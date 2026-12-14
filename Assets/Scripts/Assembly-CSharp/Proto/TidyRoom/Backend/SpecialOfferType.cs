using Google.Protobuf.Reflection;

namespace Proto.TidyRoom.Backend
{
	public enum SpecialOfferType
	{
		[OriginalName("SPECIAL_OFFER_TYPE_UNKNOWN")]
		Unknown = 0,
		[OriginalName("STARTER_PACK")]
		StarterPack = 1,
		[OriginalName("NO_ADS")]
		NoAds = 2,
		[OriginalName("FAIL_OFFER")]
		FailOffer = 3,
		[OriginalName("JELLY_PASS")]
		JellyPass = 4,
		[OriginalName("WATCH_TO_WIN")]
		WatchToWin = 5
	}
}
