using System.Collections.Generic;
using TidyRoom.Core.Flow;
using TidyRoom.Core.Units;

namespace TidyRoom.Core.Managers
{
	public class FlowManager : IManagerUnit, ITickingUnit
	{
		private const string LogTag = "[FlowManager]";

		private LinkedList<FlowAction> _mainMenuFlowItems;

		private LinkedList<FlowAction> _levelFlowItems;

		private LinkedList<FlowAction> _activeFlowItems;

		private GameSceneType _activeFlowType;

		private FlowAction _currentFlowAction;

		private SceneChangeManager _sceneChangeManager;

		public int Id => 0;

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		public void Push(FlowAction flowAction)
		{
		}

		public void AddActionToList(FlowAction newAction, bool addFirst)
		{
		}

		private void OnSceneReady(GameSceneType sceneType)
		{
		}

		private void OnSceneChange(GameSceneType nextScene)
		{
		}

		public void KillActiveFlowItems()
		{
		}

		public void KillAllActions()
		{
		}

		public void MoveToEnd<T>(GameSceneType sceneType) where T : FlowAction
		{
		}

		public bool ContainsActionOfType<T>(GameSceneType sceneType) where T : FlowAction
		{
			return false;
		}

		public bool HasQueuedActions(GameSceneType sceneType)
		{
			return false;
		}

		public FlowAction GetCurrentOrNextAction(GameSceneType sceneType)
		{
			return null;
		}

		public bool HasActiveOrQueuedActions(GameSceneType sceneType)
		{
			return false;
		}

		private LinkedList<FlowAction> GetFlowQueue(GameSceneType sceneType)
		{
			return null;
		}

		public void ManualUpdate()
		{
		}

		private void NextAction()
		{
		}

		public void ActionCompleted()
		{
		}
	}
}
