using UnityEngine;

namespace TidyRoom.Core.Graphics.Outline
{
	public class OutlineComposite : MonoBehaviour
	{
		private const string MaterialResource = "OutlineComposite";

		private Color _color;

		private float _thickness;

		public static OutlineComposite Create(Transform parent)
		{
			return null;
		}

		public void SetSorting(int sortingLayerId, int sortingOrder)
		{
		}

		public void SetLook(Color color, float thickness)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private static Mesh CreateQuad()
		{
			return null;
		}
	}
}
