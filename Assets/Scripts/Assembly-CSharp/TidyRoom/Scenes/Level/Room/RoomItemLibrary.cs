using System.Collections.Generic;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Room
{
	public static class RoomItemLibrary
	{
		public const string ItemsPath = "RoomItems/";

		private static readonly Dictionary<string, Sprite> Downloaded;

		private static readonly Dictionary<int, string> DownloadedNames;

		public static Sprite Load(string itemId)
		{
			return null;
		}

		public static Sprite LoadFromBuild(string itemId)
		{
			return null;
		}

		public static Sprite LoadDownloaded(string itemId)
		{
			return null;
		}

		public static void AddDownloaded(string itemId, Sprite sprite)
		{
		}

		public static void AddDownloadedName(int type, string name)
		{
		}

		public static void ClearDownloaded()
		{
		}

		public static string Name(int type)
		{
			return null;
		}
	}
}
