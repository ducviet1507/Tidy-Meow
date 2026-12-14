using System.Collections.Generic;

namespace TidyRoom.Core.Save
{
	public class KeyValueData
	{
		public Dictionary<string, string> KeyValues;

		public bool Contains(string key)
		{
			return false;
		}

		public bool TryGet(string key, out string value)
		{
			value = null;
			return false;
		}

		public bool TryGet<T>(string key, out T value)
		{
			value = default(T);
			return false;
		}

		public bool Remove(string key)
		{
			return false;
		}

		public bool ForceAdd(string key, object value)
		{
			return false;
		}

		public bool TryAdd(string key, object value)
		{
			return false;
		}

		public bool TrySet(string key, object value)
		{
			return false;
		}

		public bool ShouldHandle(string key)
		{
			return false;
		}
	}
}
