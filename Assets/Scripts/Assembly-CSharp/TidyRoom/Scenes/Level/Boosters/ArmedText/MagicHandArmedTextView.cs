using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Boosters.ArmedText
{
	public class MagicHandArmedTextView : MonoBehaviour
	{
		[SerializeField]
		private MagicHandArmedPanelView pillPrefab;

		private LevelBoosterManager _boosterManager;

		private LevelManager _levelManager;

		private GameStateManager _gameStateManager;

		private MagicHandArmedPanelView _pill;

		private bool _isShown;

		private void Awake()
		{
		}

		private void Update()
		{
		}
	}
}
