using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class DeleteUserCommand : BackendCommand<DeleteUserRequest, DeleteUserResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public DeleteUserCommand(DeleteUserRequest payload)
			: base(default(DeleteUserRequest))
		{
		}
	}
}
