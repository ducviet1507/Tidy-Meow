using System;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI;
using TidyRoom.Managers;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Dialog.LevelLose
{
	public class LevelLoseDialog : BaseDialog
	{
		private const string LogTag = "[LevelLoseDialog]";

		[SerializeField]
		private GameObject heartImage;

		[SerializeField]
		private GameObject infiniteHeartImage;

		[SerializeField]
		private GameObject loseText;

		private LevelManager _levelManager;

		private FlowManager _flowManager;

		private SceneChangeManager _sceneChangeManager;

		private AdManager _adManager;

		private InterstitialAdUnit _interstitialAd;

		private Action _afterAd;

		private PendingAdFallback _adFallback;

		private AppManager _appManager;

		public override void Show(bool isInstant = false, Action onClose = null)
		{
		}

		protected override void OnDestroy()
		{
		}

		public override void Hide()
		{
		}

		private void DropPendingAd(string reason)
		{
		}

		public void OnTryAgainClick()
		{
		}

		public override void Close()
		{
		}

		private void RestartLevel()
		{
		}

		private void GoHome(bool shouldShowLoading)
		{
		}

		private bool IsAdPending(string source)
		{
			return false;
		}

		private bool TryShowInterstitial(Action afterAd)
		{
			return false;
		}

		private void UnsubscribePendingAd()
		{
		}

		private void RunPendingAction(string reason)
		{
		}

		private void OnAdClosed()
		{
		}

		private void OnAdDisplayed()
		{
		}

		private void Update()
		{
		}
	}
}
