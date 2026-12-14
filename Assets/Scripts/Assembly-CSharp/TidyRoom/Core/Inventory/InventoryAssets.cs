using TidyRoom.Core.Save;
using UnityEngine;
using UnityEngine.Serialization;

namespace TidyRoom.Core.Inventory
{
	[CreateAssetMenu(fileName = "InventoryAssets", menuName = "Pixel Crush/Inventory/InventoryAssets")]
	public class InventoryAssets : ScriptableObject
	{
		public Sprite CoinReward;

		public Sprite CoinStickerReward;

		public Sprite InfiniteLivesReward;

		public Sprite InfiniteLivesStickerReward;

		[Tooltip("Stickers (live-ops progress bars, chests): the Magnifier's bar icon with the white stroke.")]
		[FormerlySerializedAs("FreezerStickerReward")]
		public Sprite MagnifierStickerReward;

		[Tooltip("Stickers: the Magic Hand's bar icon with the white stroke.")]
		[FormerlySerializedAs("HammerStickerReward")]
		public Sprite MagicHandStickerReward;

		[Tooltip("Stickers: the Magic Wand's bar icon with the white stroke.")]
		public Sprite MagicWandStickerReward;

		public ChestAssetsEntry[] ChestSpriteEntries;

		[Space(10f)]
		[Header("Generic Rewards")]
		public GenericRewardView RewardViewPrefab;

		public GenericStickerReward StickerRewardPrefab;

		public GenericRewardAnimationView GenericRewardAnimation;

		public ChestAssetsEntry GetChestAssetsEntry(RewardName rewardName)
		{
			return null;
		}

		public Sprite GetStickerSprite(CurrencyType rewardType)
		{
			return null;
		}
	}
}
