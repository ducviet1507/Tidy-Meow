using Google.Protobuf.Reflection;

namespace Proto.TidyRoom.Backend
{
	public enum AccountTransferRedeemResult
	{
		[OriginalName("ACCOUNT_TRANSFER_REDEEM_RESULT_UNKNOWN")]
		Unknown = 0,
		[OriginalName("ACCOUNT_TRANSFER_REDEEM_RESULT_TRANSFERRED")]
		Transferred = 1,
		[OriginalName("ACCOUNT_TRANSFER_REDEEM_RESULT_ALREADY_ON_ACCOUNT")]
		AlreadyOnAccount = 2,
		[OriginalName("ACCOUNT_TRANSFER_REDEEM_RESULT_INVALID_CODE")]
		InvalidCode = 3,
		[OriginalName("ACCOUNT_TRANSFER_REDEEM_RESULT_NEEDS_CONFIRMATION")]
		NeedsConfirmation = 4,
		[OriginalName("ACCOUNT_TRANSFER_REDEEM_RESULT_RATE_LIMITED")]
		RateLimited = 5,
		[OriginalName("ACCOUNT_TRANSFER_REDEEM_RESULT_UNAVAILABLE")]
		Unavailable = 6
	}
}
