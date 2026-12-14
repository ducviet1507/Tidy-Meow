using System;
using TMPro;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI;
using TidyRoom.Scenes.Level.Managers;
using TidyRoom.Scenes.Level.UI.Dialog.LevelFail;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Dialog.LevelQuit
{
	public class LevelQuitDialog : BaseDialog
	{
		[SerializeField]
		private TextMeshPro infoText;

		[SerializeField]
		private GameObject infiniteHeartIcon;

		[SerializeField]
		private WarningPanel warningPanel;

		private FlowManager _flowManager;

		private GameStateManager _gameStateManager;

		private LevelManager _levelManager;

		private QuitSubstageState _state;

		private int _warningPageCount;

		public override void Show(bool isInstant = false, Action onClose = null)
		{
		}

		public override void Hide()
		{
		}

		public override void Close()
		{
		}

		public void OnQuitButtonClicked()
		{
		}

		public void ShowNextWarning()
		{
		}

		private void ShowQuitDialog()
		{
		}

		private void ShowLastChanceIcons(bool isInstant = false)
		{
		}
	}
}
