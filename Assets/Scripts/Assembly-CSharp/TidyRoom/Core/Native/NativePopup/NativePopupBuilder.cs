using System;
using System.Collections.Generic;

namespace TidyRoom.Core.Native.NativePopup
{
	public class NativePopupBuilder
	{
		private const string LogTag = "[NativePopupBuilder]";

		private string _title;

		private string _message;

		private string _buttonText;

		private Action _onButtonClicked;

		private List<ClickableTextRange> _clickableRanges;

		public NativePopupBuilder SetTitle(string title)
		{
			return null;
		}

		public NativePopupBuilder SetMessage(string message)
		{
			return null;
		}

		public NativePopupBuilder SetButtonText(string buttonText)
		{
			return null;
		}

		public NativePopupBuilder SetOnButtonClicked(Action onButtonClicked)
		{
			return null;
		}

		public NativePopupBuilder AddClickableTag(string tag, Action onClick)
		{
			return null;
		}

		public NativePopupBuilder AddClickableTextAtIndex(int startIndex, int endIndex, Action onClick)
		{
			return null;
		}

		public void Show()
		{
		}
	}
}
