using System;
using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class SocialSignInCommand : BackendCommand<SocialSignInRequest, SocialSignInResponse>
	{
		public override TimeSpan Timeout => default(TimeSpan);

		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public SocialSignInCommand(SocialSignInRequest payload)
			: base(default(SocialSignInRequest))
		{
		}
	}
}
