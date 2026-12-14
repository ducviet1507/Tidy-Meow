using System;
using System.Reflection;

namespace TidyRoom.Core.Save
{
	[Serializable]
	[Obfuscation(Exclude = true)]
	public struct DetailedLevelActionEntry
	{
		public string Action;

		public int ItemPlaceIndex;

		public float Value;

		public int SpentTime;

		public long Timestamp;

		public DetailedLevelActionEntry(string action, int itemPlaceIndex = -1, int spentTime = -1, float value = -1f, long timestamp = -1L)
		{
			Action = null;
			ItemPlaceIndex = 0;
			Value = 0f;
			SpentTime = 0;
			Timestamp = 0L;
		}
	}
}
