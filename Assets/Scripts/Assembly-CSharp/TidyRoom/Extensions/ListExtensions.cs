using System;
using System.Collections.Generic;
using UnityEngine;

namespace TidyRoom.Extensions
{
	public static class ListExtensions
	{
		public static T Random<T>(this IList<T> list)
		{
			return default(T);
		}

		public static void Shuffle<T>(this List<T> list)
		{
		}

		public static void Shuffle<T>(this List<T> list, System.Random random)
		{
		}

		public static void AddMultiple<T>(this List<T> list, T item, int count = 1)
		{
		}

		public static void RemoveAtIndexes<T>(this List<T> list, IEnumerable<int> indexes)
		{
		}

		public static Vector3 Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, Vector3> selector)
		{
			return default(Vector3);
		}

		public static Vector3 Average<TSource>(this IEnumerable<TSource> source, Func<TSource, Vector3> selector)
		{
			return default(Vector3);
		}

		public static Vector2 Average<TSource>(this IEnumerable<TSource> source, Func<TSource, Vector2Int> selector)
		{
			return default(Vector2);
		}
	}
}
