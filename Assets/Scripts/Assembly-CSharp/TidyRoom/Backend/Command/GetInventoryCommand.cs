using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class GetInventoryCommand : BackendCommand<GetInventoryRequest, GetInventoryResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public GetInventoryCommand(GetInventoryRequest payload)
			: base(default(GetInventoryRequest))
		{
		}
	}
}
