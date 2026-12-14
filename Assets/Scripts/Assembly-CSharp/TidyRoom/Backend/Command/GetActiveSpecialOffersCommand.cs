using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class GetActiveSpecialOffersCommand : BackendCommand<GetActiveSpecialOffersRequest, GetActiveSpecialOffersResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public GetActiveSpecialOffersCommand(GetActiveSpecialOffersRequest payload)
			: base(default(GetActiveSpecialOffersRequest))
		{
		}
	}
}
