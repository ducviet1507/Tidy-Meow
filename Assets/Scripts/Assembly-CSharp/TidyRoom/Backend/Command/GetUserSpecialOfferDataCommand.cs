using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class GetUserSpecialOfferDataCommand : BackendCommand<GetUserSpecialOfferDataRequest, GetUserSpecialOfferDataResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public GetUserSpecialOfferDataCommand(GetUserSpecialOfferDataRequest payload)
			: base(default(GetUserSpecialOfferDataRequest))
		{
		}
	}
}
