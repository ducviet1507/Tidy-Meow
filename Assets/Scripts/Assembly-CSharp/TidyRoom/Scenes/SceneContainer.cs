using TidyRoom.Core.Units;
using TidyRoom.Scenes.Home.Context;
using TidyRoom.Scenes.Level.Context;
using UnityEngine;
using UnityEngine.Serialization;

namespace TidyRoom.Scenes
{
	public class SceneContainer : MonoBehaviour
	{
		private IContextController _currentContextController;

		[FormerlySerializedAs("HomeScenePrefab")]
		public HomeSceneContextController HomeSceneScenePrefab;

		public LevelSceneContextController LevelScenePrefab;

		public HomeSceneContextController HomeSceneController => null;

		public LevelSceneContextController LevelSceneController => null;

		public bool HasHomeSceneLoadedOnce { get; private set; }

		public void SwitchToHomeScene()
		{
		}

		public void SwitchToLevelScene()
		{
		}

		public void RemoveLoadedScene()
		{
		}
	}
}
