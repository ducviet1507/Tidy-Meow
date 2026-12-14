using System;
using System.Runtime.CompilerServices;
using TidyRoom.Core.Managers;

namespace TidyRoom.Core.Flow
{
	public abstract class FlowAction
	{
		public const int First = 0;

		public const int Last = 1;

		public const int Interrupt = 2;

		public abstract GameSceneType SceneType { get; }

		public abstract bool AllowMultiple { get; }

		public virtual int Type => 0;

		public event Action OnComplete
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

		public virtual void Kill()
		{
		}

		public virtual void Complete()
		{
		}

		public abstract void Execute();
	}
}
