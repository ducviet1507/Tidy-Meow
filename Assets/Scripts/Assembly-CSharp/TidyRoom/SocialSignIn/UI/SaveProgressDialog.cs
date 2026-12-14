using System;
using TidyRoom.Core.UI;
using TidyRoom.Core.UI.Common;
using UnityEngine;

namespace TidyRoom.SocialSignIn.UI
{
	public class SaveProgressDialog : BaseDialog
	{
		[SerializeField]
		private CustomButton closeButton;

		[Tooltip("Top to bottom. The first one's position is the top slot.")]
		[SerializeField]
		private SocialSignInButton[] buttons;

		[Header("Stacking")]
		[Tooltip("Distance between the centres of two stacked buttons.")]
		[SerializeField]
		private float buttonStep;

		[Tooltip("Panels that get one button step shorter, keeping their top edge, for each provider that isn't offered.")]
		[SerializeField]
		private SpriteRenderer[] shrinkingPanels;

		private SocialSignInManager _socialSignInManager;

		protected override void Awake()
		{
		}

		private void Stack()
		{
		}

		private static void ShortenKeepingTop(SpriteRenderer panel, float amount)
		{
		}

		public override void Show(bool isInstant = false, Action onClose = null)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void CloseIfSwitchedOff()
		{
		}
	}
}
