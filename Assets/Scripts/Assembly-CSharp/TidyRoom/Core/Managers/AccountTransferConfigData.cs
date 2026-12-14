using System;
using System.Collections.Generic;

namespace TidyRoom.Core.Managers
{
	[Serializable]
	public class AccountTransferConfigData
	{
		private const string LogTag = "[AccountTransferConfigData]";

		public bool MigratedScreenEnabled;

		public bool SendLevelAfterLogin;

		public List<string> TidyHomeCertSha256;

		public int CodeReuseMinutes;

		public static AccountTransferConfigData Parse(string json)
		{
			return null;
		}
	}
}
