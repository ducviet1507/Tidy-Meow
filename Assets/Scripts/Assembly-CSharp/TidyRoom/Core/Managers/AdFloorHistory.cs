using System.Collections.Generic;

namespace TidyRoom.Core.Managers
{
	internal sealed class AdFloorHistory
	{
		public readonly struct Entry
		{
			public readonly double Ecpm;

			public readonly string Precision;

			public readonly long UnixSeconds;

			public bool IsExact => false;

			public Entry(double ecpm, string precision, long unixSeconds)
			{
				Ecpm = 0.0;
				Precision = null;
				UnixSeconds = 0L;
			}
		}

		public const string ExactPrecision = "exact";

		private readonly string _key;

		private List<Entry> _entries;

		public IReadOnlyList<Entry> Entries => null;

		public int ExactCount => 0;

		public AdFloorHistory(bool isRewarded)
		{
		}

		public void Add(double ecpm, string precision, int limit)
		{
		}

		public double? GetExactMedian(int count)
		{
			return null;
		}

		private List<Entry> Load()
		{
			return null;
		}

		public string Describe()
		{
			return null;
		}
	}
}
