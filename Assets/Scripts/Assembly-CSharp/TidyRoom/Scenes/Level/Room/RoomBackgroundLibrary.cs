using System.Collections.Generic;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Room
{
	public static class RoomBackgroundLibrary
	{
		private const string BackgroundsPath = "RoomBackgrounds/";

		private const string LegacyNamesResource = "RoomBackgroundLegacyNames";

		private static readonly Dictionary<string, Sprite> Downloaded;

		private static Dictionary<string, string> _legacyNames;

		public static string Resolve(string background)
		{
			return null;
		}

		public static Sprite Load(string background)
		{
			return null;
		}

		public static Sprite LoadFromBuild(string background)
		{
			return null;
		}

		public static Sprite LoadDownloaded(string background)
		{
			return null;
		}

		public static void AddDownloaded(string background, Sprite sprite)
		{
		}

		public static void ClearDownloaded()
		{
		}
	}
}
