using TMPro;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.Shop.Offer;
using UnityEngine;
using UnityEngine.Serialization;

namespace TidyRoom.Scenes.Home.Page.Shop.Offers
{
	public class BundleOfferView : AOfferView
	{
		[SerializeField]
		private TextMeshPro coinAmountText;

		[SerializeField]
		private TextMeshPro bundleNameText;

		[SerializeField]
		private GameObject ribbonGameObject;

		[SerializeField]
		private TextMeshPro ribbonText;

		[SerializeField]
		private SpriteRenderer bundleIconSpriteRenderer;

		[FormerlySerializedAs("boosterFreezerRewardView")]
		[SerializeField]
		private RewardView boosterMagnifierRewardView;

		[FormerlySerializedAs("boosterHammerRewardView")]
		[SerializeField]
		private RewardView boosterMagicHandRewardView;

		[SerializeField]
		private RewardView boosterMagicWandRewardView;

		[FormerlySerializedAs("boosterBrushRewardView")]
		[SerializeField]
		private RewardView retiredBoosterRewardView;

		[SerializeField]
		private RewardView livesAmountRewardView;

		[Tooltip("The lives reward's slot: hidden for a pack without lives, so the layout closes up around it.")]
		[SerializeField]
		private GameObject livesRewardRoot;

		[SerializeField]
		private GameObject noAdsRoot;

		[SerializeField]
		private Sprite[] bundleSprites;

		[Tooltip("Centres the reward icons that are shown (a hidden booster leaves no gap).")]
		[SerializeField]
		private RewardSlotsLayout rewardLayout;

		public void Initialize(BundleOfferData offerData)
		{
		}

		private static string AddMultiplierSign(string defaultString)
		{
			return null;
		}
	}
}
