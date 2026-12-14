namespace TidyRoom.Core.Interfaces
{
	public interface IInteractable
	{
		bool IsInteractable { get; }

		void SetInteractable(bool value);

		void TouchDown();

		void TouchUp();

		void TouchActive();
	}
}
