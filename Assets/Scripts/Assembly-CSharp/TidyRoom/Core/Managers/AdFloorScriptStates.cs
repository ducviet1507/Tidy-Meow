using System;
using System.Runtime.CompilerServices;

namespace TidyRoom.Core.Managers
{
	public sealed class AdFloorScriptStates
	{
		private sealed class Entry
		{
			public bool IsLoaded;

			public bool IsDirty;

			public string Name;

			public string Sha256;

			public long UserId;

			public string Json;
		}

		private const string LogTag = "[AdFloorScriptStates]";

		public const string DefaultPrefix = "AD_FLOOR_SCRIPT_STATE";

		public const double SaveIntervalSeconds = 30.0;

		public static readonly AdFloorScriptStates Game;

		private readonly string _prefix;

		private readonly Entry _rewarded;

		private readonly Entry _interstitial;

		private long _lastSaveTimestamp;

		private bool _hasSaved;

		public bool IsDirty => false;

		public double SecondsUntilSaveDue => 0.0;

		public event Action OnCleared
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

		public AdFloorScriptStates(string prefix)
		{
		}

		private string Key(bool isRewarded)
		{
			return null;
		}

		private string OwnerKey(bool isRewarded)
		{
			return null;
		}

		public string Get(bool isRewarded, AdFloorScript script, long userId)
		{
			return null;
		}

		public bool IsOtherAccounts(bool isRewarded, long userId)
		{
			return false;
		}

		private static bool IsOtherAccounts(Entry entry, long userId)
		{
			return false;
		}

		public bool Set(bool isRewarded, AdFloorScript script, long userId, string stateJson)
		{
			return false;
		}

		public bool Update(bool isRewarded, AdFloorScript script, long userId, AdFloorScriptInput input, string paramsJson, Random random, AdFloorUpdateEvent updateEvent, double budgetMs, out string newStateJson, out string error)
		{
			newStateJson = null;
			error = null;
			return false;
		}

		public void Flush()
		{
		}

		public void Clear()
		{
		}

		public (string, string, long, string) Describe(bool isRewarded)
		{
			return default((string, string, long, string));
		}

		public static int ByteCount(string json)
		{
			return 0;
		}

		private Entry Of(bool isRewarded)
		{
			return null;
		}

		private void ClearIfOtherUser(long userId)
		{
		}
	}
}
