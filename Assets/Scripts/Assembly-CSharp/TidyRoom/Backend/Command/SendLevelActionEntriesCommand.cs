using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class SendLevelActionEntriesCommand : BackendCommand<SendLevelActionEntriesRequest, SendLevelActionEntriesResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public SendLevelActionEntriesCommand(SendLevelActionEntriesRequest payload)
			: base(default(SendLevelActionEntriesRequest))
		{
		}
	}
}
