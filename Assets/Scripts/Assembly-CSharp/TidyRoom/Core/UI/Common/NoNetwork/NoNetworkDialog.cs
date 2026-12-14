using System;
using I2.Loc;
using TidyRoom.Scenes.Level.Managers;

namespace TidyRoom.Core.UI.Common.NoNetwork
{
	public class NoNetworkDialog : BaseDialog
	{
		public const string DefaultStatusTerm = "CHECK_INTERNET_CONNECTION";

		private const string StatusTextName = "StatusText";

		private const float OverlayLocalZ = 2f;

		private LevelManager _levelManager;

		private Localize _statusLocalize;

		private string _statusTerm;

		private bool _isOverlay;

		public override bool OverlayDialog => false;

		private Localize StatusLocalize => null;

		public override void Show(bool isInstant = false, Action onClose = null)
		{
		}

		public void ShowWithStatus(string statusTerm, bool isOverlay, bool isInstant = false, Action onClose = null)
		{
		}

		public override void Close()
		{
		}
	}
}
