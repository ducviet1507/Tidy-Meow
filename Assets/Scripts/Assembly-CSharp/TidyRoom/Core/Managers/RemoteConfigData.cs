using System.Collections.Generic;

namespace TidyRoom.Core.Managers
{
	public class RemoteConfigData
	{
		public int Version;

		public Dictionary<string, RemoteConfigProperties> Configs;
	}
}
