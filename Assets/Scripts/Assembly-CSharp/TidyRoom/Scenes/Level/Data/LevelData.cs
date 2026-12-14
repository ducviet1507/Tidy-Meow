using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace TidyRoom.Scenes.Level.Data
{
	[Serializable]
	public class LevelData
	{
		public string LevelName;

		public int LevelNumber;

		public int Index;

		public string Source;

		public int Version;

		public float TimeLimit;

		public bool IsDebug;

		public LevelDifficulty Difficulty;

		public string Title;

		public string Background;

		public float PlayAreaWidth;

		public List<LevelOrderData> Orders;

		public List<RoomItemData> Items;

		[JsonIgnore]
		public bool IsLeagueLevel;

		[JsonIgnore]
		public int? LoopCount;

		[JsonIgnore]
		public int FlipMask;

		[JsonIgnore]
		public float CoverOwn;

		private const float DefaultTimeLimit = 120f;

		[JsonProperty("Name")]
		private string LegacyName
		{
			set
			{
			}
		}

		public int TotalOrderCount => 0;

		public static float GeneratedTimeLimit(int orderCount)
		{
			return 0f;
		}

		public void Init()
		{
		}
	}
}
