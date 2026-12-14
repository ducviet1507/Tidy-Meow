using UnityEngine;

namespace TidyRoom.Core.UI.Common
{
	public class LateRewardSpinner : MonoBehaviour
	{
		[SerializeField]
		private GameObject[] content;

		[SerializeField]
		private GameObject spinner;

		private bool[] _contentActive;

		public bool IsShowing => false;

		public Transform ButtonVisual => null;

		public void Show()
		{
		}

		public void Hide()
		{
		}
	}
}
