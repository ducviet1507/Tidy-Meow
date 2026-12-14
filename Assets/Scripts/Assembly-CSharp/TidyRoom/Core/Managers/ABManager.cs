using System.Collections.Generic;
using TidyRoom.Analytics;
using TidyRoom.Core.Units;

namespace TidyRoom.Core.Managers
{
	public class ABManager : IManagerUnit
	{
		private RemoteConfigManager _remoteConfigManager;

		private SaveManager _saveManager;

		private AnalyticsManager _analyticsManager;

		public int Id => 0;

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		public List<ABTestData> ProcessABs(IDictionary<string, string> abTests)
		{
			return null;
		}

		private bool TryJoinABTest(string abName, string abGroup)
		{
			return false;
		}

		public void LogABEnter()
		{
		}
	}
}
