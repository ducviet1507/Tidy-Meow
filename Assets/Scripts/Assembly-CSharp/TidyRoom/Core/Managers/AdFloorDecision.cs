namespace TidyRoom.Core.Managers
{
	public readonly struct AdFloorDecision
	{
		public enum Kinds
		{
			Floor = 0,
			Unfloored = 1,
			Park = 2
		}

		public const double MaxFloorEcpm = 10000.0;

		public const double MinFloorEcpm = 0.01;

		public readonly Kinds Kind;

		public readonly double Floor;

		public readonly double Anchor;

		public readonly string Note;

		public readonly double ParkSeconds;

		private AdFloorDecision(Kinds kind, double floor, double anchor, string note, double parkSeconds)
		{
			Kind = default(Kinds);
			Floor = 0.0;
			Anchor = 0.0;
			Note = null;
			ParkSeconds = 0.0;
		}

		public static AdFloorDecision Floored(double floor, double anchor, string note)
		{
			return default(AdFloorDecision);
		}

		public static AdFloorDecision Unfloored(string note)
		{
			return default(AdFloorDecision);
		}

		public static AdFloorDecision Park(double seconds, string reason)
		{
			return default(AdFloorDecision);
		}

		public override string ToString()
		{
			return null;
		}
	}
}
