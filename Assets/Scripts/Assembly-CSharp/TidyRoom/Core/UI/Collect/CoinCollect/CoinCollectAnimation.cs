using TMPro;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI.Shop;
using UnityEngine;

namespace TidyRoom.Core.UI.Collect.CoinCollect
{
	public class CoinCollectAnimation : MonoBehaviour
	{
		private const int CoinCount = 7;

		private int _delta;

		public TextMeshPro amountText;

		private CoinsButton _coinsButton;

		private AudioManager _audioManager;

		private InventoryManager _inventoryManager;

		[SerializeField]
		private CoinView coinViewPrefab;

		public bool IsCompleted { get; private set; }

		private void OnDestroy()
		{
		}

		public void Play(Vector3 startPosition, int delta, CoinsButton coinsButton = null)
		{
		}

		private void PlayCollectAnimation(Vector2 startPosition)
		{
		}

		private void PlayTextAnimation(int amount, Vector2 startPosition)
		{
		}
	}
}
