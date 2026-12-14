using TidyRoom.Core.Managers;
using TidyRoom.Scenes.Home.Page.Home.PlayButton;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Page.Home.New
{
	public class HomeBackgroundController : MonoBehaviour
	{
		public Sprite DefaultBackground;

		public SpriteRenderer Background;

		public PlayButtonView PlayButtonView;

		public MeshRenderer PatternRenderer;

		public HomeBackgroundLevelHexView[] HexViews;

		private SaveManager _saveManager;

		private LevelManager _levelManager;

		private RemoteConfigManager _remoteConfigManager;

		private Material _patternMaterial;

		private void Start()
		{
		}

		public void InitializeBackground()
		{
		}

		public void SetDefaultBackground()
		{
		}

		private static void ApplyHomeTheme(bool isMastersLeagueActive)
		{
		}

		public void SetDefaultPlayButton()
		{
		}

		public void InitializePlayButton()
		{
		}

		private void InitializeHexViews()
		{
		}

		private void Update()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
