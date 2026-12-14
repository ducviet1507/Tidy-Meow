using System;

namespace TidyRoom.Core.Managers
{
	[Flags]
	public enum RemoteConfigApplyPoint
	{
		None = 0,
		Live = 1,
		NextLevelLoad = 2,
		NextSceneSwitch = 4,
		WhenNoAdShowing = 8
	}
}
