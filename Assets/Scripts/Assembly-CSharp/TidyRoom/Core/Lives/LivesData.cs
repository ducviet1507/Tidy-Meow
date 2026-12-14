using System;

namespace TidyRoom.Core.Lives
{
	[Serializable]
	public class LivesData
	{
		public int LifeAmount;

		public DateTime LastLifeTimerStartTime;

		public DateTime InfiniteLifeTimerEndTime;

		public int MaxLifeAmountOverride;

		public LivesData(int lifeAmount, DateTime lastLifeTimerStartTime, DateTime infiniteLifeTimerEndTime)
		{
		}

		public LivesData()
		{
		}

		public void SetLifeAmount(int amount)
		{
		}

		public void IncreaseLifeAmount(int amount)
		{
		}

		public void DecreaseLifeAmount(int amount)
		{
		}

		public void SetLastLifeTimerStartTime(DateTime time)
		{
		}

		public void SetInfiniteLifeTimerEndTime(DateTime time)
		{
		}

		public void SetMaxLifeAmountOverride(int amount)
		{
		}
	}
}
