using TidyRoom.Core.Units;
using TidyRoom.Scenes.Level.Context;
using TidyRoom.Scenes.Level.Feedback.Features;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Feedback
{
	public class LevelFeedbackManager : IManagerUnit, IInitializableUnit, ITickingUnit
	{
		private const string LogTag = "[LevelFeedbackManager]";

		private const int NoProgressBadgeLevelNumber = 1;

		private LevelSceneContext _levelSceneContext;

		private CollectManager _collectManager;

		private LevelManager _levelManager;

		private LevelHintManager _hintManager;

		private LevelFeedbackAssets _assets;

		private LevelFeedbackPools _pools;

		private LevelFeedbackFx _fx;

		private bool _isRoundActive;

		private bool _isProgressBadgeWarm;

		private int _hintCountAtLastTap;

		public int Id => 0;

		public ItemFeedback ItemFeedback { get; private set; }

		public OnFireFeedback OnFire { get; private set; }

		public ProgressBadgeFeedback ProgressBadge { get; private set; }

		public void Bind()
		{
		}

		public void Initialize()
		{
		}

		public void Clear()
		{
		}

		public void ManualUpdate()
		{
		}

		private void OnRoundStarted()
		{
		}

		private void OnRoundCleared()
		{
		}

		private void OnLevelSceneActivated()
		{
		}

		private void OnLevelSceneDeactivated()
		{
		}

		private static bool IsAnyFeatureOn()
		{
			return false;
		}

		private void CreatePools()
		{
		}

		private void WarmProgressBadge()
		{
		}

		private void DestroyPools()
		{
		}

		private void OnSettingsChanged()
		{
		}

		private void StartFeatures()
		{
		}

		private void StopFeatures()
		{
		}

		private bool OnItemPicked(Vector3 position, bool isMatch)
		{
			return false;
		}

		private void OnTrayShrunk()
		{
		}

		private void OnItemLanded()
		{
		}
	}
}
