using Newtonsoft.Json;

namespace TidyRoom.Core.Levels
{
	public class LevelReleaseEntry
	{
		public int Index;

		public string File;

		public long Size;

		public string Sha256;

		[JsonIgnore]
		public string H16;

		[JsonIgnore]
		public string FileName => null;
	}
}
