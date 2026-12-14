using Google.Protobuf.Reflection;

namespace Proto.TidyRoom.Backend
{
	public enum SocialProvider
	{
		[OriginalName("SOCIAL_PROVIDER_UNKNOWN")]
		Unknown = 0,
		[OriginalName("APPLE")]
		Apple = 1,
		[OriginalName("GOOGLE")]
		Google = 2
	}
}
