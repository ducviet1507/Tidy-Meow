using Google.Protobuf.Reflection;

namespace Proto.TidyRoom.Backend
{
	public enum SocialSignInResult
	{
		[OriginalName("SOCIAL_SIGN_IN_RESULT_UNKNOWN")]
		Unknown = 0,
		[OriginalName("LINKED")]
		Linked = 1,
		[OriginalName("ALREADY_LINKED")]
		AlreadyLinked = 2,
		[OriginalName("SWITCHED")]
		Switched = 3,
		[OriginalName("PROVIDER_ALREADY_LINKED")]
		ProviderAlreadyLinked = 4,
		[OriginalName("INVALID_TOKEN")]
		InvalidToken = 5
	}
}
