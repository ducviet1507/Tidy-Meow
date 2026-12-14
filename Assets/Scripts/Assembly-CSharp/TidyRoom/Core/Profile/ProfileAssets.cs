using TidyRoom.Core.Profile.UI;
using UnityEngine;

namespace TidyRoom.Core.Profile
{
	[CreateAssetMenu(fileName = "ProfileAssets", menuName = "TidyRoom/Profile/ProfileAssets")]
	public class ProfileAssets : ScriptableObject
	{
		public ProfileAvatarCollection AvatarCollection;

		public ProfileAvatarButton AvatarButtonPrefab;

		public EditProfileDialog EditProfileDialog;

		public ChangeNameDialog ChangeNameDialog;

		public ProfileAreYouSureDialog AreYouSureDialog;

		public ProfileNameChangeSuccessDialog NameChangeSuccessDialog;
	}
}
