using System;
using TidyRoom.Core.Units;
using TidyRoom.Managers;

namespace TidyRoom.Core.Managers
{
	public class TimeManager : IManagerUnit, ITickingUnit
	{
		private enum TimeStatus
		{
			ClientTime = 0,
			BackendTime = 1
		}

		private const int MaximumAllowedTimeDifference = 30;

		private static TimeStatus _timeStatus;

		private static DateTime _receivedBackendNow;

		private static float _timeDelta;

		private AppManager _appManager;

		public int Id => 0;

		public void UpdateBackendTime(long backendTime)
		{
		}

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		private void OnApplicationFocusOut()
		{
		}

		public void ManualUpdate()
		{
		}

		private static void UpdateTimeStatus(DateTime backendNow)
		{
		}

		public static DateTime Now()
		{
			return default(DateTime);
		}

		public static long NowUnixMs()
		{
			return 0L;
		}

		public static bool IsBackendTimeReceived()
		{
			return false;
		}

		public static bool TryGetBackendNow(out DateTime backendNow)
		{
			backendNow = default(DateTime);
			return false;
		}
	}
}
