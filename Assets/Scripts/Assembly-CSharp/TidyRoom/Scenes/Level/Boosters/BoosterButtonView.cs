using DG.Tweening;
using TMPro;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.UI.Common;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Boosters
{
	public class BoosterButtonView : MonoBehaviour
	{
		private enum Badge
		{
			Count = 0,
			Add = 1,
			Free = 2
		}

		private const string LogTag = "[BoosterButtonView]";

		private const float FreeLayoutWidth = 10f;

		[SerializeField]
		private BoosterType boosterType;

		[SerializeField]
		private CustomButton button;

		[SerializeField]
		private Collider tapCollider;

		[Tooltip("The booster's small icon on the button, the same sprite the rewards, the shop and the stickers show.")]
		[SerializeField]
		private SpriteRenderer icon;

		[Tooltip("The booster's big picture in its buy dialog only (Cafer, 1.1): Dilara's Magnifier and Magic Hand, the Krea 2x Magic Wand. Everywhere else shows the small icon (the button's). Same visible size as the button's icon.")]
		[SerializeField]
		private Sprite buyDialogIcon;

		[Tooltip("The shimmer behind the lit button: a soft glow with sparkles (ported from Slinky Out).")]
		[SerializeField]
		private GameObject glow;

		[Tooltip("The glow's visible width as a multiple of the button's width; the glow and its sparkles are scaled to it when the level loads.")]
		[SerializeField]
		private float glowWidth;

		[Tooltip("The share of the glow sprite's width that shows (alpha 10/255 and up): 164 of BoosterArmedGlow's 256 pixels.")]
		[SerializeField]
		private float glowVisibleShare;

		[Tooltip("Seconds the glow takes to fade out when the button settles back; its sparkles stop coming and finish their lives meanwhile.")]
		[SerializeField]
		private float glowFadeOutDuration;

		[SerializeField]
		private GameObject countBadge;

		[SerializeField]
		private TextMeshPro countText;

		[Tooltip("The orange base under the count (sliced halves): a circle for one digit, a pill as wide as the digits plus the padding for more.")]
		[SerializeField]
		private MirroredSprite countBase;

		[Tooltip("Room between the drawn digits and the ends of their base, in badge units.")]
		[SerializeField]
		private float countPadding;

		[SerializeField]
		private GameObject addBadge;

		[SerializeField]
		private GameObject freeBadge;

		[SerializeField]
		private TextMeshPro freeText;

		[Tooltip("Room between the drawn word and the edges of the widest word, in body units: x on the left and right.")]
		[SerializeField]
		private Vector2 freePadding;

		[Tooltip("The widest the word gets, in body units; a longer word gets a smaller font to fit.")]
		[SerializeField]
		private float freeMaxWidth;

		[Header("Button")]
		[Tooltip("Moves the whole button in and out at the level's start (and out when the room is cleared); its rest position is zero. The root stays docked in its corner.")]
		[SerializeField]
		private Transform slide;

		[Tooltip("The middle of the button: where effects start and the tutorial hand points.")]
		[SerializeField]
		private Transform pointTarget;

		[Tooltip("The white disc's left half: effects start out behind it, and the glow is sized to the disc.")]
		[SerializeField]
		private SpriteRenderer fill;

		[Tooltip("The white disc (both halves), hidden while the booster is armed.")]
		[SerializeField]
		private GameObject normalDisc;

		[Tooltip("The yellow disc shown instead of the white one while the booster is armed.")]
		[SerializeField]
		private GameObject armedDisc;

		[Tooltip("The screen direction the button comes in from at the level's start (down: from below the screen).")]
		[SerializeField]
		private Vector2 outsideDirection;

		[Tooltip("What grows and shakes for a booster hint (BoosterHintView): the booster's icon picture only, turning around its own centre; the frame, the badges and the glow stay still (Cafer, 1.1). Its rest scale and rotation are the ones it has in the prefab.")]
		[SerializeField]
		private Transform hintShake;

		private LevelBoosterManager _boosterManager;

		private LevelManager _levelManager;

		private bool _hasEntered;

		private bool _isLit;

		private SpriteRenderer _glowSprite;

		private Color _glowColor;

		private ParticleSystem[] _glowParticles;

		private Tween _glowFade;

		private float _freeFontSize;

		private Sequence _hintShake;

		private Vector3 _hintRestScale;

		private Quaternion _hintRestRotation;

		public BoosterType BoosterType => default(BoosterType);

		public CustomButton Button => null;

		public Sprite BuyDialogIcon => null;

		public SpriteRenderer Fill => null;

		public Transform PointTarget => null;

		public bool IsShown => false;

		public bool CanHint => false;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void HideForEntrance()
		{
		}

		public Tween PlayEntrance(float distance, float duration, float overshoot)
		{
			return null;
		}

		private void OnClick()
		{
		}

		public void PlayHintShake(float growScale, float angle, int wiggles, float duration, float growShare)
		{
		}

		public void StopHintShake()
		{
		}

		private void Refresh()
		{
		}

		private void FitCountBaseIfShown()
		{
		}

		private void ApplyVisible()
		{
		}

		private void FitFreeBaseIfShown()
		{
		}

		private void FitFreeBase()
		{
		}

		private Bounds MeasureFree()
		{
			return default(Bounds);
		}

		private void SetBadge(Badge badge)
		{
		}

		private void OnLitChanged(BoosterType? _)
		{
		}

		private void SetDisc(bool isArmed)
		{
		}

		private void SetGlow(bool isOn)
		{
		}

		private void FitGlow()
		{
		}
	}
}
