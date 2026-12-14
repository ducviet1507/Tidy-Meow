using System;
using System.Runtime.CompilerServices;
using TidyRoom.Core;
using TidyRoom.Core.Units;

namespace TidyRoom.Managers
{
	public class AppManager : IManagerUnit, IInitializableUnit
	{
		public readonly VersionHelper VersionHelper;

		public int Id => 0;

		public event Action OnApplicationQuit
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

		public event Action OnApplicationStart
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

		public event Action OnApplicationPause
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

		public event Action OnApplicationResume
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

		public event Action OnApplicationFocusIn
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

		public event Action OnApplicationFocusOut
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

		private void SetInstallDate()
		{
		}

		public void ApplicationPause()
		{
		}

		public void ApplicationResumed()
		{
		}

		public void ApplicationFocusIn()
		{
		}

		public void ApplicationFocusOut()
		{
		}

		public void Start()
		{
		}

		public void Clear()
		{
		}

		public void Initialize()
		{
		}

		public void RestartApplication()
		{
		}
	}
}
