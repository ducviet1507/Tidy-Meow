using System;
using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class SendClientDataCommand : BackendCommand<SendClientDataRequest, SendClientDataResponse>
	{
		public const int TimeoutSeconds = 30;

		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public override TimeSpan Timeout => default(TimeSpan);

		public SendClientDataCommand(SendClientDataRequest payload)
			: base(default(SendClientDataRequest))
		{
		}
	}
}
