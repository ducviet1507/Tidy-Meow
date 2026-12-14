using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class GetAllKeyValuePairCommand : BackendCommand<GetAllKeyValuePairRequest, GetAllKeyValuePairResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public GetAllKeyValuePairCommand(GetAllKeyValuePairRequest payload)
			: base(default(GetAllKeyValuePairRequest))
		{
		}
	}
}
