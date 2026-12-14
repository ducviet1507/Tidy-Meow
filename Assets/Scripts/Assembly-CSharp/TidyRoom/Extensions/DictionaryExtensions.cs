using System.Collections;
using System.Collections.Generic;

namespace TidyRoom.Extensions
{
	public static class DictionaryExtensions
	{
		public static void AddRange<T>(this ICollection<T> collection, IEnumerable<T> items)
		{
		}

		public static void AddRange(this IList list, IEnumerable items)
		{
		}

		public static void Merge<T, V>(this IDictionary<T, List<V>> collection, IDictionary<T, List<V>> other)
		{
		}
	}
}
