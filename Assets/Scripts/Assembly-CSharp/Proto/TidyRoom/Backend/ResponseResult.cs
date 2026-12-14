using Google.Protobuf.Reflection;

namespace Proto.TidyRoom.Backend
{
	public enum ResponseResult
	{
		[OriginalName("RESPONSE_RESULT_UNSPECIFIED")]
		Unspecified = 0,
		[OriginalName("SUCCESS")]
		Success = 1,
		[OriginalName("FAILED")]
		Failed = 2,
		[OriginalName("UNAUTHORIZED")]
		Unauthorized = 3,
		[OriginalName("USER_NOT_FOUND")]
		UserNotFound = 4
	}
}
