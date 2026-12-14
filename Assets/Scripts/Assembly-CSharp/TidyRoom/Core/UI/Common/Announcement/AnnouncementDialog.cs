using System;
using TMPro;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Utils.Text;
using UnityEngine;

namespace TidyRoom.Core.UI.Common.Announcement
{
	public class AnnouncementDialog : BaseDialog
	{
		[SerializeField]
		private TextMeshPro title;

		[SerializeField]
		private TextMeshProOnAnArc titleArc;

		[SerializeField]
		private TextMeshPro description;

		[SerializeField]
		private TextMeshPro buttonText;

		[SerializeField]
		private GameObject closeButton;

		[Header("Support button")]
		[SerializeField]
		private GameObject supportButton;

		[Tooltip("How much taller the background gets, downward, to fit the Support button. The dialog moves up by half of it so it stays centred.")]
		[SerializeField]
		private float supportExtraHeight;

		[Tooltip("The background's halves; sliced, pivot at the bottom edge.")]
		[SerializeField]
		private SpriteRenderer[] backgroundHalves;

		[Header("Wide main button")]
		[Tooltip("The main button's sliced halves (background, frame, base); pivot on the seam, so each half grows by half of the extra width.")]
		[SerializeField]
		private SpriteRenderer[] mainButtonHalves;

		[SerializeField]
		private BoxCollider mainButtonCollider;

		[Tooltip("How much wider the main button's art and collider get for a wide button.")]
		[SerializeField]
		private float wideButtonExtraWidth;

		[Tooltip("How much wider its text box gets: less than the art, so the auto-sized text keeps a margin to the button's edges. Font size settings and outline stay.")]
		[SerializeField]
		private float wideButtonTextExtraWidth;

		private AnnouncementDialogConfig _announcement;

		private float _defaultBackgroundHeight;

		private float _defaultBackgroundY;

		private Vector3 _defaultRootPosition;

		private float[] _defaultMainButtonHalfWidths;

		private Vector3 _defaultMainButtonColliderSize;

		private Vector2 _defaultButtonTextSize;

		public AnnouncementDialogConfig PinnedConfig { get; set; }

		protected override void Awake()
		{
		}

		public override void Show(bool isInstant = false, Action onClose = null)
		{
		}

		private void ShowWideButton(bool wide)
		{
		}

		private void ShowSupportButton(bool enabled)
		{
		}

		public override void Close()
		{
		}

		public void OnContinueClicked()
		{
		}

		public void OnSupportClicked()
		{
		}
	}
}
