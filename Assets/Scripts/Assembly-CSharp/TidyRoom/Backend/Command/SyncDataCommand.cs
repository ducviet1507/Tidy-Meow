using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class SyncDataCommand : BackendCommand<SyncDataRequest, SyncDataResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public SyncDataCommand(SyncDataRequest payload)
			: base(default(SyncDataRequest))
		{
		}
	}
}
