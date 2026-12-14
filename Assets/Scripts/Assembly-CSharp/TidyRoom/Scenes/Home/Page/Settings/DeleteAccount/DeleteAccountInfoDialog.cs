using System;
using TMPro;
using TidyRoom.Core.UI;
using TidyRoom.Core.UI.Common;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Page.Settings.DeleteAccount
{
	public class DeleteAccountInfoDialog : BaseDialog
	{
		[Serializable]
		private class InfoRow
		{
			public Transform Icon;

			public TextMeshPro Text;

			public string Term;
		}

		[SerializeField]
		private InfoRow[] rows;

		[Header("Buttons")]
		[SerializeField]
		private CustomButton closeButton;

		[SerializeField]
		private CustomButton cancelButton;

		[SerializeField]
		private CustomButton deleteButton;

		private Action _onDelete;

		protected override void Awake()
		{
		}

		public void Initialize(Action onDelete)
		{
		}

		private void UseSmallestFontSize()
		{
		}

		private static void MirrorX(Transform target)
		{
		}

		public override void Close()
		{
		}

		private void OnDeleteClicked()
		{
		}
	}
}
