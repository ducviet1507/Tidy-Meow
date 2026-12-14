using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class LevelEndCommand : BackendCommand<LevelEndRequest, LevelEndResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public LevelEndCommand(LevelEndRequest payload)
			: base(default(LevelEndRequest))
		{
		}
	}
}
