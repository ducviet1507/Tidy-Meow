using UnityEngine;

namespace TidyRoom.Core.UI.Common.Scroll
{
	public class ScrollElement : MonoBehaviour
	{
		public int Priority;

		public Transform BottomPoint;

		public Transform RightPoint;

		public float GetHeight()
		{
			return 0f;
		}

		public float GetWidth()
		{
			return 0f;
		}
	}
}
