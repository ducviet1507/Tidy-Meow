using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace TidyRoom.Scenes.Level.Feedback
{
	public class ProgressBadgeView : MonoBehaviour
	{
		private const string LogTag = "[ProgressBadgeView]";

		private const float HiddenGap = 0.1f;

		private const string PercentTerm = "LEVEL_FEEDBACK_BADGE_PERCENT";

		private const string CaptionTerm = "LEVEL_FEEDBACK_BADGE_CAPTION";

		private const string PreviewLanguage = "English";

		[Header("Parts")]
		[SerializeField]
		private SortingGroup _sortingGroup;

		[Tooltip("Sliced: its right end sets how far the badge comes in, its left end where it waits.")]
		[SerializeField]
		private SpriteRenderer _frame;

		[Tooltip("Drawn with a RadialFillSprite material, centred on the root. Its sprite must be its own texture or packed as a rectangle.")]
		[SerializeField]
		private SpriteRenderer _fill;

		[Tooltip("Turns about the ring's centre to the fill's end. Its child, the cap, sits on the ring's band just past 12 o'clock.")]
		[SerializeField]
		private Transform _capPivot;

		[SerializeField]
		private SpriteRenderer _cap;

		[Tooltip("Turns about the ring's centre to the fill's start. Its child, the start cap, sits on the ring's band just before 12 o'clock, rounded the other way.")]
		[SerializeField]
		private Transform _startCapPivot;

		[SerializeField]
		private SpriteRenderer _startCap;

		[SerializeField]
		private TMP_Text _percentText;

		[Tooltip("A child of the percentage: the same text behind it in the shadow material, a little lower, for its thick dark edge and drop shadow.")]
		[SerializeField]
		private TMP_Text _percentShadow;

		[Tooltip("A child of the percentage: the same text behind its shadow in the glow material, a soft light blue below the dark edge.")]
		[SerializeField]
		private TMP_Text _percentGlow;

		[Tooltip("One line, centred on the ring's height. A longer translation gets a smaller font to fit the rect.")]
		[SerializeField]
		private TMP_Text _captionText;

		[Tooltip("A child of the caption, like the percentage's shadow. The caption has no glow.")]
		[SerializeField]
		private TMP_Text _captionShadow;

		[Tooltip("Where the milestone's stars and flash go off.")]
		[SerializeField]
		private Transform _fxAnchor;

		[Header("Look")]
		[Tooltip("How much of the ring each cap covers, in degrees: the fill starts this far past its start and stops this short of the progress.")]
		[SerializeField]
		private float _capDegrees;

		[Tooltip("The shortest arc, in degrees: below it the caps overlap so much that the flat end of one shows past the rounded end of the other, so a smaller progress shows this arc, fading in.")]
		[SerializeField]
		private float _minArcDegrees;

		[Header("Placement")]
		[Tooltip("From the bottom of the tray down to the ring's centre.")]
		[SerializeField]
		private float _trayGap;

		[Tooltip("How much of the frame's right end stays off screen while it shows.")]
		[SerializeField]
		private float _offscreenOverlap;

		[Header("Motion")]
		[SerializeField]
		private float _slideInDuration;

		[SerializeField]
		private Ease _slideInEase;

		[SerializeField]
		private float _fillDuration;

		[SerializeField]
		private Ease _fillEase;

		[Tooltip("The percentage's punch when the fill reaches the milestone.")]
		[SerializeField]
		private float _punchScale;

		[SerializeField]
		private float _punchDuration;

		[SerializeField]
		private float _holdTime;

		[SerializeField]
		private float _slideOutDuration;

		[SerializeField]
		private Ease _slideOutEase;

		[Header("Editing")]
		[Tooltip("The progress the prefab shows while editing. Not used in play.")]
		[Range(0f, 1f)]
		[SerializeField]
		private float _previewProgress;

		private MaterialPropertyBlock _block;

		private float _captionFontSize;

		private Vector3 _percentScale;

		public SortingGroup SortingGroup => null;

		public Transform FxAnchor => null;

		private void Awake()
		{
		}

		public void SetProgress(float progress)
		{
		}

		private void SetCaption()
		{
		}

		private static void SetText(TMP_Text text, TMP_Text shadow, TMP_Text glow, string value)
		{
		}

		private static void SetText(TMP_Text text, string value)
		{
		}

		private void FitCaption()
		{
		}

		public Sequence Play(float from, float to, float screenRightEdge, float boardTop, TweenCallback onMilestone)
		{
			return null;
		}

		private void SetFill(float progress)
		{
		}
	}
}
