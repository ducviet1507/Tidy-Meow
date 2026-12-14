using System;
using System.Reflection;

namespace TidyRoom.Core.Profile
{
	[Serializable]
	[Obfuscation(Exclude = true)]
	public class ProfileInfo
	{
		public string AvatarKey;

		public int NameChangeCount;
	}
}
