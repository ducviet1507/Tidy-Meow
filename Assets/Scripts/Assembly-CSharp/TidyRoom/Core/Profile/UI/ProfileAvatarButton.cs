using System;
using System.Runtime.CompilerServices;
using TidyRoom.Core.UI.Common;
using UnityEngine;

namespace TidyRoom.Core.Profile.UI
{
	public class ProfileAvatarButton : CustomButton
	{
		[SerializeField]
		private SpriteRenderer avatarRenderer;

		private ProfileManager _profileManager;

		private ProfileManager ProfileManager => null;

		public event Action OnClicked
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		protected override void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void OnProfileButtonClicked()
		{
		}

		private void RefreshAvatar()
		{
		}
	}
}
