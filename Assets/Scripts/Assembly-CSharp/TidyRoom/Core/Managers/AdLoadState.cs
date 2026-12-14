namespace TidyRoom.Core.Managers
{
	public enum AdLoadState
	{
		Idle = 0,
		Loading = 1,
		RetryScheduled = 2,
		Stopped = 3,
		DeferredOffline = 4,
		InvalidAdUnit = 5
	}
}
