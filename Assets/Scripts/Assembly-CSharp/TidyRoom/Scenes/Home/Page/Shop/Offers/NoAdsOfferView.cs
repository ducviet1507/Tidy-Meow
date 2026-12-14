using TMPro;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.Save;
using TidyRoom.Core.Shop.Offer;
using UnityEngine;
using UnityEngine.Serialization;

namespace TidyRoom.Scenes.Home.Page.Shop.Offers
{
	public class NoAdsOfferView : NoAdsCampaignOfferView
	{
		[SerializeField]
		private GameObject offerGroupWithNoAds;

		[SerializeField]
		private GameObject descriptionText;

		[Tooltip("The coins box (its background, icon and amount). Hidden when the offer gives no coins. Without boosters and lives it moves to coinsXWithoutOtherRewards.")]
		[SerializeField]
		private GameObject coinRewardRoot;

		[Tooltip("The boosters and lives box. Hidden when the offer gives neither; it never moves.")]
		[SerializeField]
		private Transform otherRewardsBox;

		[Tooltip("The coins box's x when the other box is hidden: its background sits where the other box's background is.")]
		[SerializeField]
		private float coinsXWithoutOtherRewards;

		[SerializeField]
		private TextMeshPro coinAmountText;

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
		private GameObject livesRewardRoot;

		[SerializeField]
		private RewardView livesRewardView;

		[Tooltip("Centres the reward icons that are shown (a hidden booster leaves no gap).")]
		[SerializeField]
		private RewardSlotsLayout rewardLayout;

		private float? _coinsXWithOtherRewards;

		public override void Initialize(ShopOfferData offerData)
		{
		}

		private void PlaceCoinsBox(bool hasOtherRewards)
		{
		}

		private static bool HasAnyBooster(InventoryPackage package)
		{
			return false;
		}

		private static bool IsBoosterShown(InventoryPackage package, CurrencyType boosterType)
		{
			return false;
		}

		private static void SetBoosterView(RewardView rewardView, InventoryPackage package, CurrencyType boosterType)
		{
		}
	}
}
