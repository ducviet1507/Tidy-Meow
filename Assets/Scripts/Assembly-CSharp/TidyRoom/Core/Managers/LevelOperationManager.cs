using System;
using System.Runtime.CompilerServices;
using TidyRoom.Core.Units;

namespace TidyRoom.Core.Managers
{
	public class LevelOperationManager : IManagerUnit
	{
		private int[] _activeOperations;

		public int Id => 0;

		public event Action<int> OnOperationFinished
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		public void Reset()
		{
		}

		public void Start(int operationId)
		{
		}

		public void Finish(int operationId)
		{
		}

		public bool HasAnyOperation()
		{
			return false;
		}

		public bool HasNoOperation()
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}

		public bool HasOperation(int operationId)
		{
			return false;
		}

		public bool HasOperations(int[] operations)
		{
			return false;
		}
	}
}
