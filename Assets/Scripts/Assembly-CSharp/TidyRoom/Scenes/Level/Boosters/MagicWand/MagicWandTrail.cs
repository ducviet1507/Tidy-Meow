using System;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Boosters.MagicWand
{
	public abstract class MagicWandTrail : MonoBehaviour
	{
		public abstract bool IsAlive { get; }

		public abstract void Init();

		public abstract void Begin();

		public abstract void End();

		public abstract void Kill();

		public virtual void AddPathPoints(Func<float, Vector3> path, float from, float to)
		{
		}

		public virtual void SetWidthScale(float scale)
		{
		}
	}
}
