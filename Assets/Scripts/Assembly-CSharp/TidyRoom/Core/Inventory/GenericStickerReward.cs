using DG.Tweening;
using TMPro;
using TidyRoom.Core.Managers;
using UnityEngine;

namespace TidyRoom.Core.Inventory
{
	public class GenericStickerReward : MonoBehaviour
	{
		[SerializeField]
		private SpriteRenderer Icon;

		[SerializeField]
		private TextMeshPro Text;

		private Sequence _sequence;

		private SceneChangeManager _sceneChangeManager;

		private void Awake()
		{
		}

		private void Clear(GameSceneType sceneType)
		{
		}

		private void OnDestroy()
		{
		}

		public void Init(Sprite sprite, string text)
		{
		}

		public void SetSortingOrder(int sortingOrder)
		{
		}

		public void Show(float waitInterval = 0f)
		{
		}
	}
}
