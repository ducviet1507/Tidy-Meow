using System.Collections.Generic;
using UnityEngine;

namespace TidyRoom.Core.Utils
{
	public static class Directions
	{
		public const int Any = -2147483648;

		public const int Top = 0;

		public const int TopRight = 1;

		public const int Right = 2;

		public const int BottomRight = 3;

		public const int Bottom = 4;

		public const int BottomLeft = 5;

		public const int Left = 6;

		public const int TopLeft = 7;

		public static readonly List<int> All;

		public static readonly List<int> Diagonal;

		public static readonly List<int> Orthogonal;

		public static int Opposite(int direction)
		{
			return 0;
		}

		public static Vector2Int ToVector2Int(int direction)
		{
			return default(Vector2Int);
		}

		public static bool IsOrthogonal(int direction)
		{
			return false;
		}
	}
}
