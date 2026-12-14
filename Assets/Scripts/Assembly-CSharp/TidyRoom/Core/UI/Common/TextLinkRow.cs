using System;
using TMPro;
using UnityEngine;

namespace TidyRoom.Core.UI.Common
{
	public class TextLinkRow : MonoBehaviour
	{
		[Serializable]
		private struct Link
		{
			[Tooltip("Direct child of the row; moved along x. Not scaled: it is the button's press-scale target.")]
			public Transform Root;

			[Tooltip("Below a child of Root; that child is scaled down when the row doesn't fit.")]
			public TextMeshPro Text;

			[Tooltip("The link's tap area, on Root; resized to the text width plus the gap.")]
			public BoxCollider Collider;
		}

		private const float TextBoxPadding = 0.01f;

		[SerializeField]
		private Link[] links;

		[Tooltip("Space between two links' visible texts, in the row's local units.")]
		[SerializeField]
		private float gap;

		[Tooltip("Space kept free on each side of the screen, in world units. The row scales down when it doesn't fit.")]
		[SerializeField]
		private float screenMargin;

		private Transform[] _contents;

		private Vector3[] _defaultContentScales;

		private float[] _defaultRootScales;

		private string[] _laidOutTexts;

		private TMP_FontAsset[] _laidOutFonts;

		private float _laidOutScreenWidth;

		private float _laidOutRowScale;

		private float[] _widths;

		private float[] _centers;

		private float[] _contentOffsets;

		private bool _isDirty;

		private void Awake()
		{
		}

		private static Transform ChildOfRootHolding(Link link)
		{
			return null;
		}

		private void OnEnable()
		{
		}

		private void OnValidate()
		{
		}

		private void LateUpdate()
		{
		}

		private bool HasInputChanged()
		{
			return false;
		}

		private void Layout()
		{
		}

		private void MeasureLink(int index)
		{
		}

		private static bool HasVisibleCharacters(TMP_Text text)
		{
			return false;
		}

		private void PlaceLink(int index, float centerX, float fit)
		{
		}
	}
}
