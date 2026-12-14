using UnityEngine;

namespace TidyRoom.Core.Save
{
	public static class DetailedLevelActionEncoding
	{
		public static int EncodeCell(Vector2Int cell)
		{
			return 0;
		}

		public static Vector2Int DecodeCell(int encoded)
		{
			return default(Vector2Int);
		}

		public static float EncodePlayOn(int movedCount, EgoPlayOnKind kind, bool isClearAll)
		{
			return 0f;
		}

		public static bool TryDecodePlayOn(float value, out int movedCount, out EgoPlayOnKind kind, out bool isClearAll)
		{
			movedCount = default(int);
			kind = default(EgoPlayOnKind);
			isClearAll = default(bool);
			return false;
		}
	}
}
