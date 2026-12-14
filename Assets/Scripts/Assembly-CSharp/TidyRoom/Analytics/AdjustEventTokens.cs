using System.Collections.Generic;

namespace TidyRoom.Analytics
{
	public static class AdjustEventTokens
	{
		public const string AppToken = "la9fhbtvkem8";

		public const string SourceHash = "5014c51c77590ee6f8dacb6bf84d390d9efa30514ed8c05d44f90ff88f641550";

		private static readonly Dictionary<string, string> Tokens;

		public static IReadOnlyDictionary<string, string> All => null;

		public static bool TryGet(AdjustEventName eventName, out string token)
		{
			token = null;
			return false;
		}
	}
}
