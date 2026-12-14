using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace TidyRoom.Scenes.Level.MidLevelAd
{
	public class MidLevelAdFullScreenView : MonoBehaviour
	{
		private const string LogTag = "[MidLevelAdFullScreenView]";

		private const string TitleTerm = "MID_LEVEL_AD_BREAK";

		[Header("Parts")]
		[SerializeField]
		private SortingGroup _sortingGroup;

		[Tooltip("A one unit white square, scaled to cover the screen.")]
		[SerializeField]
		private SpriteRenderer _dim;

		[Tooltip("On the dim, in front of the HUD, so HUD buttons don't take taps while it shows.")]
		[SerializeField]
		private BoxCollider _dimCollider;

		[Tooltip("Pops in and out: the frame, ring, disc, number and title.")]
		[SerializeField]
		private Transform _panel;

		[Tooltip("Drawn with a RadialFillSprite material, centred on the panel.")]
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

		[Tooltip("One line above the ring. A longer translation gets a smaller font to fit the rect.")]
		[SerializeField]
		private TMP_Text _titleText;

		[SerializeField]
		private TMP_Text _titleShadow;

		[Header("Look")]
		[SerializeField]
		private Color _dimColor;

		[Tooltip("How much of the ring each cap covers, in degrees.")]
		[SerializeField]
		private float _capDegrees;

		[Tooltip("The shortest arc, in degrees.")]
		[SerializeField]
		private float _minArcDegrees;

		[Header("Placement")]
		[Tooltip("In the HUD's sorting layer: above the HUD, its toasts and the tutorial hand (550), below every dialog (Dialog layer).")]
		[SerializeField]
		private int _sortingOrder;

		[Tooltip("How far in front of the HUD along the UI camera's view, so the dim's collider takes the HUD buttons' taps.")]
		[SerializeField]
		private float _inFrontOfHud;

		[Tooltip("The panel's centre above the screen's centre.")]
		[SerializeField]
		private float _panelHeight;

		[Tooltip("How much the dim reaches past the screen's edges.")]
		[SerializeField]
		private float _dimMargin;

		[Header("Motion")]
		[SerializeField]
		private float _fadeInDuration;

		[SerializeField]
		private float _popInDuration;

		[SerializeField]
		private Ease _popInEase;

		[Tooltip("The number's punch when it changes.")]
		[SerializeField]
		private float _punchScale;

		[SerializeField]
		private float _punchDuration;

		[SerializeField]
		private float _fadeOutDuration;

		[SerializeField]
		private Ease _popOutEase;

		[Header("Editing")]
		[Tooltip("The ring the prefab shows while editing. Not used in play.")]
		[Range(0f, 1f)]
		[SerializeField]
		private float _previewProgress;

		[SerializeField]
		private int _previewNumber;

		private MaterialPropertyBlock _block;

		private float _titleFontSize;

		private Vector3 _panelScale;

		private Vector3 _numberScale;

		private int _shownNumber;

		public SortingGroup SortingGroup => null;

		public int SortingOrder => 0;

		public float InFrontOfHud => 0f;

		private void Awake()
		{
		}

		public Sequence Play(int seconds, Vector3 screenCenter, Vector2 screenSize, TweenCallback onZero)
		{
			return null;
		}

		public Sequence Hide()
		{
			return null;
		}

		private void SetCountdown(float remaining, int total, bool isPunched)
		{
		}

		private void SetTitle()
		{
		}

		private void SetFill(float progress)
		{
		}
	}
}
