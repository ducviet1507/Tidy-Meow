using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using TidyRoom.Core.RoomArt;

namespace TidyRoom.Core.Levels
{
	public class LevelReleaseManifest
	{
		public const int MaxBytes = 1048576;

		public const int MaxFileBytes = 262144;

		public const int MaxEntries = 5000;

		private const int MaxIndex = 99999;

		private static readonly Regex Sha256Regex;

		public int Format;

		public string Release;

		public string BasedOn;

		public string CreatedAt;

		public string Tool;

		public List<LevelReleaseEntry> Levels;

		public int ArtFormat;

		public string ArtCatalog;

		public Dictionary<string, RoomArtCatalogEntry> Categories;

		public Dictionary<string, RoomArtCatalogEntry> Backgrounds;

		private const string LogTag = "[LevelReleaseManifest]";

		private static readonly Regex ArtPathRegex;

		private static readonly HashSet<string> ReportedArtErrors;

		private string _artJsonError;

		[JsonIgnore]
		public bool HasArt => false;

		public static bool TryParse(string release, byte[] bytes, out LevelReleaseManifest manifest, out string error)
		{
			manifest = null;
			error = null;
			return false;
		}

		private bool Validate(string release, out string error)
		{
			error = null;
			return false;
		}

		[OnError]
		internal void OnJsonError(StreamingContext context, ErrorContext errorContext)
		{
		}

		private static string ExpectedArtValue(string path)
		{
			return null;
		}

		private bool ValidateArt(string release, out string error)
		{
			error = null;
			return false;
		}

		private bool CheckArt(out string error)
		{
			error = null;
			return false;
		}
	}
}
