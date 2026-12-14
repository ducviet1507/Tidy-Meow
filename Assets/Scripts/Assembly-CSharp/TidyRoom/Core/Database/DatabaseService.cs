using TidyRoom.Core.Units;

namespace TidyRoom.Core.Database
{
	public class DatabaseService : IManagerUnit, ITickingUnit
	{
		public readonly KeyValuesDAO KeyValuesDAO;

		public int Id => 0;

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		public void CloseDatabase()
		{
		}

		public void InitializeDatabase()
		{
		}

		public void ManualUpdate()
		{
		}
	}
}
