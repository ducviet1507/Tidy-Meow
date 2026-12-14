using System;
using Proto.TidyRoom.Backend;

namespace TidyRoom.Core.Managers
{
	[Serializable]
	public class FtueRewardConfig
	{
		public int Level;

		public EventReward[] Reward;
	}
}
