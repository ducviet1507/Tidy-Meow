using System.Collections.Generic;
using System.Reflection;

namespace TidyRoom.Core.Managers
{
	[Obfuscation(Exclude = true)]
	public class ABTestDataModel
	{
		public List<ABTestData> ABTests { get; set; }
	}
}
