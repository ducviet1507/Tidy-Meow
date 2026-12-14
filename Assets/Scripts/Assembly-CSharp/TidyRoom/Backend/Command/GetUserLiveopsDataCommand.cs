using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class GetUserLiveopsDataCommand : BackendCommand<GetUserLiveopsDataRequest, GetUserLiveopsDataResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public GetUserLiveopsDataCommand(GetUserLiveopsDataRequest payload)
			: base(default(GetUserLiveopsDataRequest))
		{
		}
	}
}
