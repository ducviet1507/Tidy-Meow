using TidyRoom.Core.UI.Common;
using UnityEngine;

namespace TidyRoom.SocialSignIn.UI
{
	public class SocialSignInSuccessDialog : SocialSignInCommonDialog
	{
		[SerializeField]
		private CustomButton continueButton;

		protected override string LocalizationKey => null;

		protected override void Awake()
		{
		}
	}
}
