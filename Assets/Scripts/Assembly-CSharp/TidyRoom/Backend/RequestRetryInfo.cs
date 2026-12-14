using System.Threading;
using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend
{
	public class RequestRetryInfo
	{
		public int CommandId;

		public RequestAction Action;

		public int RetryCount;

		public CancellationTokenSource RetryCancellationTokenSource;
	}
}
