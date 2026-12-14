using UnityEngine;

namespace TidyRoom.Extensions
{
	public static class GameObjectExtensions
	{
		public static T TryAddComponent<T>(this GameObject obj) where T : Component
		{
			return null;
		}

		public static void SetLayerRecursive(this GameObject obj, int layer)
		{
		}
	}
}
