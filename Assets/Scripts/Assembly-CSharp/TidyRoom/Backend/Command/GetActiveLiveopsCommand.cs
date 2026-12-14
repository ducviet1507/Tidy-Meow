using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class GetActiveLiveopsCommand : BackendCommand<GetActiveLiveopsRequest, GetActiveLiveopsResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public GetActiveLiveopsCommand(GetActiveLiveopsRequest payload)
			: base(default(GetActiveLiveopsRequest))
		{
		}
	}
}
