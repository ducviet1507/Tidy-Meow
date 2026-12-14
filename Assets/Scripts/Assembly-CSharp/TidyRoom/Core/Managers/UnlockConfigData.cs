using System;
using System.Collections.Generic;

namespace TidyRoom.Core.Managers
{
	[Serializable]
	public class UnlockConfigData
	{
		public int InitialCount;

		public List<UnlockStepConfig> Unlocks;

		public static UnlockConfigData Parse(string key, string json, string fallbackJson)
		{
			return null;
		}

		private void Validate(string key)
		{
		}
	}
}
