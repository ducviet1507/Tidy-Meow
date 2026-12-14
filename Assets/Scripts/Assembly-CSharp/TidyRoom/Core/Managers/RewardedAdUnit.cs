using System;
using System.Runtime.CompilerServices;
using TidyRoom.Core.UI.Common;

namespace TidyRoom.Core.Managers
{
	public abstract class RewardedAdUnit : AdUnit
	{
		public const float LateRewardGraceSeconds = 3f;

		private const float EarlierShowRewardSeconds = 6f;

		private float _hiddenAt;

		private float? _unrewardedHiddenAt;

		public static bool WaitsForLateReward => false;

		public bool IsRewardGranted { get; private set; }

		public RewardOwner LastRewardOwner { get; private set; }

		public bool IsDisplayed { get; private set; }

		public bool IsDisplayFailed { get; private set; }

		public bool IsAwaitingLateReward { get; private set; }

		public LateRewardSpinner LateRewardSpinner { get; set; }

		public LateRewardSpinner ShownLateRewardSpinner { get; set; }

		public string LateRewardWaitCloseUnitId { get; set; }

		public int ShowId { get; private set; }

		public bool IsShowClosed { get; private set; }

		public event Action<bool> OnAdClosed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnRewardReceived
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnAdDisplayed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public RewardedAdUnit(string iosId, string androidId, AdManager adManager)
			: base(null, null, null)
		{
		}

		protected override void RequestLoad(string maxAdUnitId)
		{
		}

		public void SetRewardReceived()
		{
		}

		public RewardOwner TakeRewardOwner()
		{
			return default(RewardOwner);
		}

		private RewardOwner FindRewardOwner()
		{
			return default(RewardOwner);
		}

		public void SetHidden()
		{
		}

		public void RaiseOtherShowReward()
		{
		}

		public void WaitForLateReward()
		{
		}

		protected override bool TryShow()
		{
			return false;
		}

		public void RaiseDisplayed()
		{
		}

		public void CloseAd(bool isDisplayFailed = false)
		{
		}
	}
}
