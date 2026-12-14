using TidyRoom.Core.Managers;
using TidyRoom.Core.UI.Common;
using TidyRoom.Scenes.Level.Data;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Top.PauseButton
{
	public class PauseButtonView : MonoBehaviour
	{
		[SerializeField]
		private SpriteRenderer[] baseSpriteRenderers;

		[SerializeField]
		private Sprite normalBaseSprite;

		[SerializeField]
		private Sprite hardBaseSprite;

		[SerializeField]
		private Sprite superHardBaseSprite;

		public CustomButton Button;

		private LevelManager _levelManager;

		private GameStateManager _gameStateManager;

		private FlowManager _flowManager;

		private void Awake()
		{
		}

		public void SetTheme(LevelDifficulty difficulty)
		{
		}

		public void OnButtonClicked()
		{
		}

		private void PushPauseDialog(bool isInstant = false)
		{
		}
	}
}
