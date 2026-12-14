using System.Collections.Generic;

namespace TidyRoom.Core.Managers
{
	public sealed class AdFloorScriptInput
	{
		public string Platform;

		public bool IsRewarded;

		public int Slot;

		public int Trial;

		public List<(double Ecpm, long Ms)> History;

		public double BestReadyEcpm;

		public int ShowCount;

		public int SessionExactCount;

		public long NowMs;

		public double BandMin;

		public double BandMax;

		public int AnchorCount;

		public int HistoryLimit;

		public double ParkSec;

		public double CascadeMargin;

		public double StaleHours;

		public int LadderMaxTrials;

		public long InstallMs;

		public string Country;

		public string Campaign;

		public string CampaignId;

		public string MediaSource;

		public string AfStatus;

		public int PurchaseCount;

		public List<long> RecentPurchasesMs;

		public int LifetimeShows;

		public static AdFloorScriptInput Sample()
		{
			return null;
		}

		public string ToJson(string paramsJson)
		{
			return null;
		}

		internal static string Number(double value)
		{
			return null;
		}

		internal static string Text(string value)
		{
			return null;
		}
	}
}
