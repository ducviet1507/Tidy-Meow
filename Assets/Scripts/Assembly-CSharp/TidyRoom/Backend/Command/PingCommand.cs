using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class PingCommand : BackendCommand<PingRequest, PingResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public PingCommand(PingRequest payload)
			: base(default(PingRequest))
		{
		}
	}
}
