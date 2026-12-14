using System;
using TMPro;
using TidyRoom.Core.UI;
using TidyRoom.Core.UI.Common;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Page.Settings.DeleteAccount
{
	public class DeleteAccountConfirmDialog : BaseDialog
	{
		[Serializable]
		private class DeleteButtonLook
		{
			public Sprite Top;

			public Sprite Background;

			public Sprite Frame;

			[Tooltip("Outline and underlay colors of the label (a Bango Pro SDF preset).")]
			public Material LabelMaterial;

			[Tooltip("Face color of the label, multiplied with the material's face color.")]
			public Color LabelColor;
		}

		[Tooltip("The word to type. Shown and checked as is in every language (trimmed, case-insensitive).")]
		[SerializeField]
		private string confirmationWord;

		[SerializeField]
		private TextMeshPro bodyText;

		[SerializeField]
		private Canvas inputCanvas;

		[SerializeField]
		private TMP_InputField inputField;

		[SerializeField]
		private TMP_Text placeholderText;

		[Header("Buttons")]
		[SerializeField]
		private CustomButton closeButton;

		[SerializeField]
		private CustomButton cancelButton;

		[SerializeField]
		private CustomButton deleteButton;

		[Header("Delete button looks")]
		[SerializeField]
		private SpriteRenderer[] deleteButtonTops;

		[SerializeField]
		private SpriteRenderer[] deleteButtonBackgrounds;

		[SerializeField]
		private SpriteRenderer[] deleteButtonFrames;

		[SerializeField]
		private TextMeshPro deleteButtonLabel;

		[Tooltip("While the typed text is not the confirmation word.")]
		[SerializeField]
		private DeleteButtonLook untypedLook;

		[Tooltip("Once the typed text is the confirmation word.")]
		[SerializeField]
		private DeleteButtonLook typedLook;

		private Action _onConfirmed;

		private bool IsConfirmationTyped => false;

		protected override void Awake()
		{
		}

		public void Initialize(Action onConfirmed)
		{
		}

		public override void Show(bool isInstant = false, Action onClose = null)
		{
		}

		public override void Close()
		{
		}

		private void UpdateDeleteButtonLook()
		{
		}

		private static void SetSprite(SpriteRenderer[] renderers, Sprite sprite)
		{
		}

		private void OnDeleteClicked()
		{
		}
	}
}
