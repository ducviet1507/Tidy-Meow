using System.Collections.Generic;
using UnityEngine;

namespace TidyRoom.Core.Inventory
{
	public class GenericRewardPositionHelper : MonoBehaviour
	{
		private const float ArcRadius = 2f;

		private const float ArcAngle = 90f;

		[SerializeField]
		private List<GenericRewardPositionParent> RewardParentPositions;

		private void CreateRewardPositions()
		{
		}

		public List<Transform> GetRewardPositions(int rewardCount)
		{
			return null;
		}
	}
}
