using TMPro;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.Save;
using UnityEngine;
using UnityEngine.Events;

namespace TidyRoom.Core.UI.Leaderboard
{
	public class LiveOpsLeaderboardEntry : ALeaderboardEntry<LiveOpsLeaderboardRecordWrapper>
	{
		[Header("Main Fields")]
		[SerializeField]
		private SpriteRenderer baseSpriteRenderer;

		[SerializeField]
		private SpriteRenderer orderIconSpriteRendererLeft;

		[SerializeField]
		private SpriteRenderer orderIconSpriteRendererRight;

		[SerializeField]
		private TextMeshPro orderTextDefault;

		[SerializeField]
		private TextMeshPro orderTextGold;

		[SerializeField]
		private TextMeshPro orderTextSilver;

		[SerializeField]
		private TextMeshPro orderTextBronze;

		[SerializeField]
		private Sprite[] orderIconSprites;

		[SerializeField]
		private TextMeshPro nameText;

		[SerializeField]
		private SpriteRenderer avatarRenderer;

		[SerializeField]
		private TextMeshPro progressText;

		[SerializeField]
		private GenericRewardView rewardView;

		public override void Initialize(LiveOpsLeaderboardRecordWrapper leaderboardRecord, bool isSelfEntry, int rank)
		{
		}

		public override void InitializeOverlay(LiveOpsLeaderboardRecordWrapper leaderboardRecord, bool isSelfEntry, int rank, UnityAction onClick)
		{
		}

		public void SetRewardView(CurrencyType currencyType, int amount)
		{
		}

		public override Vector2 GetPredefinedSize()
		{
			return default(Vector2);
		}
	}
}
