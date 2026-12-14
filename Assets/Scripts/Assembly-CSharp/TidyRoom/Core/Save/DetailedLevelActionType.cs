namespace TidyRoom.Core.Save
{
	public static class DetailedLevelActionType
	{
		public const string Hold = "H";

		public const string Release = "R";

		public const string Step = "S";

		public const string Collect = "C";

		public const string EgoTimeSeen = "ETS";

		public const string EgoTimeUsed = "ETU";

		public const string EgoPlayOnUsed = "EPU";

		public const string GamePausedButton = "GP";

		public const string GamePausedFocus = "GPF";

		public const string GamePausedResume = "GPR";

		public const string GameResumed = "GR";

		public const string ApplicationFocusOut = "FO";

		public const string ApplicationFocusIn = "FI";

		public const string LevelStart = "LS";

		public const string LevelWon = "LW";

		public const string LevelLost = "LL";

		public const string LevelResume = "LR";

		public const string LevelQuit = "LQ";

		public const string ApplicationQuit = "AQ";

		public const string LevelTimerStart = "TS";

		public const string SlotUnlocked = "US";

		public const string BasketUnlocked = "UB";

		public const string BasketFilled = "FB";

		public const string FillAdWatched = "AF";

		public const string BasketAdWatched = "AB";

		public const string TrayAdWatched = "AT";

		public const string MagnifierClicked = "BMC";

		public const string MagicHandClicked = "BHC";

		public const string MagicWandClicked = "BWC";

		public const string MagnifierUsed = "BMU";

		public const string MagicHandUsed = "BHU";

		public const string MagicWandUsed = "BWU";

		public const string MagicHandCancelled = "BHX";

		public const string MagnifierBought = "BMB";

		public const string MagicHandBought = "BHB";

		public const string MagicWandBought = "BWB";

		public const string MagnifierAdBought = "ABMB";

		public const string MagicHandAdBought = "ABHB";

		public const string MagicWandAdBought = "ABWB";

		public const string GamePausedBooster = "GPB";

		public static string InGameAdWatched(InGameAdType adType)
		{
			return null;
		}
	}
}
