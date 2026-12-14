using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class UpdateMarketingCommand : BackendCommand<UpdateMarketingRequest, UpdateMarketingResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public UpdateMarketingCommand(UpdateMarketingRequest payload)
			: base(default(UpdateMarketingRequest))
		{
		}
	}
}
