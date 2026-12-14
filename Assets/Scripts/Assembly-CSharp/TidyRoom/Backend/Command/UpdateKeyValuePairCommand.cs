using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class UpdateKeyValuePairCommand : BackendCommand<UpdateKeyValuePairRequest, UpdateKeyValuePairResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public UpdateKeyValuePairCommand(UpdateKeyValuePairRequest payload)
			: base(default(UpdateKeyValuePairRequest))
		{
		}
	}
}
