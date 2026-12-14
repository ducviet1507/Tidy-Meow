using Newtonsoft.Json;

namespace TidyRoom.Core.Managers
{
	public sealed class AdFloorSlotConfig
	{
		public double[] Band;

		[JsonProperty("iOS")]
		public string IOS;

		public string Android;
	}
}
