using System;
using System.Runtime.CompilerServices;

namespace TidyRoom.Core.Managers
{
	public abstract class InterstitialAdUnit : AdUnit
	{
		private DateTime _lastInterShownTime;

		public bool IsDisplayed { get; private set; }

		protected override bool CanLoad => false;

		public event Action OnAdClosed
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

		protected InterstitialAdUnit(string iosId, string androidId, AdManager adManager)
			: base(null, null, null)
		{
		}

		protected override void RequestLoad(string maxAdUnitId)
		{
		}

		protected override bool TryShow()
		{
			return false;
		}

		public void RaiseDisplayed()
		{
		}

		public void CloseAd()
		{
		}
	}
}
