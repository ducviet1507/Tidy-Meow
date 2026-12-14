using TidyRoom.Core.UI.Common;
using UnityEngine;

namespace TidyRoom.SocialSignIn.UI
{
	public class SocialSignOutFailedDialog : SocialSignInCommonDialog
	{
		[SerializeField]
		private CustomButton tryAgainButton;

		private bool _retryOnClose;

		protected override string LocalizationKey => null;

		protected override void Awake()
		{
		}

		private void OnTryAgainClicked()
		{
		}

		public override void Close()
		{
		}
	}
}
