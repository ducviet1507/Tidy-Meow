using System;

namespace TidyRoom.Core.Native.NativePopup
{
	public class ClickableTextRange
	{
		public int StartIndex;

		public int EndIndex;

		public Action OnClick;
	}
}
