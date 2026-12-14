using System.Collections.Generic;

namespace TidyRoom.Core.Units
{
	public class ManagerContainer<T> where T : IManagerUnit
	{
		private readonly T[] Managers;

		private readonly List<IPreTickingUnit> PreTickingManagers;

		private readonly List<ITickingUnit> TickingManagers;

		public ManagerContainer(int count)
		{
		}

		public void Add(T managerUnit)
		{
		}

		public T2 Get<T2>(int managerId) where T2 : T
		{
			return default(T2);
		}

		public void BindAll()
		{
		}

		public void InitializeAll()
		{
		}

		public void ManualPreUpdate()
		{
		}

		public void ManualUpdate()
		{
		}

		public void Clear()
		{
		}
	}
}
