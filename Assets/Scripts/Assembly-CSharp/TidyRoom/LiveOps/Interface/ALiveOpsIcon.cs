using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace TidyRoom.LiveOps.Interface
{
	public abstract class ALiveOpsIcon : MonoBehaviour
	{
		public event Action<bool> OnIconVisibilityChanged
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

		public virtual void EnableIcon()
		{
		}

		public virtual void DisableIcon()
		{
		}

		public abstract void SetupIcon();
	}
}
