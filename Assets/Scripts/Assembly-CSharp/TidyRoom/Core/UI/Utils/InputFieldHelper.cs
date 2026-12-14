using TMPro;
using UnityEngine;

namespace TidyRoom.Core.UI.Utils
{
	[RequireComponent(typeof(TMP_InputField))]
	public class InputFieldHelper : MonoBehaviour
	{
		private TMP_InputField _inputField;

		private string _oldValue;

		private void Awake()
		{
		}

		public void OnSelect()
		{
		}

		public void OnDeselect()
		{
		}
	}
}
