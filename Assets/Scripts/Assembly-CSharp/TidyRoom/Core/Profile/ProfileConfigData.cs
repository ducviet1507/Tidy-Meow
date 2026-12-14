using System;
using System.Reflection;

namespace TidyRoom.Core.Profile
{
	[Serializable]
	[Obfuscation(Exclude = true)]
	public class ProfileConfigData
	{
		public int TutorialLevel;

		public int NameMinLength;

		public int NameMaxLength;

		public int[] NameChangeCosts;
	}
}
