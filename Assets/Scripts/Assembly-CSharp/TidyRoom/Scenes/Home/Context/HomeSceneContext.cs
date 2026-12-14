using System;
using System.Collections;
using System.Runtime.CompilerServices;
using TidyRoom.Core.Units;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Context
{
	public class HomeSceneContext : IManagerUnit, IPreTickingUnit, ITickingUnit, IInitializableUnit
	{
		private static readonly ManagerContainer<IManagerUnit> Managers;

		public int Id => 0;

		public static bool IsActive { get; private set; }

		public static HomeSceneContextController Controller { get; private set; }

		public event Action OnActivate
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

		public void ManualUpdate()
		{
		}

		public void ManualPreUpdate()
		{
		}

		public void Initialize()
		{
		}

		private static void Add<T>(T managerUnit) where T : IManagerUnit
		{
		}

		public static T Get<T>(HomeSceneManagerId sceneManagerId) where T : IManagerUnit
		{
			return default(T);
		}

		public void Activate(HomeSceneContextController controller)
		{
		}

		public void Deactivate()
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
