using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class GetDataMarketingCommand : BackendCommand<GetDataMarketingRequest, GetDataMarketingResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public GetDataMarketingCommand(GetDataMarketingRequest payload)
			: base(default(GetDataMarketingRequest))
		{
		}
	}
}
