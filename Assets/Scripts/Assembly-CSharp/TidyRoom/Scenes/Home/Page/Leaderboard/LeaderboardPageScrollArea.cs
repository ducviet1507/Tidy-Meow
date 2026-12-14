using System;
using System.Collections.Generic;
using Proto.TidyRoom.Backend;
using TidyRoom.Core.UI.Common.Scroll;
using TidyRoom.Core.UI.Leaderboard;
using TidyRoom.Core.Utils.Fade;
using UnityEngine;
using UnityEngine.Events;

namespace TidyRoom.Scenes.Home.Page.Leaderboard
{
	public class LeaderboardPageScrollArea : APooledLeaderboardScrollArea<LeaderboardEntry, LeaderboardRecordWrapper, LeaderboardRecord>
	{
		[SerializeField]
		private FadeComponent topButton;

		[SerializeField]
		private FadeComponent bottomButton;

		private bool _buttonsVisible;

		private float _lastScrollTime;

		public static readonly int LeaderboardEntryCount;

		public override void InitializePool(LeaderboardEntry prefab, LeaderboardEntry selfPrefab, LeaderboardEntry overlayPrefab, List<LeaderboardRecord> leaderboardRecords, UnityAction overlayAction)
		{
		}

		public override void ActivateLeaderboard()
		{
		}

		protected override Vector3 CalculateOverlayPosition()
		{
			return default(Vector3);
		}

		protected override void OnMouseDrag()
		{
		}

		protected override void LateUpdate()
		{
		}

		private void ShowScrollButtons()
		{
		}

		private void ForceShowScrollButtons()
		{
		}

		private void HideScrollButtons()
		{
		}

		public void OnTopButtonClicked()
		{
		}

		public void OnBottomButtonClicked()
		{
		}

		private void ChangeBottomButtonPosition(bool isOverlayAtBottom)
		{
		}

		public override void CenterSelfEntry()
		{
		}

		public void CenterFirstEntry()
		{
		}

		public void CenterLastEntry()
		{
		}

		public void GoToPositionWithTween(Vector3 position, float height = 0f, float duration = 0.5f, Action callback = null)
		{
		}

		public virtual void CenterElementWithTween(ScrollElement element, float tweenDuration = 0.5f, Action callback = null)
		{
		}
	}
}
