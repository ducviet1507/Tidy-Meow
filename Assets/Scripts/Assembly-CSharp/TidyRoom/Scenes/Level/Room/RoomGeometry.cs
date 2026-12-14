using System.Collections.Generic;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Room
{
	public static class RoomGeometry
	{
		private const float CoverEach = 0.01f;

		private const float CoverTotal = 0.045f;

		private const int CoverGrid = 40;

		public static Vector2[] ToWorld(float[][] local, Vector2 position, Vector2 scale, float angle)
		{
			return null;
		}

		public static Rect BoundsOf(Vector2[] poly)
		{
			return default(Rect);
		}

		public static bool Inside(Vector2 point, Vector2[] poly)
		{
			return false;
		}

		public static float DistanceTo(Vector2 point, RoomItemModel item)
		{
			return 0f;
		}

		private static float DistanceToEdges(Vector2 point, Vector2[] poly)
		{
			return 0f;
		}

		public static bool IsCovered(RoomItemModel item, IReadOnlyList<RoomItemModel> items, float coverOwn)
		{
			return false;
		}

		public static float ShareOn(RoomItemModel top, RoomItemModel item)
		{
			return 0f;
		}
	}
}
