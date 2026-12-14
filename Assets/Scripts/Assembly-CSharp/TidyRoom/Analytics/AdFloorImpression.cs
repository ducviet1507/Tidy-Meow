namespace TidyRoom.Analytics
{
	public sealed class AdFloorImpression
	{
		public readonly int Slot;

		public readonly double Floor;

		public readonly double Anchor;

		public readonly double LoadedEcpm;

		public readonly string Script;

		public readonly string ScriptHash;

		public readonly int Trial;

		public readonly string LoadId;

		public readonly AdFloorLoad Load;

		public AdFloorImpression(int slot, double floor, double anchor, double loadedEcpm, string script, string scriptHash, int trial, string loadId, AdFloorLoad load)
		{
		}
	}
}
