using System;
using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class FetchAllRemoteConfigsCommand : BackendCommand<FetchAllRemoteConfigsRequest, FetchAllRemoteConfigsResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public override TimeSpan Timeout => default(TimeSpan);

		public FetchAllRemoteConfigsCommand(FetchAllRemoteConfigsRequest payload)
			: base(default(FetchAllRemoteConfigsRequest))
		{
		}
	}
}
