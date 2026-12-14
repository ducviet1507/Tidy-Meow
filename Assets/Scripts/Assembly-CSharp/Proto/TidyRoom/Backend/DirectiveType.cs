using Google.Protobuf.Reflection;

namespace Proto.TidyRoom.Backend
{
	public enum DirectiveType
	{
		[OriginalName("DIRECTIVE_TYPE_UNKNOWN")]
		Unknown = 0,
		[OriginalName("SET_INVENTORY")]
		SetInventory = 1,
		[OriginalName("DELTA_INVENTORY")]
		DeltaInventory = 2,
		[OriginalName("SET_LIVEOPS")]
		SetLiveops = 3,
		[OriginalName("SET_KVP")]
		SetKvp = 4,
		[OriginalName("DELETE_KVP")]
		DeleteKvp = 5,
		[OriginalName("SET_LEVEL")]
		SetLevel = 6,
		[OriginalName("SEND_CLIENT_DATA")]
		SendClientData = 7,
		[OriginalName("INTERSTITIAL_OVERRIDE")]
		InterstitialOverride = 8
	}
}
