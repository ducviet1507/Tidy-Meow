using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace TidyRoom.Scenes.Level.MidLevelAd
{
	public class MidLevelAdBadgeView : MonoBehaviour
	{
		private const string LogTag = "[MidLevelAdBadgeView]";

		private const float HiddenGap = 0.1f;

		private const string CaptionTerm = "MID_LEVEL_AD_BREAK";

		[Header("Parts")]
		[SerializeField]
		private SortingGroup _sortingGroup;

		[Tooltip("Sliced and flipped, its pivot on the ring end: its width sets how far the badge comes in.")]
		[SerializeField]
		private SpriteRenderer _frame;

		[Tooltip("Drawn with a RadialFillSprite material, centred on the root.")]
		[SerializeField]
		private SpriteRenderer _fill;

		[SerializeField]
		private Transform _capPivot;

		[SerializeField]
		private SpriteRenderer _cap;

		[SerializeField]
		private Transform _startCapPivot;

		[SerializeField]
		private SpriteRenderer _startCap;

		[Tooltip("The seconds left.")]
		[SerializeField]
		private TMP_Text _numberText;

		[SerializeField]
		private TMP_Text _numberShadow;

		[SerializeField]
		private TMP_Text _numberGlow;

		[Tooltip("One word per line (\"Ad\" over \"Break\"), centred.")]
		[SerializeField]
		private TMP_Text _captionText;

		[SerializeField]
		private TMP_Text _captionShadow;

		[Tooltip("The panel's icon. Placed in the prefab; the layout doesn't move it.")]
		[SerializeField]
		private SpriteRenderer _adIcon;

		[Header("Look")]
		[Tooltip("How much of the ring each cap covers, in degrees.")]
		[SerializeField]
		private float _capDegrees;

		[Tooltip("The shortest arc, in degrees.")]
		[SerializeField]
		private float _minArcDegrees;

		[Header("Panel")]
		[Tooltip("From the ring's centre to the caption's right edge.")]
		[SerializeField]
		private float _ringClearance;

		[Tooltip("The caption's widest: a word wider than this gets a smaller font.")]
		[SerializeField]
		private Vector2 _captionMaxSize;

		[Tooltip("Between the panel's leftmost part (the caption or the icon) and the screen's left edge.")]
		[SerializeField]
		private float _edgeMargin;

		[Header("Placement")]
		[Tooltip("From the bottom of the tray down to the ring's centre.")]
		[SerializeField]
		private float _trayGap;

		[Tooltip("How much of the frame's left end stays off screen while it shows.")]
		[SerializeField]
		private float _offscreenOverlap;

		[Header("Motion")]
		[SerializeField]
		private float _slideInDuration;

		[SerializeField]
		private Ease _slideInEase;

		[Tooltip("The number's punch when it changes.")]
		[SerializeField]
		private float _punchScale;

		[SerializeField]
		private float _punchDuration;

		[SerializeField]
		private float _slideOutDuration;

		[SerializeField]
		private Ease _slideOutEase;

		[Header("Editing")]
		[Tooltip("The ring the prefab shows while editing. Not used in play.")]
		[Range(0f, 1f)]
		[SerializeField]
		private float _previewProgress;

		[SerializeField]
		private int _previewNumber;

		private MaterialPropertyBlock _block;

		private float _captionFontSize;

		private Vector3 _numberScale;

		private int _shownNumber;

		public SortingGroup SortingGroup => null;

		public int ShownNumber => 0;

		private void Awake()
		{
		}

		public void ShowZero()
		{
		}

		public Sequence Play(int seconds, float screenLeftEdge, float boardTop, TweenCallback onZero)
		{
			return null;
		}

		public Tween Hide(float screenLeftEdge)
		{
			return null;
		}

		private float HiddenX(float screenLeftEdge)
		{
			return 0f;
		}

		private void LayOutPanel()
		{
		}

		private void SetCountdown(float remaining, int total, bool isPunched)
		{
		}

		private void SetCaption()
		{
		}

		private void SetFill(float progress)
		{
		}
	}
}
