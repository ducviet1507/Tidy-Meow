using System.Collections.Generic;
using UnityEngine;

namespace TidyRoom.Core.Native
{
	public static class FrameRateHelper
	{
		private const string LogTag = "[FrameRateHelper]";

		public const int DefaultFrameRate = 60;

		private const int MinFrameRate = 30;

		private const int MaxFrameRate = 120;

		private static int _requestedFrameRate;

		private static int _loggedFrameRate;

		public static void ApplyAtStartup()
		{
		}

		public static void Apply(int frameRate)
		{
		}

		public static void Reapply()
		{
		}

		private static void ApplyAndroid(int requestedFrameRate)
		{
		}

		private static (int, int) PickMode(List<(int Id, int RefreshRate)> modes, int frameRate)
		{
			return default((int, int));
		}

		private static void RequestDisplayMode(AndroidJavaObject activity, int modeId)
		{
		}

		private static void SetTargetFrameRate(int frameRate, string reason)
		{
		}
	}
}
