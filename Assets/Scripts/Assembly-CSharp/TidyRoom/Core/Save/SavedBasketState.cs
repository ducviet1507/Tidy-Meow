using System;

namespace TidyRoom.Core.Save
{
	[Serializable]
	public class SavedBasketState
	{
		public bool Open;

		public int Type;

		public int Total;

		public int Got;
	}
}
