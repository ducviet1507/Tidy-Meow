using System;

namespace TidyRoom.Core.Managers
{
	[Serializable]
	public class AdNotReadyConfigData
	{
		private const string LogTag = "[AdNotReadyConfigData]";

		public bool ReasonMessages;

		public bool OfflineShow;

		public static AdNotReadyConfigData Parse(string json)
		{
			return null;
		}
	}
}
