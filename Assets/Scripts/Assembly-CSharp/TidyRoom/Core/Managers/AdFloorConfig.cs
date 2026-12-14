using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TidyRoom.Core.Managers
{
	public sealed class AdFloorConfig
	{
		public bool Enabled;

		public AdFloorFormatConfig Rewarded;

		public AdFloorFormatConfig Interstitial;

		public int AnchorCount;

		public int HistoryLimit;

		public double ParkSec;

		public double CascadeMargin;

		public double StaleHours;

		public bool DisableAutoRetries;

		public bool DisableBackToBack;

		public AdFloorScriptConfig Script;

		public string ScriptBaseUrl;

		public double LadderRetrySec;

		public int LadderMaxTrials;

		public bool LoadEvents;

		public double LoadEventSample;

		public bool ScriptUpdate;

		private static readonly JsonSerializerSettings Settings;

		public static AdFloorConfig Default => null;

		public static AdFloorConfig Parse(string source)
		{
			return null;
		}

		private static bool HasSlots(JObject root, string formatKey)
		{
			return false;
		}

		private static double ClampFinite(double value, double min, double max, double fallback)
		{
			return 0.0;
		}

		public AdFloorFormatConfig Of(bool isRewarded)
		{
			return null;
		}
	}
}
