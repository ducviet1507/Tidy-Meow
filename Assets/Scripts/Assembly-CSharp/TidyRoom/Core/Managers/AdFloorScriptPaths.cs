namespace TidyRoom.Core.Managers
{
	public static class AdFloorScriptPaths
	{
		public const string ProdBaseUrl = "https://cdn.circlegames.net/tidy-room/ad-scripts/prod";

		public const string DevBaseUrl = "https://cdn.circlegames.net/tidy-room/ad-scripts/dev";

		public const string DefaultBaseUrl = "https://cdn.circlegames.net/tidy-room/ad-scripts/prod";

		public static string ResolveBaseUrl(string remoteBaseUrl)
		{
			return null;
		}

		public static string ScriptUrl(string baseUrl, AdFloorScriptConfig script)
		{
			return null;
		}
	}
}
