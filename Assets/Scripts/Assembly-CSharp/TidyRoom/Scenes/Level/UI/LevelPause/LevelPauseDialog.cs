using System;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI;
using TidyRoom.Scenes.Level.Managers;

namespace TidyRoom.Scenes.Level.UI.LevelPause
{
	public class LevelPauseDialog : BaseDialog
	{
		private LevelManager _levelManager;

		private FlowManager _flowManager;

		public override void Show(bool isInstant = false, Action onClose = null)
		{
		}

		public override void Close()
		{
		}

		public void OnQuitClicked()
		{
		}
	}
}
