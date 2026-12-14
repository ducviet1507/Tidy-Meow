using System;

namespace TidyRoom.Core.Interfaces
{
	public interface IDialog
	{
		void Show(bool isInstant = false, Action onClose = null);

		void Hide();

		void Close();
	}
}
