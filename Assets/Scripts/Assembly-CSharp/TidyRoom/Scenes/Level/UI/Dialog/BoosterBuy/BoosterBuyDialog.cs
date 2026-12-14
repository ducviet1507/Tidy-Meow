using System;
using TMPro;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI;
using TidyRoom.Core.UI.Common;
using TidyRoom.Core.Utils.Text;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Dialog.BoosterBuy
{
	public class BoosterBuyDialog : BaseDialog
	{
		private class AdShow
		{
			public int ShowId;

			public BoosterType Type;

			public int Count;

			public int Opening;

			public long AttemptId;

			public bool IsRewarded;

			public bool IsPaid;

			public bool IsClosed;

			public bool IsClosedUnrewarded;
		}

		private const string LogTag = "[BoosterBuyDialog]";

		private const string TitleLocalization = "{0}_HEADER";

		private const string DescriptionLocalization = "{0}_BUY_DESCRIPTION";

		private const string CountFormat = "x{0}";

		private const string FloatingTextSortingLayer = "Dialog";

		private const int FloatingTextSortingOrder = 1000;

		private const AdUnitId RewardedAdUnitId = AdUnitId.EgoRewardedAd;

		private const float AdDisplayTimeoutSeconds = 15f;

		[SerializeField]
		private TextMeshProOnAnArc titleArc;

		[SerializeField]
		private TextMeshPro title;

		[SerializeField]
		private TextMeshPro description;

		[SerializeField]
		private TextMeshPro[] priceTexts;

		[SerializeField]
		private TextMeshPro[] countLayers;

		[SerializeField]
		private GameObject countRoot;

		[SerializeField]
		private SpriteRenderer icon;

		[Header("Watch Ad")]
		[Tooltip("The centred coin Buy button, the only button when no ad is offered.")]
		[SerializeField]
		private GameObject singleBuyRoot;

		[Tooltip("The coin and Watch Ad buttons side by side (LevelFailDialog's AdPlayOn pair), when the ad is offered.")]
		[SerializeField]
		private GameObject adBuyRoot;

		[SerializeField]
		private Transform watchAdButton;

		[SerializeField]
		private LateRewardSpinner watchAdSpinner;

		[Tooltip("The coin button's count tag (LevelFailDialog's AddEgoTexts frame), shown when the counts differ.")]
		[SerializeField]
		private GameObject coinCountTag;

		[SerializeField]
		private TextMeshPro[] coinCountTexts;

		[Tooltip("The Watch Ad button's count tag (LevelFailDialog's AdEgoTexts frame), shown when the counts differ.")]
		[SerializeField]
		private GameObject adCountTag;

		[SerializeField]
		private TextMeshPro[] adCountTexts;

		private LevelBoosterManager _boosterManager;

		private AdManager _adManager;

		private BoosterType _boosterType;

		private RewardedAdUnit _rewardedAd;

		private PendingAdFallback _adFallback;

		private bool _isAdShowing;

		private bool _adRewardGranted;

		private AdShow _adShow;

		private AdShow _previousAdShow;

		private int _opening;

		private bool _isOpen;

		private int _packCount;

		private int _adCount;

		private bool IsOnTop => false;

		protected override void Awake()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void Init(BoosterType boosterType)
		{
		}

		private void SetupAdLayout()
		{
		}

		private static void SetTexts(TextMeshPro[] texts, int count)
		{
		}

		public override void Show(bool isInstant = false, Action onClose = null)
		{
		}

		public void OnBuyClicked()
		{
		}

		public void OnWatchAdClicked()
		{
		}

		private AdShow FindClosedShow()
		{
			return null;
		}

		private AdShow FindRewardedShow()
		{
			return null;
		}

		private AdShow FindShow(int showId)
		{
			return null;
		}

		private void OnRewardReceived()
		{
		}

		private void OnRewardedClose(bool rewardReceived)
		{
		}

		private void Pay(AdShow show)
		{
		}

		private bool IsOfOpenDialog(AdShow show)
		{
			return false;
		}

		private void CloseWhenOnTop()
		{
		}

		private void OnRewardedDisplayed()
		{
		}

		private void Update()
		{
		}

		public override void Close()
		{
		}

		private void CloseDialog()
		{
		}
	}
}
