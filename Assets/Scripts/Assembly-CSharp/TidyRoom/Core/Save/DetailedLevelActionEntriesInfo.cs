using System;
using System.Collections.Generic;

namespace TidyRoom.Core.Save
{
	[Serializable]
	public struct DetailedLevelActionEntriesInfo
	{
		public string Name;

		public int RetryCount;

		public string AppVersion;

		public string Source;

		public long TimestampID;

		public int PowerUpStreak;

		public bool IsLeagueLevel;

		public int? LoopCount;

		public int? FlipMask;

		public int TimeInitial;

		public int TimeLeft;

		public int RemainingItemCount;

		public int MatchMadeInLevel;

		public int MoveMadeInLevel;

		public int ItemPlaceCount;

		public int EmptySpaceCount;

		public int LevelSeed;

		public int? LevelSubSeed;

		public List<int> EligibleLiveOpsList;

		public List<int> EligibleSpecialOfferList;

		public List<DetailedLevelActionEntry> DetailedLevelActionEntries;

		public static string Serialize(DetailedLevelActionEntriesInfo info)
		{
			return null;
		}

		public static DetailedLevelActionEntriesInfo Deserialize(string s)
		{
			return default(DetailedLevelActionEntriesInfo);
		}
	}
}
