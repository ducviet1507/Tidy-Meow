using TMPro;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Profile;
using UnityEngine;
using UnityEngine.Events;

namespace TidyRoom.Core.UI.Leaderboard
{
	public class LeaderboardEntry : ALeaderboardEntry<LeaderboardRecordWrapper>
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
		private TextMeshPro levelNumberText;

		[SerializeField]
		private SpriteRenderer avatarRenderer;

		[Header("Rounds Fields")]
		[SerializeField]
		private GameObject roundsInfoGameObject;

		[SerializeField]
		private TextMeshPro roundNumberText;

		private LeaderboardRecordWrapper _record;

		private bool _listeningProfile;

		private SaveManager SaveManager => null;

		private ProfileManager ProfileManager => null;

		public override void Initialize(LeaderboardRecordWrapper leaderboardRecord, bool isSelfEntry, int rank)
		{
		}

		public override void InitializeOverlay(LeaderboardRecordWrapper leaderboardRecord, bool isSelfEntry, int rank, UnityAction onClick)
		{
		}

		public override Vector2 GetPredefinedSize()
		{
			return default(Vector2);
		}

		private void ApplyAvatar()
		{
		}

		private void EnsureAvatarRenderer()
		{
		}

		private void ListenForSelfProfileUpdates(bool isSelfEntry)
		{
		}

		private void OnSelfProfileUpdated()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
