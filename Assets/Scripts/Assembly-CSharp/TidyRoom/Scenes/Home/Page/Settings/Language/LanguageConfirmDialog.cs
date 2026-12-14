using System;
using TMPro;
using TidyRoom.Core.UI;
using TidyRoom.Core.UI.Common;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Page.Settings.Language
{
	public class LanguageConfirmDialog : BaseDialog
	{
		private const string DescriptionTerm = "LANGUAGE_CHANGE_CONFIRM";

		[SerializeField]
		private TextMeshPro descriptionText;

		[SerializeField]
		private CustomButton yesButton;

		[SerializeField]
		private CustomButton noButton;

		[SerializeField]
		private CustomButton closeButton;

		private Action _onYes;

		private bool _confirmed;

		protected override void Awake()
		{
		}

		public void Initialize(string languageName, string code, string nativeName, Action onYes)
		{
		}

		private void SetRightToLeftText(string nativeName)
		{
		}

		private static string NoBreak(string name)
		{
			return null;
		}

		private void OnYesClicked()
		{
		}

		public override void Close()
		{
		}
	}
}
