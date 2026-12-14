using System.Reflection;
using UnityEngine;

namespace TidyRoom.Core.Native.NativePopup
{
	[Obfuscation(Exclude = true)]
	public class NativeMessageReceiver : MonoBehaviour
	{
		private void OnNativePopupButtonClicked(string message)
		{
		}

		private void OnClickableTextClicked(string clickableId)
		{
		}
	}
}
