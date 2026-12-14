using TidyRoom.Scenes.Level.UI.Dialog.BoosterBuy;
using TidyRoom.Scenes.Level.UI.Dialog.LevelFail;
using TidyRoom.Scenes.Level.UI.Dialog.LevelLose;
using TidyRoom.Scenes.Level.UI.Dialog.LevelQuit;
using TidyRoom.Scenes.Level.UI.Dialog.LevelWin;
using TidyRoom.Scenes.Level.UI.Dialog.Unlock;
using TidyRoom.Scenes.Level.UI.LevelPause;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI
{
	[CreateAssetMenu(fileName = "LevelSceneDialogAssets", menuName = "Pixel Crush/Scenes/Level Scene Assets")]
	public class LevelSceneDialogAssets : ScriptableObject
	{
		public LevelWinDialog LevelWinDialog;

		public LevelFailDialog LevelTimeoutFailDialog;

		public LevelFailDialog LevelTrayFullFailDialog;

		public LevelLoseDialog LevelLoseDialog;

		public LevelPauseDialog LevelPauseDialog;

		public LevelQuitDialog LevelQuitDialog;

		public LevelQuitDialog LevelRestartDialog;

		public TrayUnlockDialog TrayUnlockDialog;

		public BasketUnlockDialog BasketUnlockDialog;

		public BoosterBuyDialog BoosterBuyDialog;
	}
}
