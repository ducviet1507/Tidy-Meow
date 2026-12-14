namespace TidyRoom.Core.Managers
{
	public enum AdNotReadyReason
	{
		Ready = 0,
		NoInternet = 1,
		BackendOffline = 2,
		Blocked = 3,
		NoFill = 4,
		LoadFailed = 5,
		Loading = 6,
		Showing = 7,
		InvalidUnit = 8,
		NotLoaded = 9
	}
}
