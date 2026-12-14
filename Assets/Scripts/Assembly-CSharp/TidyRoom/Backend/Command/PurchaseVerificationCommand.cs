using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class PurchaseVerificationCommand : BackendCommand<PurchaseVerificationRequest, PurchaseVerificationResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public PurchaseVerificationCommand(PurchaseVerificationRequest payload)
			: base(default(PurchaseVerificationRequest))
		{
		}
	}
}
