using System.Collections.Generic;
using UnityEngine;

namespace TidyRoom.Core.Utils.Pooling
{
	public class GameObjectPoolStack
	{
		private readonly MonoBehaviour gameObject;

		private readonly Stack<IPoolable> stack;

		private readonly HashSet<int> set;

		public int Count => 0;

		public GameObjectPoolStack(MonoBehaviour obj, int size)
		{
		}

		public void Push(IPoolable obj)
		{
		}

		public IPoolable Pop()
		{
			return null;
		}

		public void Clear()
		{
		}
	}
}
