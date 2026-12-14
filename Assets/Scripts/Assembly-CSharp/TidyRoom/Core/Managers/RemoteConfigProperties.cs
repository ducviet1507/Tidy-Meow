using System.Collections.Generic;
using Proto.TidyRoom.Backend;

namespace TidyRoom.Core.Managers
{
	public class RemoteConfigProperties
	{
		public string Value;

		public List<Condition> Conditions;

		public bool DynamicChange;
	}
}
