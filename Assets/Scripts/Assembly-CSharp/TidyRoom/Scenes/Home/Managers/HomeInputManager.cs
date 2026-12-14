using TidyRoom.Core.Managers;
using TidyRoom.Core.Units;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Managers
{
	public class HomeInputManager : IManagerUnit, IPreTickingUnit
	{
		private int _blocker;

		private int _blockerCache;

		private GameObject _inputBlocker;

		private GameSceneType _activeSceneType;

		private SceneChangeManager _sceneChangeManager;

		public int Id => 0;

		public bool IsInputDisabled => false;

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		public void ManualPreUpdate()
		{
		}

		private void OnSceneReady(GameSceneType type)
		{
		}

		private void ToggleBlocker(bool state)
		{
		}

		private void OnSceneChange(GameSceneType nextScene)
		{
		}

		public void DisableInput()
		{
		}

		public void EnableInput()
		{
		}

		public void ForceEnableInput()
		{
		}

		public void RevokeForceEnableInput()
		{
		}

		private void EscapeButtonPressed()
		{
		}
	}
}
