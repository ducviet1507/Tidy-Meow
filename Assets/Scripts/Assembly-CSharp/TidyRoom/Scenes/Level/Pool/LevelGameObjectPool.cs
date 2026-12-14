using TidyRoom.Core.Utils.Pooling;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Pool
{
	public class LevelGameObjectPool
	{
		private readonly GameObjectPool pool;

		public T Spawn<T>(int poolId, bool active) where T : MonoBehaviour, IPoolable
		{
			return null;
		}

		public void Recycle<T>(T go) where T : MonoBehaviour, IPoolable
		{
		}

		public void InitializePersistentPools()
		{
		}

		public void Clear()
		{
		}
	}
}
