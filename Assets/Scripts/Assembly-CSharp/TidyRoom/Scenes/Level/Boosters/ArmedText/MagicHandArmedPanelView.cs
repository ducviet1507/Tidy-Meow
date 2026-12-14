using DG.Tweening;
using TMPro;
using TidyRoom.Core.Utils.Fade;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Boosters.ArmedText
{
	public class MagicHandArmedPanelView : MonoBehaviour
	{
		private const string TextLocalization = "{0}_TARGET_DESCRIPTION";

		[Header("Place")]
		[Tooltip("From the middle of the screen at the tray's height (RoomHudView.Tray) to the panel's middle, in world units.")]
		[SerializeField]
		private Vector2 offset;

		[Header("Text")]
		[Tooltip("The sentence (I2 <booster>_TARGET_DESCRIPTION).")]
		[SerializeField]
		private TextMeshPro subtitleText;

		[Header("Show and hide")]
		[SerializeField]
		private FadeComponent fade;

		[Tooltip("Scaled from popFromScale to 1 as the panel shows.")]
		[SerializeField]
		private Transform pop;

		[SerializeField]
		private float showDuration;

		[SerializeField]
		private float popFromScale;

		[SerializeField]
		private Ease popEase;

		[SerializeField]
		private float hideDuration;

		private MagicHandArmedPanelPart[] _parts;

		private Tween _pop;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void Show()
		{
		}

		public void Hide()
		{
		}

		private void Place()
		{
		}
	}
}
