namespace TidyRoom.Backend.Command
{
	public enum RequestFailureCause
	{
		None = 0,
		NotSent = 1,
		NoAnswer = 2,
		TimedOut = 3,
		HttpError = 4,
		BadReply = 5,
		Refused = 6,
		UserNotFound = 7,
		Cancelled = 8
	}
}
