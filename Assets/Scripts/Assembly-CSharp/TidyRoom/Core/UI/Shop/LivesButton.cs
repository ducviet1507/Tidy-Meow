using TMPro;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI.Common;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Core.UI.Shop
{
	public class LivesButton : CustomButton
	{
		[SerializeField]
		private TextMeshPro text;

		[SerializeField]
		private GameObject lifeTimerContainer;

		[SerializeField]
		private GameObject infiniteLifeTimerContainer;

		[SerializeField]
		private GameObject plusIcon;

		[SerializeField]
		private TextMeshPro lifeTimerFullText;

		[SerializeField]
		private TextMeshPro livesText;

		[SerializeField]
		private TextMeshPro infiniteLivesTimerText;

		public SpriteRenderer Icon;

		private InventoryManager _inventoryManager;

		private RemoteConfigManager _remoteConfigManager;

		private ItemFactory _itemFactory;

		private bool _allowPopUp;

		private ConfigData BasicConfigData => null;

		private bool ShouldUpdate => false;

		protected override void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void OnLivesButtonClicked()
		{
		}

		private void OnLifeClaim()
		{
		}

		private void ToggleInfiniteLifeText(bool isInfinite)
		{
		}

		public void UpdateLifeAmount(int amount)
		{
		}

		public void UpdateLifeTimer(int timeLeft)
		{
		}

		public void UpdateInfiniteLifeTimer(int timeLeft)
		{
		}

		private new void Update()
		{
		}

		private void CalculateLifeAndTimer()
		{
		}
	}
}
