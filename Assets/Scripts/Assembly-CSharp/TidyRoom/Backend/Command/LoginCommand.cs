using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class LoginCommand : BackendCommand<LoginRequest, LoginResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public LoginCommand(LoginRequest payload)
			: base(default(LoginRequest))
		{
		}
	}
}
