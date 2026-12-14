using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class GetMarketingCommand : BackendCommand<GetMarketingRequest, GetMarketingResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public GetMarketingCommand(GetMarketingRequest payload)
			: base(default(GetMarketingRequest))
		{
		}
	}
}
