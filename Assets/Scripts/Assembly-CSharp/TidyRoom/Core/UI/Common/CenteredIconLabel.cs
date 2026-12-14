using TMPro;
using UnityEngine;

namespace TidyRoom.Core.UI.Common
{
	public class CenteredIconLabel : MonoBehaviour
	{
		[SerializeField]
		private SpriteRenderer icon;

		[SerializeField]
		private TMP_Text label;

		[Tooltip("Space between the icon and the label's first letter.")]
		[SerializeField]
		private float gap;

		[Tooltip("Horizontal centre of the icon and label group, in their parent's space.")]
		[SerializeField]
		private float centerX;

		[Tooltip("Moves the icon up (positive) or down from the middle of the label's letters.")]
		[SerializeField]
		private float verticalOffset;

		[Tooltip("Puts the icon after the label instead of before it. Right-to-left languages mirror this.")]
		[SerializeField]
		private bool iconAfterLabel;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnLocalize()
		{
		}

		private void OnTextChanged(Object obj)
		{
		}

		private void Layout()
		{
		}
	}
}
