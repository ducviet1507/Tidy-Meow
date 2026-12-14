using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class DeleteKeyValuePairCommand : BackendCommand<DeleteKeyValuePairRequest, DeleteKeyValuePairResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public DeleteKeyValuePairCommand(DeleteKeyValuePairRequest payload)
			: base(default(DeleteKeyValuePairRequest))
		{
		}
	}
}
