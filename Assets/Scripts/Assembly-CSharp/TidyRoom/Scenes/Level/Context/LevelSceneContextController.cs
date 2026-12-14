using TidyRoom.Core.UI.Shop;
using TidyRoom.Core.Units;
using TidyRoom.Scenes.Level.Boosters;
using TidyRoom.Scenes.Level.Data;
using TidyRoom.Scenes.Level.Room;
using TidyRoom.Scenes.Level.UI.Room;
using TidyRoom.Scenes.Level.UI.RoomClear;
using TidyRoom.Scenes.Level.UI.Top.LevelNumber;
using TidyRoom.Scenes.Level.UI.Top.PauseButton;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Context
{
	public class LevelSceneContextController : MonoBehaviour, IContextController
	{
		private LevelSceneContext _levelSceneContext;

		public Transform UIRoot;

		public RoomView Room;

		public RoomHudView RoomHud;

		public LevelNumberView LevelNumber;

		public PauseButtonView PauseButton;

		public CoinsButton CoinCount;

		public BoosterBarView BoosterBar;

		public LevelHudExit HudExit;

		private void Awake()
		{
		}

		public void Activate()
		{
		}

		public void Deactivate()
		{
		}

		public void ShowSettingsButton(bool isShown)
		{
		}

		public void SetTheme(LevelDifficulty difficulty)
		{
		}
	}
}
