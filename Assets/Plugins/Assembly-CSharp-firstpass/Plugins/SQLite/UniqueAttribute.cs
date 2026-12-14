using System;

namespace Plugins.SQLite
{
	[AttributeUsage(AttributeTargets.Property)]
	public class UniqueAttribute : IndexedAttribute
	{
		public override bool Unique
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public UniqueAttribute()
		{
		}

		public UniqueAttribute(string name, int order)
		{
		}
	}
}
