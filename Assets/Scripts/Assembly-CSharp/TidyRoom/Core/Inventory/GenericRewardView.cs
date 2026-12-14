using System;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Save;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;
using UnityEngine.Serialization;

namespace TidyRoom.Core.Inventory
{
	public class GenericRewardView : MonoBehaviour
	{
		[FormerlySerializedAs("boosterFreezerRewardView")]
		[SerializeField]
		private RewardView boosterMagnifierRewardView;

		[FormerlySerializedAs("boosterHammerRewardView")]
		[SerializeField]
		private RewardView boosterMagicHandRewardView;

		[SerializeField]
		private RewardView boosterMagicWandRewardView;

		[SerializeField]
		private RewardView coinsRewardView;

		[SerializeField]
		private RewardView livesRewardView;

		[SerializeField]
		private RewardView noAdsRewardView;

		[SerializeField]
		private ChestRewardView chestRewardView;

		[SerializeField]
		private RewardView[] rewardViews;

		[SerializeField]
		private GameObject glowParticle;

		private RewardView _activeRewardView;

		public CurrencyType Type;

		private int _amount;

		private InventoryManager _inventoryManager;

		private SceneChangeManager _sceneChangeManager;

		private ItemFactory _itemFactory;

		public Vector3 RewardPosition => default(Vector3);

		public Vector3 RewardLocalScale => default(Vector3);

		public SpriteRenderer RewardIcon => null;

		public SpriteRenderer RewardShadow => null;

		public Vector3 DefaultScale { get; set; }

		private void Awake()
		{
		}

		private void Clear(GameSceneType sceneType)
		{
		}

		private void OnDestroy()
		{
		}

		public void SetChestView(RewardName rewardName, InventoryPackage package, bool show1X)
		{
		}

		public void SetRewardView(CurrencyType rewardType, int amount, bool show1X)
		{
		}

		public void SetParticleActive(bool state)
		{
		}

		public RewardView GetActiveReward()
		{
			return null;
		}

		public void SetDestroyOnSceneChange()
		{
		}

		private void HideOthers(RewardView activeReward)
		{
		}

		public void PlayFlyAnimation(float delay, Action onComplete)
		{
		}

		private void PlayHitParticle(Transform rewardTargetTransform)
		{
		}

		public bool TryShowTooltip()
		{
			return false;
		}
	}
}
