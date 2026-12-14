using System;
using TMPro;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI;
using TidyRoom.Core.UI.Common;
using TidyRoom.Core.UI.Shop;
using TidyRoom.Scenes.Level.Data;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Dialog.LevelFail
{
	public class LevelFailDialog : BaseDialog
	{
		private const string LogTag = "[LevelFailDialog]";

		private const float AdDisplayTimeoutSeconds = 15f;

		public Transform HeaderRoot;

		public Transform CenterRoot;

		public Transform BottomRoot;

		public TextMeshPro[] PriceTexts;

		public TextMeshPro PeekButtonText;

		public CustomButton PeekButton;

		public CoinsButton CoinsButton;

		public CustomButton CloseButton;

		public Transform PlayOnRoot;

		public Transform FreeEgoRoot;

		public TextMeshPro EgoText;

		public SpriteRenderer EgoImage;

		public TextMeshPro[] AddEgoTexts;

		public Transform CenteredPlayOnButton;

		public Transform AdPlayOnRoot;

		public Transform AdPlayOnButton;

		public LateRewardSpinner AdPlayOnSpinner;

		public TextMeshPro[] AdEgoTexts;

		public WarningPanel WarningPanel;

		public TrayFullPreview TrayFullPreview;

		private FailReason _failReason;

		private EgoManager _egoManager;

		private CollectManager _collectManager;

		private LevelManager _levelManager;

		private AudioManager _audioManager;

		private FlowManager _flowManager;

		private GameStateManager _gameStateManager;

		private AdManager _adManager;

		private bool _isFree;

		private bool _isHidden;

		private bool _isAdShowing;

		private bool _adRewardGranted;

		private bool _isAdPlayOnPending;

		private int _warningPageCount;

		private RewardedAdUnit _rewardedAd;

		private PendingAdFallback _adFallback;

		private LoseSubStageState _stage;

		private static readonly int RadiusShaderId;

		private Material _blackoutMaterial;

		private const float MidPointOffset = 1f;

		private bool IsTopDialog => false;

		protected override void Awake()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void Init(FailReason failReason)
		{
		}

		public override void Show(bool isInstant = false, Action onClose = null)
		{
		}

		private void SetupTrayFull()
		{
		}

		private static string ClearSlotsText(int count, bool isClearAll)
		{
			return null;
		}

		public void NextStage()
		{
		}

		public void ShowLastChanceIcons()
		{
		}

		public void ShowLoseDialog()
		{
		}

		protected override void ShowAnimation()
		{
		}

		private void ToggleHidden(bool state)
		{
		}

		public void OnPlayOnClicked()
		{
		}

		public void OnAdPlayOnClicked()
		{
		}

		private void OnRewardedClose(bool rewardReceived)
		{
		}

		private void AdPlayOn()
		{
		}

		private void UpdatePendingAdPlayOn()
		{
		}

		private void OnRewardedDisplayed()
		{
		}

		private void UpdateAdFallback()
		{
		}

		private void UnsubscribeRewardedAd()
		{
		}

		public void OnPeekClick()
		{
		}

		private void SetupFreeEgoLayout()
		{
		}

		private void SetupLayout()
		{
		}

		private void ApplyAdEgoVisibility()
		{
		}

		protected void Update()
		{
		}

		private void PlayOnAnimation()
		{
		}

		public override void Close()
		{
		}
	}
}
