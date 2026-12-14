using System;
using TMPro;
using TidyRoom.Analytics;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI;
using TidyRoom.Core.Utils.Text;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Dialog.Unlock
{
	public abstract class BaseUnlockDialog : BaseDialog
	{
		[SerializeField]
		private TextMeshProOnAnArc titleArc;

		[SerializeField]
		private GameObject buyButton;

		[SerializeField]
		private TextMeshPro price;

		[SerializeField]
		private GameObject watchAdButton;

		private const string FloatingTextSortingLayer = "Dialog";

		private const int FloatingTextSortingOrder = 1000;

		private AdManager _adManager;

		private InventoryManager _inventoryManager;

		private DialogManager _dialogManager;

		private UnlockStepConfig _step;

		private Action _onUnlock;

		private Func<bool> _canUnlock;

		private RewardedAdUnit _rewardedAd;

		private bool _isAdShowing;

		public abstract string Placement { get; }

		public abstract string AdStatsPlacement { get; }

		public abstract AdUnitId RewardedAdUnitId { get; }

		protected abstract SpendSourceType SpendSource { get; }

		protected override void Awake()
		{
		}

		public void Init(UnlockStepConfig step, Action onUnlock, Func<bool> canUnlock = null)
		{
		}

		public override void Show(bool isInstant = false, Action onClose = null)
		{
		}

		public override void Close()
		{
		}

		public void OnWatchAdClicked()
		{
		}

		public void OnBuyClicked()
		{
		}

		private void OnAdClosed(bool rewardReceived)
		{
		}

		private void Unlock()
		{
		}

		private void UnsubscribeAd()
		{
		}

		private void ShowFloatingText(string message)
		{
		}

		protected override void OnDestroy()
		{
		}
	}
}
