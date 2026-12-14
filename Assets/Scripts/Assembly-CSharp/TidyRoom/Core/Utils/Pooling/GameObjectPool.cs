using System;
using UnityEngine;

namespace TidyRoom.Core.Utils.Pooling
{
	public class GameObjectPool
	{
		private readonly GameObjectPoolStack[] poolArray;

		private readonly Transform poolParent;

		public GameObjectPool(Type poolIdType)
		{
		}

		public void CreatePool<T>(T go, int amount) where T : MonoBehaviour, IPoolable
		{
		}

		public T Spawn<T>(int poolId, bool active = true) where T : MonoBehaviour, IPoolable
		{
			return null;
		}

		public void Recycle<T>(T go) where T : MonoBehaviour, IPoolable
		{
		}

		public void ClearPool(int poolId, int amount = 0)
		{
		}

		public void Clear()
		{
		}
	}
}
