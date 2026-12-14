using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class ProcessDirectivesCommand : BackendCommand<ProcessDirectivesRequest, ProcessDirectivesResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public ProcessDirectivesCommand(ProcessDirectivesRequest payload)
			: base(default(ProcessDirectivesRequest))
		{
		}
	}
}
