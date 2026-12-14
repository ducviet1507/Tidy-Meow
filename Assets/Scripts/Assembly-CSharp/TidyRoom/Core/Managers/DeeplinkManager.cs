using System.Collections.Generic;
using TidyRoom.Core.Units;

namespace TidyRoom.Core.Managers
{
	public class DeeplinkManager : IManagerUnit
	{
		private const string LogTag = "[DeeplinkManager]";

		private const string DeeplinkScheme = "tidyroom://";

		private string _pendingUrl;

		private bool _isAppStarted;

		public int Id => 0;

		public bool HasPendingDeeplink => false;

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		public void ConsumePendingDeeplink()
		{
		}

		private void OnDeepLinkActivated(string url)
		{
		}

		private void HandleDeeplink(string url)
		{
		}

		private void HandleParameters(Dictionary<string, string> parameters, string url)
		{
		}

		private static Dictionary<string, string> ParseQueryString(string queryString)
		{
			return null;
		}
	}
}
