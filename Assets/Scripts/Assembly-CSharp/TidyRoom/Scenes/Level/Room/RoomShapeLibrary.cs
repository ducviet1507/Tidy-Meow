using System.Collections.Generic;

namespace TidyRoom.Scenes.Level.Room
{
	public static class RoomShapeLibrary
	{
		private const string ShapesResource = "RoomItemShapes";

		private static readonly Dictionary<string, RoomItemShape> Downloaded;

		private static Dictionary<string, RoomItemShape> _shapes;

		public static RoomItemShape Get(string itemId)
		{
			return null;
		}

		public static void SetDownloaded(string itemId, RoomItemShape shape)
		{
		}

		public static void ClearDownloaded()
		{
		}
	}
}
