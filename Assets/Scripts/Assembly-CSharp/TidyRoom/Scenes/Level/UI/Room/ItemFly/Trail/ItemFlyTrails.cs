using System.Collections.Generic;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Room.ItemFly.Trail
{
	public class ItemFlyTrails
	{
		private readonly List<ItemFlyTrail> _trails;

		public void Attach(SpriteRenderer flyer, ItemFlyTrail prefab)
		{
		}

		public void Prewarm(ItemFlyTrail prefab, Transform parent, int count, Vector3 warmPosition, int layer, int sortingLayerId, int sortingOrder)
		{
		}

		public void Detach(SpriteRenderer flyer)
		{
		}

		public void Clear()
		{
		}

		private void RemoveDestroyed()
		{
		}

		private ItemFlyTrail FindFree(Transform parent)
		{
			return null;
		}

		private ItemFlyTrail Create(ItemFlyTrail prefab, Transform parent)
		{
			return null;
		}
	}
}
