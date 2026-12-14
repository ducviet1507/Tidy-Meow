using System;
using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class SocialSignOutCommand : BackendCommand<SocialSignOutRequest, SocialSignOutResponse>
	{
		public override TimeSpan Timeout => default(TimeSpan);

		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public SocialSignOutCommand(SocialSignOutRequest payload)
			: base(default(SocialSignOutRequest))
		{
		}
	}
}
