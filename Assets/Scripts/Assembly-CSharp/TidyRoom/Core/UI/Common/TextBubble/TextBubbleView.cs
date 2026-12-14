using System;
using System.Runtime.CompilerServices;
using TMPro;
using TidyRoom.Core.Utils.Text;
using UnityEngine;

namespace TidyRoom.Core.UI.Common.TextBubble
{
	public class TextBubbleView : MonoBehaviour
	{
		[SerializeField]
		private TextMeshPro tutorialText;

		[SerializeField]
		private SpriteRenderer[] background;

		[SerializeField]
		private GameObject continueButton;

		[SerializeField]
		private TypeWriterAnimator typeWriterAnimator;

		private bool _closeOnClick;

		private bool _isActive;

		private float _width;

		private float _height;

		private string _text;

		private const float ResolutionScale = 1.5f;

		public event Action OnClick
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void OnContinueClicked()
		{
		}

		public void SetContinueButtonActive(bool isActive)
		{
		}

		public void SetCloseOnClick(bool isCloseOnClick)
		{
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}

		public void SetText(string text)
		{
		}

		public void Show(float delay = 0f, float typeDelay = 0.02f)
		{
		}

		public void Hide()
		{
		}

		public void SetSize(float width, float height)
		{
		}
	}
}
