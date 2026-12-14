namespace TidyRoom.Core.RoomArt
{
	public class RoomArtConfig
	{
		private const string LogTag = "[RoomArtConfig]";

		public bool Enabled;

		public int PrefetchStartLevel;

		public int AheadWifi;

		public int AheadCellular;

		public const bool DefaultReplaceBuildNames = true;

		public bool ReplaceBuildNames;

		public static RoomArtConfig Parse(string json)
		{
			return null;
		}
	}
}
