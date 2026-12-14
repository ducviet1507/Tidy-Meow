using System;
using TidyRoom.Scenes.Level.Data;

namespace TidyRoom.Core.Save
{
	[Serializable]
	public class SavedLevelData
	{
		public long TimestampID;

		public string AppVersion;

		public LevelData Level;

		public bool IsLeagueLevel;

		public int? LoopCount;

		public int FlipMask;

		public float CoverOwn;
	}
}
