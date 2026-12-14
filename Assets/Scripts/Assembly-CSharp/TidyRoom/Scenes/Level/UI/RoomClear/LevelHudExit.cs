using System;
using DG.Tweening;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.RoomClear
{
	public class LevelHudExit : MonoBehaviour
	{
		[Serializable]
		public class Element
		{
			public Transform Target;

			public Vector2 Direction;
		}

		[SerializeField]
		private Element[] elements;

		private Vector3[] _startPositions;

		private Sequence _sequence;

		public Sequence Exit(float duration, Ease ease, float overshoot, float distance, float stagger)
		{
			return null;
		}

		public void Restore()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
