using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TidyRoom.Core.Managers
{
	public sealed class AdFloorScriptConfig
	{
		public string Name;

		public string Sha256;

		public JToken Params;

		[JsonIgnore]
		public string ParamsJson;

		public string Hash16 => null;

		public string Hash8 => null;

		public string FileName => null;

		public static AdFloorScriptConfig Validate(AdFloorScriptConfig script)
		{
			return null;
		}
	}
}
