using System;
using System.Collections.Generic;
using Proto.TidyRoom.Backend;

namespace TidyRoom.LiveOps
{
	[Serializable]
	public class LiveOpsDataModel
	{
		public Dictionary<LiveOpsType, long> ActiveLiveOps;

		public void SetId(LiveOpsType type, long id)
		{
		}
	}
}
