namespace TidyRoom.Core.Managers
{
	public sealed class AdFloorUpdateEvent
	{
		public const string Filled = "filled";

		public const string Rejected = "rejected";

		public const string Shown = "shown";

		public const string Purchase = "purchase";

		public string Type;

		public long AtMs;

		public int Slot;

		public double Floor;

		public int Trial;

		public string LoadId;

		public long RequestMs;

		public long AnswerMs;

		public double Ecpm;

		public string Network;

		public string Code;

		public string ToJson()
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
