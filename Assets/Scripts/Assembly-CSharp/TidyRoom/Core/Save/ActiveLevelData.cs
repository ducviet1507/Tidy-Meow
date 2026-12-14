using System;
using System.Collections.Generic;
using TidyRoom.Analytics;
using TidyRoom.Scenes.Level.Data;
using TidyRoom.Scenes.Level.Managers;

namespace TidyRoom.Core.Save
{
	[Serializable]
	public class ActiveLevelData
	{
		public bool IsDebug;

		public bool IsLeagueLevel;

		public int? LoopCount;

		public int? FlipMask;

		public int UID;

		public string Name;

		public string Source;

		public int Index;

		public int Number;

		public LevelDifficulty Difficulty;

		public FailReason FailReason;

		public bool IsTimerActive;

		public float TimeInitial;

		public float TimeLeft;

		public float TimeSpent;

		public int ExpectedMatchCount;

		public long TimestampID;

		public int EgoTimeoutSeenCount;

		public int EgoTimeoutUseCount;

		public int EgoTrayFullSeenCount;

		public int EgoTrayFullUseCount;

		public int EgoTrayFullMovedCount;

		public int EgoClearAllUseCount;

		public int MagnifierBoosterUsed;

		public int MagnifierBoosterBought;

		public int MagicHandBoosterUsed;

		public int MagicHandBoosterBought;

		public int MagicWandBoosterUsed;

		public int MagicWandBoosterBought;

		public int MagnifierBoosterAdBought;

		public int MagicHandBoosterAdBought;

		public int MagicWandBoosterAdBought;

		public int FreeEgoUseCount;

		public int OfferEgoUseCount;

		public int AdEgoUseCount;

		public int AdEgoSeenCount;

		public int FillAdWatchedCount;

		public int BasketAdWatchedCount;

		public int TrayAdWatchedCount;

		public int TryCount;

		public bool IsSavedLevel;

		public int ResumeCount;

		public int MoveMadeInLevel;

		public int MatchMadeInLevel;

		public int ItemPlaceCount;

		public int RemainingItemCount;

		public int EmptySpaceCount;

		public int InitialBasketCount;

		public int CompletedBasketCount;

		public int CollectedItemCount;

		public List<string> BasketEntries;

		public int LastBasketEntryTime;

		public int BasketFillTapCount;

		public List<DetailedLevelActionEntry> DetailedLevelActionEntries;

		public List<int> EligibleLiveOpsList;

		public List<int> EligibleSpecialOfferList;

		public DateTime LevelStartTime;

		public ActiveLevelState State;

		public void Load(bool isDebug, bool isLoopingLevel, int index, int number, string name, string source, int uid, LevelDifficulty difficulty, bool isTimerActive, float timeLeft, int? loopCount = null, int? flipMask = null)
		{
		}

		public void Reset()
		{
		}

		public void RegisterBasketFillTap()
		{
		}

		public void RegisterBasketFill(int itemType, BasketFillSource source, float playTime)
		{
		}

		public void RegisterBasketUnlock(int basketIndex, BasketUnlockPayment payment, float playTime)
		{
		}

		private int TakeBasketEntryGap(float playTime)
		{
			return 0;
		}

		public static string FormatBasketFill(int itemType, int gap, int items, BasketFillSource source)
		{
			return null;
		}

		public static string FormatBasketUnlock(int basketIndex, int gap, BasketUnlockPayment payment)
		{
			return null;
		}

		public static List<string> PackBasketEntries(List<string> entries, int maxLength)
		{
			return null;
		}

		public void Start(LevelManager levelManager, AnalyticsManager analyticsManager)
		{
		}

		public void Resume(LevelManager levelManager, AnalyticsManager analyticsManager)
		{
		}

		public void Kill(AnalyticsManager analyticsManager)
		{
		}

		public void Win(LevelManager levelManager, AnalyticsManager analyticsManager)
		{
		}

		public void Fail(LevelManager levelManager, AnalyticsManager analyticsManager, FailReason failReason, bool sendAnalytics = true)
		{
		}

		public void Lose(LevelManager levelManager, AnalyticsManager analyticsManager)
		{
		}

		public void Quit(LevelManager levelManager, AnalyticsManager analyticsManager)
		{
		}

		private void SyncRuntimeStats(LevelManager levelManager)
		{
		}

		public string GetDetailedLevelActionEntriesString()
		{
			return null;
		}

		private DetailedLevelActionEntriesInfo ToDetailedLevelActionEntriesInfo()
		{
			return default(DetailedLevelActionEntriesInfo);
		}

		public void SendAnalyticEvents(AnalyticsManager analyticsManager)
		{
		}

		public void SendProgressionEvent(AnalyticsManager analyticsManager)
		{
		}

		public Dictionary<string, object> GetLevelStartParameters()
		{
			return null;
		}

		public Dictionary<string, object> GetLevelResumeParameters()
		{
			return null;
		}

		private string GetGameplayStats()
		{
			return null;
		}

		private string GetAdStats()
		{
			return null;
		}

		public void RegisterInGameAdWatched(InGameAdType adType)
		{
		}

		public Dictionary<string, object> GetLevelEndParameters()
		{
			return null;
		}

		public static ProgressionStatus ToProgressionStatus(ActiveLevelState levelState)
		{
			return default(ProgressionStatus);
		}
	}
}
