using System;
using System.Collections.Generic;
using TidyRoom.Core.Inventory;

namespace TidyRoom.Core.Save
{
	[Serializable]
	public class SavedLevelProgress
	{
		public long TimestampID;

		public float TimeSpent;

		public bool HasRecordedLevelTimerStart;

		public List<int> RemovedItemIndices;

		public SavedTimerState Timer;

		public SavedRoundState Round;

		public List<int> MagnifierMarkIndices;

		public int? MagnifierMarkIndex;

		public DateTime? BoosterAttemptStart;

		public List<BoosterType> InfiniteBoostersUsed;

		public List<BoosterType> TutorialFreeBoostersUsed;

		public List<BoosterType> TutorialBoostersShown;

		public int HintUses;

		public int MidLevelGifts;
	}
}
