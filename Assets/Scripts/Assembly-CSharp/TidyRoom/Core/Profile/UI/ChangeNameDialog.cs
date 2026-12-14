using System;
using TMPro;
using TidyRoom.Core.UI;
using TidyRoom.Core.UI.Common;
using UnityEngine;

namespace TidyRoom.Core.Profile.UI
{
	public class ChangeNameDialog : BaseDialog
	{
		[Header("Change Name References")]
		[SerializeField]
		private TextMeshPro bodyText;

		[SerializeField]
		private Canvas inputCanvas;

		[SerializeField]
		private TMP_InputField inputField;

		[Header("Buttons")]
		[SerializeField]
		private CustomButton closeButton;

		[SerializeField]
		private CustomButton continueButton;

		[SerializeField]
		private CustomButton buyButton;

		[Header("Paid Variant")]
		[SerializeField]
		private TextMeshPro costText;

		private ProfileManager _profileManager;

		private ProfileManager ProfileManager => null;

		protected override void Awake()
		{
		}

		public void Initialize()
		{
		}

		public override void Show(bool isInstant = false, Action onClose = null)
		{
		}

		public override void Close()
		{
		}

		public void OnConfirmClicked()
		{
		}

		private void ShowFloatingText(string message)
		{
		}
	}
}
