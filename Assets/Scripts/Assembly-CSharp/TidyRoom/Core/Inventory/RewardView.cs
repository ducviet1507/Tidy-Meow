using TMPro;
using UnityEngine;

namespace TidyRoom.Core.Inventory
{
	public class RewardView : MonoBehaviour
	{
		[SerializeField]
		private SpriteRenderer rewardIcon;

		[SerializeField]
		private SpriteRenderer rewardShadow;

		[SerializeField]
		private TextMeshPro rewardText;

		[SerializeField]
		private TextMeshPro timedOptionalRewardText;

		public SpriteRenderer RewardIcon => null;

		public SpriteRenderer RewardShadow => null;

		public TextMeshPro RewardText => null;

		public TextMeshPro TimedOptionalRewardText => null;

		public void SetText(string text)
		{
		}

		public void SetTimedOptionalText(string text)
		{
		}
	}
}
