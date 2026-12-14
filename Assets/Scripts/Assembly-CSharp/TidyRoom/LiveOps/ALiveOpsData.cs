using System;
using System.Reflection;
using Proto.TidyRoom.Backend;

namespace TidyRoom.LiveOps
{
	[Obfuscation(Exclude = true)]
	public abstract class ALiveOpsData
	{
		public long LiveOpsId { get; }

		public DateTime StartTime { get; }

		public DateTime EndTime { get; }

		public bool IsPermanent { get; }

		public abstract LiveOpsType Type { get; }

		public ALiveOpsData(Proto.TidyRoom.Backend.LiveOps data)
		{
		}

		public ALiveOpsData(ALiveOpsDataModel dataModel)
		{
		}

		public bool IsActive()
		{
			return false;
		}

		public abstract void ParseConfig(string configData);

		public abstract void Load();
	}
}
