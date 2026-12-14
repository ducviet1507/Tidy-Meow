using TMPro;
using TidyRoom.Core.UI.Common;
using UnityEngine;

namespace TidyRoom.SocialSignIn.UI
{
	public class SocialSignOutAreYouSureDialog : SocialSignInCommonDialog
	{
		[Tooltip("Description alone, centred in the frame.")]
		[SerializeField]
		private GameObject defaultRoot;

		[Tooltip("Description moved up, with the disclaimer below it.")]
		[SerializeField]
		private GameObject withDisclaimerRoot;

		[SerializeField]
		private TextMeshPro disclaimerDescriptionText;

		[SerializeField]
		private TextMeshPro disclaimerText;

		[SerializeField]
		private CustomButton yesButton;

		[SerializeField]
		private CustomButton noButton;

		protected override string LocalizationKey => null;

		protected override void Awake()
		{
		}

		public void Initialize(SocialSignInType type, bool isLastProvider)
		{
		}

		private void OnYesClicked()
		{
		}
	}
}
