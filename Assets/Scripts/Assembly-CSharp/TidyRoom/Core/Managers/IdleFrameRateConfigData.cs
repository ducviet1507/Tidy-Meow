using System;

namespace TidyRoom.Core.Managers
{
	[Serializable]
	public class IdleFrameRateConfigData
	{
		private const string LogTag = "[IdleFrameRateConfigData]";

		private const float MinDelay = 0.5f;

		private const float MaxDelay = 60f;

		private const int MinFrameRate = 10;

		private const int MaxFrameRate = 60;

		public bool Enabled;

		public float Delay;

		public int FrameRate;

		private static float ClampDelay(float delay)
		{
			return 0f;
		}

		private static int ClampFrameRate(int frameRate)
		{
			return 0;
		}

		public static IdleFrameRateConfigData Parse(string json)
		{
			return null;
		}

		private void Validate()
		{
		}
	}
}
