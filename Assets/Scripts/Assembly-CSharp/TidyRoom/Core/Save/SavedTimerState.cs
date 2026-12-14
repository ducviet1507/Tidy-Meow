using System;

namespace TidyRoom.Core.Save
{
	[Serializable]
	public class SavedTimerState
	{
		public float TimeLeft;

		public float MaxTime;

		public float PlayTime;

		public float FreezeTimer;

		public bool IsStarted;
	}
}
