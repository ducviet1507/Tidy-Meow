namespace TidyRoom.Core.Utils.Pooling
{
	public interface IPoolable
	{
		int GetPoolId();

		void OnSpawn();

		void OnRecycle();
	}
}
