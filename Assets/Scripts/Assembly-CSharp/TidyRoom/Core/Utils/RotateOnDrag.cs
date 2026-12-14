using UnityEngine;

namespace TidyRoom.Core.Utils
{
	public class RotateOnDrag : MonoBehaviour
	{
		private float _lastTapTime;

		private const float DoubleTapThreshold = 0.5f;

		private int _currentAngleIndex;

		private readonly Vector3[] _predefinedAngles;

		public void Update()
		{
		}
	}
}
