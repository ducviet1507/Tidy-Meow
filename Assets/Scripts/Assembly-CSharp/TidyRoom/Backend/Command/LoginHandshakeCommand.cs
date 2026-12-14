using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class LoginHandshakeCommand : BackendCommand<LoginHandshakeRequest, LoginHandshakeResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public LoginHandshakeCommand(LoginHandshakeRequest payload)
			: base(default(LoginHandshakeRequest))
		{
		}
	}
}
