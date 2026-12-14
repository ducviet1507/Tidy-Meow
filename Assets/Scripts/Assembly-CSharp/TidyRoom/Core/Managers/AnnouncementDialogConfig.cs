using System;
using System.Collections.Generic;

namespace TidyRoom.Core.Managers
{
	[Serializable]
	public class AnnouncementDialogConfig
	{
		public int Needed;

		public int ShowCount;

		public bool CloseButtonEnabled;

		public string ButtonAction;

		public bool WideButton;

		public Dictionary<string, string> Title;

		public Dictionary<string, string> Description;

		public Dictionary<string, string> ButtonText;

		public string IosUrl;

		public string AndroidUrl;

		public bool SupportButtonEnabled;

		public static AnnouncementDialogConfig Parse(string json)
		{
			return null;
		}
	}
}
