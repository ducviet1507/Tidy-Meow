using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using TidyRoom.Core.Units;
using UnityEngine;

namespace TidyRoom.Scenes.Start.Context
{
	public static class ApplicationContext
	{
		public static ApplicationContextController Controller;

		public static CancellationTokenSource ApplicationContextCancellationTokenSource;

		private static readonly ManagerContainer<IManagerUnit> Managers;

		public static bool IsActive { get; private set; }

		private static bool SessionInitialized { get; set; }

		public static event Action OnBindComplete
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

		public static void Add<T>(T managerUnit) where T : IManagerUnit
		{
		}

		public static T Get<T>(ManagerId managerId) where T : IManagerUnit
		{
			return default(T);
		}

		public static void BindAll()
		{
		}

		public static void InitializeAll()
		{
		}

		public static void InitializeSession()
		{
		}

		public static void Clear()
		{
		}

		public static void ManualUpdate()
		{
		}

		public static void ManualPreUpdate()
		{
		}

		public static Coroutine ManualStartCoroutine(IEnumerator routine)
		{
			return null;
		}

		public static void ManualStopCoroutine(Coroutine routine)
		{
		}
	}
}
