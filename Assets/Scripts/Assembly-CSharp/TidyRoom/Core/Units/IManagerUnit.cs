namespace TidyRoom.Core.Units
{
	public interface IManagerUnit
	{
		int Id { get; }

		void Bind();

		void Clear();
	}
}
