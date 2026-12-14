using System.Collections.Generic;

namespace TidyRoom.Analytics
{
	public sealed class AdImpressionContext
	{
		public readonly string Slot;

		public readonly string Placement;

		public readonly IReadOnlyDictionary<string, object> StandardParameters;

		public readonly AdFloorImpression Floor;

		public AdImpressionContext(string slot, string placement, IReadOnlyDictionary<string, object> standardParameters, AdFloorImpression floor = null)
		{
		}
	}
}
