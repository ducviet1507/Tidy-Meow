using System.Collections.Generic;
using TidyRoom.Core.Managers;
using UnityEngine;

namespace TidyRoom.Core.Flow.Actions
{
	public sealed class HomeBoxAnimationFlowAction : FlowAction
	{
		private Coroutine _levelWinAnimationCoroutine;

		private HashSet<int> _materials;

		public override int Type => 0;

		public override GameSceneType SceneType => default(GameSceneType);

		public override bool AllowMultiple => false;

		public HomeBoxAnimationFlowAction(HashSet<int> materials)
		{
		}

		public override void Execute()
		{
		}

		public override void Kill()
		{
		}
	}
}
