using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace TidyRoom.Core.Profile
{
	[CreateAssetMenu(fileName = "ProfileAvatarCollection", menuName = "TidyRoom/Profile/ProfileAvatarCollection")]
	public class ProfileAvatarCollection : ScriptableObject
	{
		[Serializable]
		[Obfuscation(Exclude = true)]
		public class AvatarEntry
		{
			public string Key;

			public Sprite Sprite;
		}

		[SerializeField]
		private List<AvatarEntry> avatars;

		public IReadOnlyList<AvatarEntry> Avatars => null;

		public Sprite GetSprite(string key)
		{
			return null;
		}

		public bool Contains(string key)
		{
			return false;
		}
	}
}
