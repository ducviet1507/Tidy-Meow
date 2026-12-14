using System;
using System.Collections.Generic;
using TidyRoom.Core.Interfaces;
using TidyRoom.Core.UI.Common;
using TidyRoom.Core.Units;
using TidyRoom.Scenes.Home.UI;
using TidyRoom.Scenes.Level.UI;
using UnityEngine;

namespace TidyRoom.Core.Managers
{
	public class DialogManager : IManagerUnit
	{
		private const string LogTag = "[DialogManager]";

		public LevelSceneDialogAssets LevelSceneDialogAssets;

		public HomeSceneDialogAssets HomeSceneDialogAssets;

		public CommonDialogAssets CommonDialogAssets;

		private static readonly Dictionary<Type, IDialog> Dialogs;

		private static readonly Stack<IDialog> ActiveDialogs;

		public const float DialogLocalZ = 3f;

		public const float DefaultAspectRatio = 0.46220303f;

		public int Id => 0;

		public void Bind()
		{
		}

		private void SetLevelScene()
		{
		}

		private void SetHomeScene()
		{
		}

		public void Clear()
		{
		}

		public static T InstantiateDialog<T>(T asset, bool discardCache = false) where T : MonoBehaviour, IDialog
		{
			return null;
		}

		public static T InstantiateUncachedDialog<T>(T asset) where T : MonoBehaviour, IDialog
		{
			return null;
		}

		public static void AddToActiveDialogs(IDialog dialog)
		{
		}

		public static bool IsDialogActive()
		{
			return false;
		}

		public static void RemoveFromActiveDialogs(IDialog dialog)
		{
		}

		public static void CheckActiveUIDialogs()
		{
		}

		public static IDialog GetActiveDialog()
		{
			return null;
		}

		public static void CloseLastDialog()
		{
		}

		public static void ClearAllDialogs(bool clearDialogStack = false)
		{
		}

		public static void CloseDialog(IDialog dialog)
		{
		}

		public static void RemoveFromCachedDialogs(IDialog dialog)
		{
		}
	}
}
