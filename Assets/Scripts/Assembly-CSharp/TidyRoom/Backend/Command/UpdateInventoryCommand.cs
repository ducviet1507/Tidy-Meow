using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class UpdateInventoryCommand : BackendCommand<UpdateInventoryRequest, UpdateInventoryResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public UpdateInventoryCommand(UpdateInventoryRequest payload)
			: base(default(UpdateInventoryRequest))
		{
		}
	}
}
