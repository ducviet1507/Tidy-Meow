using UnityEngine;

namespace TidyRoom.SocialSignIn.UI
{
	[CreateAssetMenu(fileName = "SocialSignInDialogAssets", menuName = "TidyRoom/SocialSignIn/Dialog Assets")]
	public class SocialSignInDialogAssets : ScriptableObject
	{
		public SaveProgressDialog SaveProgressDialog;

		public SocialSignInFailedDialog SocialSignInFailedDialog;

		public SocialSignInSuccessDialog SocialSignInSuccessDialog;

		public SocialSignOutAreYouSureDialog SocialSignOutAreYouSureDialog;

		public SocialSignOutDialog SocialSignOutDialog;

		public SocialSignOutFailedDialog SocialSignOutFailedDialog;
	}
}
