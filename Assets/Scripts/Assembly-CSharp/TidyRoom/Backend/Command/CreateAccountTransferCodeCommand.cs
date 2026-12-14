using System;
using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class CreateAccountTransferCodeCommand : BackendCommand<CreateAccountTransferCodeRequest, CreateAccountTransferCodeResponse>
	{
		public override TimeSpan Timeout => default(TimeSpan);

		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public CreateAccountTransferCodeCommand(CreateAccountTransferCodeRequest payload)
			: base(default(CreateAccountTransferCodeRequest))
		{
		}
	}
}
