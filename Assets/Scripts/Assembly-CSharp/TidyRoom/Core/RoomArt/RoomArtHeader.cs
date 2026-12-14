using System.Collections.Generic;

namespace TidyRoom.Core.RoomArt
{
	public class RoomArtHeader : RoomArtTexture
	{
		public string Hash;

		public string Encoder;

		public int PixelsPerUnit;

		public Dictionary<string, string> Names;

		public List<RoomArtTexture> Items;
	}
}
