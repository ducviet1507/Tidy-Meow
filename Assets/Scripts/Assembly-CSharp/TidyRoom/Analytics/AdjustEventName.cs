using System;
using System.Collections.Generic;

namespace TidyRoom.Analytics
{
	public readonly struct AdjustEventName : IEquatable<AdjustEventName>
	{
		public static readonly AdjustEventName None;

		private static readonly HashSet<string> ReportedUnknownNames;

		public static readonly AdjustEventName FocusIn;

		public static readonly AdjustEventName FocusOut;

		public static readonly AdjustEventName AppQuit;

		public static readonly AdjustEventName AppOpen;

		public static readonly AdjustEventName BoosterEarn;

		public static readonly AdjustEventName LevelStart;

		public static readonly AdjustEventName LevelFail;

		public static readonly AdjustEventName LevelEnd;

		public static readonly AdjustEventName D0SessionLog15Seconds;

		public static readonly AdjustEventName Support;

		public static readonly AdjustEventName RewardedAdWatched;

		public static readonly AdjustEventName InterstitialAdWatched;

		public static readonly AdjustEventName WatchAdClicked;

		public static readonly AdjustEventName AdLoadFail;

		public static readonly AdjustEventName AdShow;

		public static readonly AdjustEventName AdShowFailed;

		public static readonly AdjustEventName AdClick;

		public static readonly AdjustEventName AdRewardReceived;

		public static readonly AdjustEventName AdImpression;

		public static readonly AdjustEventName AdCpmValue;

		public static readonly AdjustEventName DebugInterstitialAdShown;

		public static readonly AdjustEventName PurchaseRevenue;

		public static readonly AdjustEventName Purchase;

		public static readonly AdjustEventName PurchaseFailed;

		public static readonly AdjustEventName PurchaseRecovered;

		public static readonly AdjustEventName IndeterminatePurchaseResolution;

		public static readonly AdjustEventName Restore;

		public static readonly AdjustEventName RateUsShown;

		public static readonly AdjustEventName ABEnter;

		public static readonly AdjustEventName ABEnterLevelWin;

		public static readonly AdjustEventName ABEnterLevelLose;

		public static readonly AdjustEventName ProfileNameEnter;

		public static readonly AdjustEventName ProfileNameChange;

		private static readonly HashSet<string> KnownNames;

		public string Name { get; }

		public bool IsValid => false;

		public static IReadOnlyCollection<string> All => null;

		private AdjustEventName(string name)
		{
			Name = null;
		}

		public static bool TryFind(string name, out AdjustEventName eventName)
		{
			eventName = default(AdjustEventName);
			return false;
		}

		public static AdjustEventName Resolve(string name)
		{
			return default(AdjustEventName);
		}

		private static AdjustEventName FromFamily(string name)
		{
			return default(AdjustEventName);
		}

		public bool Equals(AdjustEventName other)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public override string ToString()
		{
			return null;
		}

		public static AdjustEventName ResourceEarn(string resource)
		{
			return default(AdjustEventName);
		}

		public static AdjustEventName ResourceSpend(string resource)
		{
			return default(AdjustEventName);
		}

		public static AdjustEventName LevelCompletion(int level)
		{
			return default(AdjustEventName);
		}

		public static AdjustEventName DayLevelCompletion(int day, int level)
		{
			return default(AdjustEventName);
		}
	}
}
