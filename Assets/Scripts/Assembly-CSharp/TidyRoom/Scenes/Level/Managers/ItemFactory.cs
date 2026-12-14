using TidyRoom.Core.Units;
using TidyRoom.Core.Utils.Pooling;
using TidyRoom.Scenes.Level.Pool;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Managers
{
	public class ItemFactory : IManagerUnit
	{
		private LevelGameObjectPool _pool;

		public int Id => 0;

		public void Bind()
		{
		}

		public T Spawn<T>(int poolId, bool active = true) where T : MonoBehaviour, IPoolable
		{
			return null;
		}

		public void Recycle<T>(T go) where T : MonoBehaviour, IPoolable
		{
		}

		public void Clear()
		{
		}
	}
}
