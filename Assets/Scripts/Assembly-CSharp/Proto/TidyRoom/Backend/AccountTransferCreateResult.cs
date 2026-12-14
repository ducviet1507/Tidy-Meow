using Google.Protobuf.Reflection;

namespace Proto.TidyRoom.Backend
{
	public enum AccountTransferCreateResult
	{
		[OriginalName("ACCOUNT_TRANSFER_CREATE_RESULT_UNKNOWN")]
		Unknown = 0,
		[OriginalName("ACCOUNT_TRANSFER_CREATE_RESULT_CREATED")]
		Created = 1,
		[OriginalName("ACCOUNT_TRANSFER_CREATE_RESULT_PROGRESS_NOT_SYNCED")]
		ProgressNotSynced = 2,
		[OriginalName("ACCOUNT_TRANSFER_CREATE_RESULT_RATE_LIMITED")]
		RateLimited = 3,
		[OriginalName("ACCOUNT_TRANSFER_CREATE_RESULT_UNAVAILABLE")]
		Unavailable = 4
	}
}
