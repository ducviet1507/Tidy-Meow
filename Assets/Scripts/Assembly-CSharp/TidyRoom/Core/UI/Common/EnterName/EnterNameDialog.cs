using System;
using TidyRoom.Core.Profile;

namespace TidyRoom.Core.UI.Common.EnterName
{
	public class EnterNameDialog : BaseDialog
	{
		public NameInputController NameInputController;

		private Action _onClose;

		public void SetSource(ProfileNameSource source)
		{
		}

		public override void Show(bool isInstant = false, Action onClose = null)
		{
		}

		public override void Close()
		{
		}
	}
}
