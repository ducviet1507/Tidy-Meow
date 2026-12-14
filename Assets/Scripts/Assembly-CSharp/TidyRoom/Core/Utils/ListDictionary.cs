using System.Collections.Generic;

namespace TidyRoom.Core.Utils
{
	public class ListDictionary<TKey, TValue> : Dictionary<TKey, List<TValue>>
	{
		public bool TryAdd(TKey key, TValue value)
		{
			return false;
		}

		public void Add(TKey key, TValue value)
		{
		}

		public void Remove(TKey key, TValue value)
		{
		}

		public bool ContainsValue(TKey key, TValue value)
		{
			return false;
		}
	}
}
