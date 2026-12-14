using System;
using System.Runtime.CompilerServices;
using TidyRoom.Core.Save;

namespace TidyRoom.Core.Inventory
{
	public static class BoosterTypeExtensions
	{
		private const string LogTag = "[BoosterTypeExtensions]";

		public static readonly BoosterType[] All;

		public const bool IsMagicWandShown = true;

		private static readonly BoosterType[] ShownWhenEnabled;

		public static bool IsFeatureEnabled { get; private set; }

		public static bool IsFeatureFlagApplied { get; private set; }

		public static BoosterType[] Shown => null;

		public static event Action OnFeatureEnabledChanged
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

		public static void ApplyFeatureFlagAtStartup()
		{
		}

		private static bool ApplyPendingFeatureFlag(string safePoint)
		{
			return false;
		}

		private static bool TryApplyKnownFeatureFlag(string at)
		{
			return false;
		}

		public static bool IsShown(this BoosterType type)
		{
			return false;
		}

		public static bool IsArmed(this BoosterType type)
		{
			return false;
		}

		public static string ToCurrency(this BoosterType type)
		{
			return null;
		}

		public static string ToParameter(this BoosterType type)
		{
			return null;
		}

		public static CurrencyType ToCurrencyType(this BoosterType type)
		{
			return default(CurrencyType);
		}

		public static string ToAnalyticsName(this BoosterType type)
		{
			return null;
		}

		public static bool TryParseConfigName(string name, out BoosterType type)
		{
			type = default(BoosterType);
			return false;
		}

		public static string ToLocalizationKey(this BoosterType type)
		{
			return null;
		}

		public static string ToClickedActionType(this BoosterType type)
		{
			return null;
		}

		public static string ToUsedActionType(this BoosterType type)
		{
			return null;
		}

		public static string ToBoughtActionType(this BoosterType type)
		{
			return null;
		}

		public static string ToAdBoughtActionType(this BoosterType type)
		{
			return null;
		}
	}
}
