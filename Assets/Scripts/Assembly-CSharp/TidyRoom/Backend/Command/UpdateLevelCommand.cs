using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class UpdateLevelCommand : BackendCommand<UpdateLevelRequest, UpdateLevelResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public UpdateLevelCommand(UpdateLevelRequest payload)
			: base(default(UpdateLevelRequest))
		{
		}
	}
}
