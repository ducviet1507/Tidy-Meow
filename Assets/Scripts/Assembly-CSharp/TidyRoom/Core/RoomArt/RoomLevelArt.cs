using System.Collections.Generic;
using TidyRoom.Scenes.Level.Room;
using UnityEngine;

namespace TidyRoom.Core.RoomArt
{
	public class RoomLevelArt
	{
		public Sprite Background;

		public readonly Dictionary<string, Sprite> Sprites;

		public readonly Dictionary<string, RoomItemShape> Shapes;

		public readonly Dictionary<string, List<string>> UsedFiles;

		public readonly List<Object> Owned;

		public int Files;

		public int FromDownload;

		public int FromFallback;

		public int Missing;

		public long FallbackBytes;

		public Sprite Item(string itemId)
		{
			return null;
		}

		public RoomItemShape Shape(string itemId)
		{
			return null;
		}

		public void Release()
		{
		}
	}
}
