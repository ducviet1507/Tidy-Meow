using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Dialog.LevelFail
{
	public abstract class WarningIcon : MonoBehaviour
	{
		public void SetWarningOrigin(int origin)
		{
		}

		public abstract void SetQuitDialogWarning();

		public abstract void SetLoseDialogWarning();
	}
}
