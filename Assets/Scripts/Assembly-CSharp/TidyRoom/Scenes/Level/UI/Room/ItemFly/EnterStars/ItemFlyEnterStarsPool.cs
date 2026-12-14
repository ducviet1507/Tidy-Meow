using System.Collections.Generic;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Room.ItemFly.EnterStars
{
	public class ItemFlyEnterStarsPool
	{
		public const int MaxBursts = 12;

		private const float WarmBoxWidth = 0.001f;

		private readonly List<ItemFlyEnterStars> _bursts;

		private int _next;

		public void Play(ItemFlyEnterStars prefab, SpriteRenderer flyer, Vector3 mouth, float boxWidth)
		{
		}

		public void Prewarm(ItemFlyEnterStars prefab, Transform parent, Vector3 warmPosition, int layer, int sortingLayerId, int sortingOrder)
		{
		}

		public void Clear()
		{
		}

		private void RemoveDestroyed()
		{
		}

		private ItemFlyEnterStars FindFree(Transform parent)
		{
			return null;
		}

		private int CountUnder(Transform parent)
		{
			return 0;
		}

		private ItemFlyEnterStars Create(ItemFlyEnterStars prefab, Transform parent)
		{
			return null;
		}
	}
}
