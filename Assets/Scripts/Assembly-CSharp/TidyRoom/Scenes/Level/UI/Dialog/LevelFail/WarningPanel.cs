using System.Collections.Generic;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Dialog.LevelFail
{
	public class WarningPanel : MonoBehaviour
	{
		[SerializeField]
		private Transform root;

		[SerializeField]
		private Transform[] warningPanelRoots;

		[SerializeField]
		private Transform[] warningsPageRoots;

		[SerializeField]
		private GameObject lifeWarningIconPrefab;

		private readonly float[] WarningIconSizes;

		public const int Lose = 0;

		public const int Quit = 1;

		private int _currentPage;

		public void ShowWarningIcons(bool isInstant = false)
		{
		}

		public int Init(int origin)
		{
			return 0;
		}

		private List<List<WarningType>> SeperateWarningsIntoPages(List<WarningType> warnings, int origin)
		{
			return null;
		}

		private void ShowWarnings(Transform parent, List<WarningType> warnings, int origin)
		{
		}

		private void ShowLifeWarning(Transform parent)
		{
		}

		private int GetWarningTypePageId(WarningType warningType, int origin)
		{
			return 0;
		}

		private int GetWarningTypePagePriority(WarningType warningType, int origin)
		{
			return 0;
		}
	}
}
