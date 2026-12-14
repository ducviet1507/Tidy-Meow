using System;
using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public abstract class BackendCommand<TRequest, TResponse>
	{
		public abstract RequestAction Action { get; }

		public abstract RetryHandlingType RetryHandling { get; }

		public virtual TimeSpan Timeout => default(TimeSpan);

		public TRequest Payload { get; }

		public RequestFailure Failure { get; set; }

		public RequestFailureCause FailureCause { get; set; }

		public bool AllowedAfterAccountTransfer { get; set; }

		public BackendCommand(TRequest request)
		{
		}
	}
}
