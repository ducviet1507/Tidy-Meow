using System;
using System.Collections.Generic;

namespace TidyRoom.Core.UI.Utils.ProfanityFilter
{
	[Serializable]
	public class ProfanityFilterConfig
	{
		public bool freeChat;

		public Dictionary<string, LanguageFilter> filters;
	}
}
