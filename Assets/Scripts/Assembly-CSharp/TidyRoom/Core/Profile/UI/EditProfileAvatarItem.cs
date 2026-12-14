using System;
using TidyRoom.Core.UI.Common;
using UnityEngine;

namespace TidyRoom.Core.Profile.UI
{
	public class EditProfileAvatarItem : MonoBehaviour
	{
		[SerializeField]
		private CustomButton button;

		[SerializeField]
		private SpriteRenderer avatarRenderer;

		[SerializeField]
		private GameObject frame;

		[SerializeField]
		private GameObject selectedHighlight;

		private string _avatarKey;

		private Action<string> _onClicked;

		public void Setup(string avatarKey, Sprite sprite, Action<string> onClicked)
		{
		}

		public void SetSelected(bool isSelected)
		{
		}

		private void OnButtonClicked()
		{
		}
	}
}
