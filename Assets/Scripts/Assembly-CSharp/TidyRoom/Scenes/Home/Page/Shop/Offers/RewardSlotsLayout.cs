using UnityEngine;

namespace TidyRoom.Scenes.Home.Page.Shop.Offers
{
	public class RewardSlotsLayout : MonoBehaviour
	{
		[Tooltip("The reward slots in display order; each slot's first child is its reward view.")]
		[SerializeField]
		private Transform[] slots;

		[Tooltip("The middle of the reward box, in this transform's local space.")]
		[SerializeField]
		private Vector2 center;

		[SerializeField]
		private int maxPerRow;

		[SerializeField]
		private float columnSpacing;

		[SerializeField]
		private float rowSpacing;

		public void Arrange()
		{
		}

		private Transform NextShown(ref int index)
		{
			return null;
		}

		private static bool IsShown(Transform slot)
		{
			return false;
		}
	}
}
