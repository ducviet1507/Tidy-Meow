using System;
using UnityEngine;

namespace TidyRoom.Core.UI.Common.NoNetwork
{
	public class RoomArtOfflineDialog : BaseDialog
	{
		[SerializeField]
		private float localZ;

		private Action _onRetry;

		private Action _onHome;

		public void Show(Action onRetry, Action onHome)
		{
		}

		public void OnRetryClicked()
		{
		}

		public void OnHomeClicked()
		{
		}

		private void Choose(Action choice)
		{
		}
	}
}
