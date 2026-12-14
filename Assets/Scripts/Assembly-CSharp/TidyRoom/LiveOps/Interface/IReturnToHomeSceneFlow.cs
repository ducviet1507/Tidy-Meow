namespace TidyRoom.LiveOps.Interface
{
	public interface IReturnToHomeSceneFlow
	{
		bool ShownInThisSession { get; set; }

		bool PushReturnToHomeSceneFlows(bool shouldDisableInput);
	}
}
