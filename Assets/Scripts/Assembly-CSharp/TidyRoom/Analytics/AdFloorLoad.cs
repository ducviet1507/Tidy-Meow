namespace TidyRoom.Analytics
{
	public sealed class AdFloorLoad
	{
		public readonly string LoadId;

		public readonly bool IsRewarded;

		public readonly int Slot;

		public readonly string AdUnit;

		public readonly double Floor;

		public readonly double Anchor;

		public readonly double BestReady;

		public readonly string Note;

		public readonly int Trial;

		public readonly string Script;

		public readonly string ScriptHash;

		public readonly long RequestMs;

		public readonly double RequestClock;

		public bool IsAnswered;

		public long AnswerMs;

		public AdFloorLoad(bool isRewarded, int slot, string adUnit, double floor, double anchor, double bestReady, string note, int trial, string script, string scriptHash)
		{
		}
	}
}
