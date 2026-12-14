using Proto.TidyRoom.Backend;

namespace TidyRoom.Backend.Command
{
	public class UpdateAvatarCommand : BackendCommand<UpdateAvatarRequest, UpdateAvatarResponse>
	{
		public override RequestAction Action => default(RequestAction);

		public override RetryHandlingType RetryHandling => default(RetryHandlingType);

		public UpdateAvatarCommand(UpdateAvatarRequest payload)
			: base(default(UpdateAvatarRequest))
		{
		}
	}
}
