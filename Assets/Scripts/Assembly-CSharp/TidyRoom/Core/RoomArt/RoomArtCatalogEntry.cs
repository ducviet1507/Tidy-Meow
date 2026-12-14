using System.Collections.Generic;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace TidyRoom.Core.RoomArt
{
	public class RoomArtCatalogEntry
	{
		public const int MaxFileBytes = 4194304;

		public const int MaxRawBytes = 8388608;

		private static readonly Regex HashRegex;

		private static readonly Regex Sha256Regex;

		private static readonly Regex FileRegex;

		private static readonly Regex IdRegex;

		public string Hash;

		public string File;

		public long Size;

		public long RawSize;

		public string Sha256;

		public List<string> Items;

		[JsonIgnore]
		public HashSet<string> ItemSet;

		public bool Validate(string id, bool isCategory, out string error)
		{
			error = null;
			return false;
		}
	}
}
