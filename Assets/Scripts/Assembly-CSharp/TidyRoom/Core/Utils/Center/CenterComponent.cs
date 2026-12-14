using System.Collections.Generic;
using UnityEngine;

namespace TidyRoom.Core.Utils.Center
{
	public class CenterComponent : MonoBehaviour
	{
		[SerializeField]
		private bool _centerOnAwake;

		[SerializeField]
		private bool _includeInactive;

		[SerializeField]
		private float _spacing;

		private bool _isCentering;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		[ContextMenu("Center")]
		public void Center()
		{
		}

		public void Center(bool includeInactive)
		{
		}

		private void LayoutChildren(bool includeInactive)
		{
		}

		private void OnTextChanged(Object obj)
		{
		}

		private void EncapsulateChildSize(Dictionary<Transform, Vector2> sizeByChild, Transform target, Bounds rendererLocalBounds)
		{
		}

		private Vector2 GetSizeInParent(Transform rendererTransform, Bounds rendererLocalBounds)
		{
			return default(Vector2);
		}

		private Transform GetDirectChild(Transform target)
		{
			return null;
		}
	}
}
