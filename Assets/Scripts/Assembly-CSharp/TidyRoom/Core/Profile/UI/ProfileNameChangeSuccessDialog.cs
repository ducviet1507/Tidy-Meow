using TMPro;
using TidyRoom.Core.UI;
using TidyRoom.Core.UI.Common;
using UnityEngine;

namespace TidyRoom.Core.Profile.UI
{
	public class ProfileNameChangeSuccessDialog : BaseDialog
	{
		[SerializeField]
		private TextMeshPro messageText;

		[SerializeField]
		private CustomButton closeButton;

		[SerializeField]
		private CustomButton confirmButton;

		protected override void Awake()
		{
		}

		public void Initialize(string message)
		{
		}

		public override void Close()
		{
		}
	}
}
