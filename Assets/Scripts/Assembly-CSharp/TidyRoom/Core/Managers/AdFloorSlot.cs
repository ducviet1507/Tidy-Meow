using TidyRoom.Analytics;

namespace TidyRoom.Core.Managers
{
	internal sealed class AdFloorSlot
	{
		public readonly bool IsRewarded;

		public readonly string UnitId;

		public int Index;

		public double BandMin;

		public double BandMax;

		public AdFloorSlotState State;

		public bool IsRetired;

		public MaxSdkBase.AdInfo LoadedAdInfo;

		public double Floor;

		public double Anchor;

		public string AnchorSource;

		public AdFloorLoadKind LoadKind;

		public int Trial;

		public int LoadTrial;

		public string LoadScript;

		public string LoadScriptHash;

		public AdFloorLoad Load;

		public string LoadedLoadId;

		public AdFloorLoad LoadedLoad;

		public int ErrorCount;

		public int WhileShowingCount;

		public int TimerId;

		public double LoadRequestedAt;

		public double ShowStartedAt;

		public double WaitUntil;

		public double StoppedAt;

		public AdUnit Borrower;

		public bool IsShowGivenUp;

		public bool IsLoadDuringGivenUpShow;

		public double WaitSecondsLeft => 0.0;

		public bool IsShowingFresh => false;

		public double LoadedRevenue => 0.0;

		public double LoadedEcpm => 0.0;

		public string Name => null;

		public AdFloorSlot(bool isRewarded, string unitId)
		{
		}
	}
}
