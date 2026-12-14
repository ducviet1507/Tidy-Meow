using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class GetAllDirectivesCommand : BackendCommand<GetAllDirectivesRequest, GetAllDirectivesResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public GetAllDirectivesCommand(GetAllDirectivesRequest payload)
			: base(default(GetAllDirectivesRequest))
		{
		}
	}
}
