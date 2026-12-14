using UnityEngine;

namespace TidyRoom.Scenes.Home.UI.LiveOps
{
	public class LiveOpsContainer : MonoBehaviour
	{
		public Transform BarLiveOpsContainer;

		public Transform IconLiveOpsContainer;

		public Transform IconLiveOpsContainerLeft;

		public Transform IconLiveOpsContainerRight;

		private const float IconTopOffsetWithoutBar = 1f;

		private const float IconHeight = 1f;

		private const float IconGap = 0.35f;

		private void Awake()
		{
		}

		private void OnLiveOpsIconVisibilityChanged(bool state)
		{
		}

		private void SetupIconContainer()
		{
		}

		private void SetupIconPositions(Transform container)
		{
		}
	}
}
