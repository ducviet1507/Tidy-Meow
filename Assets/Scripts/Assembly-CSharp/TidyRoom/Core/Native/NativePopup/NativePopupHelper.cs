using System;
using System.Collections.Generic;

namespace TidyRoom.Core.Native.NativePopup
{
	public static class NativePopupHelper
	{
		private static Action _onButtonClickedCallback;

		private static Dictionary<int, Action> _clickableTextCallbacks;

		public static void ShowPopup(string title, string message, string buttonText = "OK", Action onButtonClicked = null)
		{
		}

		public static void ShowPopupWithClickableText(string title, string message, List<ClickableTextRange> clickableRanges, string buttonText = "OK", Action onButtonClicked = null)
		{
		}

		private static string SerializeClickableRanges(List<ClickableTextRange> ranges)
		{
			return null;
		}

		private static void ShowAndroidPopup(string title, string message, string buttonText, Action onButtonClicked)
		{
		}

		private static void ShowAndroidPopupWithClickableText(string title, string message, List<ClickableTextRange> clickableRanges, string buttonText, Action onButtonClicked)
		{
		}

		public static void OnNativePopupButtonClicked()
		{
		}

		public static void OnClickableTextClicked(string clickableId)
		{
		}
	}
}
