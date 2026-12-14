using System;
using System.Runtime.CompilerServices;
using TidyRoom.Analytics;
using TidyRoom.Core.Lives;

namespace TidyRoom.Core.Managers
{
	public class LivesHelper
	{
		private bool _hasActiveInfiniteLives;

		private int _lifeAmountToAdd;

		private int _remainingSeconds;

		private TimeSpan _timeSpan;

		private readonly SaveManager _saveManager;

		private readonly RemoteConfigManager _remoteConfigManager;

		private readonly AnalyticsManager _analyticsManager;

		private ConfigData ConfigData => null;

		private LivesData LivesData => null;

		public int MaxLifeAmount => 0;

		public bool HasMaxLifeAmountOverride => false;

		public int DeltaLives { get; private set; }

		public int DeltaInfiniteLivesMinutes { get; private set; }

		public static event Action OnClaimInfiniteLives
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

		public static event Action OnClaimLives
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

		public static event Action<int> OnLivesSet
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

		public void ClaimInfiniteLives(int minutes)
		{
		}

		public void ClaimLives(int amount)
		{
		}

		public void AddInfiniteLives(int minutes, EarnSourceType earnSourceType, string sourceDetail = "")
		{
		}

		public int SetLifeAmount(int amount, string reason = "Set")
		{
			return 0;
		}

		public void IncreaseLifeAmount(int amount)
		{
		}

		public void DecreaseLifeAmount(int amount)
		{
		}

		private void UpdateLifeTimer()
		{
		}

		public void ManualUpdate()
		{
		}

		public int GetLifeAmount()
		{
			return 0;
		}

		public int GetSignedLifeAmount()
		{
			return 0;
		}

		public bool HasLife()
		{
			return false;
		}

		public int GetLifeTimer()
		{
			return 0;
		}

		public DateTime GetNextLifeTime()
		{
			return default(DateTime);
		}

		public DateTime GetFullLifeTime()
		{
			return default(DateTime);
		}

		public void RefillLives()
		{
		}

		public void SetMaxLifeAmountOverride(int amount)
		{
		}

		public void RestoreMaxLifeAmountOverride(int amount)
		{
		}

		public void ClearMaxLifeAmountOverride()
		{
		}

		public int GetInfiniteLifeTimer()
		{
			return 0;
		}

		public bool HasInfiniteLife()
		{
			return false;
		}

		public void ClaimAll()
		{
		}
	}
}
