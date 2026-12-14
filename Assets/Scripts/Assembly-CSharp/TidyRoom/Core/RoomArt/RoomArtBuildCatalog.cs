using System.Collections.Generic;
using Newtonsoft.Json;

namespace TidyRoom.Core.RoomArt
{
	public class RoomArtBuildCatalog
	{
		public class BuildEntry
		{
			public string Hash;

			public List<string> Items;

			public bool Remote;

			public bool InBuild;

			[JsonIgnore]
			public HashSet<string> ItemSet;
		}

		private const string LogTag = "[RoomArtBuildCatalog]";

		public const string RelativePath = "RoomArt/build-catalog.json";

		public int ArtFormat;

		public int FirstLevels;

		public int LastLevels;

		public int CampaignLevels;

		public Dictionary<string, BuildEntry> Categories;

		public Dictionary<string, BuildEntry> Backgrounds;

		[JsonIgnore]
		public bool IsMissing;

		[JsonIgnore]
		public bool HasAllArt;

		[JsonIgnore]
		public string Fingerprint;

		public static RoomArtBuildCatalog Current { get; private set; }

		public static bool IsInAppLevel(int levelIndex)
		{
			return false;
		}

		public static RoomArtBuildCatalog Load()
		{
			return null;
		}
	}
}
