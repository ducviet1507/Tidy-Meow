using System;
using TidyRoom.Core.UI;
using UnityEngine;

namespace TidyRoom.Scenes.Home.UI.PreLevel
{
	public class DialogRewardTag : MonoBehaviour
	{
		[SerializeField]
		private CountdownTimer timer;

		[SerializeField]
		private GameObject boosterVacuumIcon;

		[SerializeField]
		private GameObject boosterShuffleIcon;

		[SerializeField]
		private GameObject boosterFreezeIcon;

		[SerializeField]
		private GameObject boosterPainterIcon;

		[SerializeField]
		private GameObject bottomHoleRoot;

		[SerializeField]
		private GameObject bottomFlatRoot;

		public void Init(DateTime endTime)
		{
		}

		public void SetBottomSprite(bool isLast)
		{
		}
	}
}
