using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class UpdateAdStatsCommand : BackendCommand<UpdateAdStatsRequest, UpdateAdStatsResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public UpdateAdStatsCommand(UpdateAdStatsRequest payload)
			: base(default(UpdateAdStatsRequest))
		{
		}
	}
}
