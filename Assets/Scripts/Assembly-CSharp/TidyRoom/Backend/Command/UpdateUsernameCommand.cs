using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class UpdateUsernameCommand : BackendCommand<UpdateUsernameRequest, UpdateUsernameResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public UpdateUsernameCommand(UpdateUsernameRequest payload)
			: base(default(UpdateUsernameRequest))
		{
		}
	}
}
