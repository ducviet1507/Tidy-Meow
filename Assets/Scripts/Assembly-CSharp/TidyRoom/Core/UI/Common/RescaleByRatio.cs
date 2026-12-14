using UnityEngine;

namespace TidyRoom.Core.UI.Common
{
	public class RescaleByRatio : MonoBehaviour
	{
		[SerializeField]
		private Transform Target;

		[SerializeField]
		private float ReferenceHeight;

		[SerializeField]
		private float DefaultRatio;

		[SerializeField]
		private bool ScaleOnWiderDevices;

		[SerializeField]
		private bool EnvelopeScreen;

		private Vector3? _initialScale;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}
	}
}
