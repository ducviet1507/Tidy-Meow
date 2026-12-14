namespace TidyRoom.Backend.Command
{
	public enum RequestFailure
	{
		None = 0,
		NotSent = 1,
		Lost = 2,
		Rejected = 3,
		UserNotFound = 4
	}
}
