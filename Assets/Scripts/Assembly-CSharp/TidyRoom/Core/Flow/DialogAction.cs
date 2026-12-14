using TidyRoom.Core.Managers;

namespace TidyRoom.Core.Flow
{
	public abstract class DialogAction : FlowAction
	{
		public DialogManager DialogManager { get; }
	}
}
