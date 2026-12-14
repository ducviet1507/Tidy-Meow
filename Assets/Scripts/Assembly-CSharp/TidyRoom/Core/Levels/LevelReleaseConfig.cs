using Newtonsoft.Json;

namespace TidyRoom.Core.Levels
{
	public class LevelReleaseConfig
	{
		private class RawConfig
		{
			public string Release;

			public string BaseUrl;
		}

		private const string LogTag = "[LevelReleaseConfig]";

		public string Release;

		public string BaseUrl;

		[JsonIgnore]
		public bool IsValid;

		public static LevelReleaseConfig Parse(string json)
		{
			return null;
		}
	}
}
