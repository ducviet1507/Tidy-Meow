using System;
using System.Collections.Generic;

namespace TidyRoom.Core.Managers
{
	[Serializable]
	public class HintConfigData
	{
		private const string LogTag = "[HintConfigData]";

		private const int MinDelay = 1;

		private static readonly int[] DefaultDelays;

		public List<int> Delays;

		public int MaxUses;

		public int GetDelay(int useCount)
		{
			return 0;
		}

		public static HintConfigData Parse(string json)
		{
			return null;
		}

		private void Validate()
		{
		}
	}
}
