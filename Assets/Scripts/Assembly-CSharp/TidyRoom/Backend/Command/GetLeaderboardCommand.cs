using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class GetLeaderboardCommand : BackendCommand<GetLeaderboardRequest, GetLeaderboardResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public GetLeaderboardCommand(GetLeaderboardRequest payload)
			: base(default(GetLeaderboardRequest))
		{
		}
	}
}
