using TidyRoom.Core.UI.Common;
using TidyRoom.Core.UI.Common.Scroll;
using UnityEngine;
using UnityEngine.Events;

namespace TidyRoom.Core.UI.Leaderboard
{
	public abstract class ALeaderboardEntry<TRecord> : ScrollElement
	{
		[Header("Overlay Fields")]
		[SerializeField]
		public CustomButton overlayButton;

		public bool IsSelfEntry { get; set; }

		public abstract void Initialize(TRecord leaderboardRecord, bool isSelfEntry, int rank);

		public abstract void InitializeOverlay(TRecord leaderboardRecord, bool isSelfEntry, int rank, UnityAction onClick);

		public abstract Vector2 GetPredefinedSize();
	}
}
