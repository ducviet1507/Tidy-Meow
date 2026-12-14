using System;
using System.Collections.Generic;

namespace TidyRoom.Core.UI.Utils.ProfanityFilter
{
	[Serializable]
	public class LanguageFilter
	{
		public List<string> justWord;

		public List<string> wholeSentence;

		public List<string> regex;

		public List<string> whitelist;
	}
}
