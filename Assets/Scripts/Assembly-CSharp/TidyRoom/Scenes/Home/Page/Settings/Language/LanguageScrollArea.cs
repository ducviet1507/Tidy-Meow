using TidyRoom.Core.UI.Common.Scroll;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Page.Settings.Language
{
	public class LanguageScrollArea : VerticalScrollArea
	{
		[Tooltip("Above this speed (world units per second) a touch on a row only stops the list and picks nothing.")]
		[SerializeField]
		private float stopOnlySpeed;

		public float Top => 0f;

		public float Bottom => 0f;

		public void SetArea(float top, float bottom, float centerX, float width)
		{
		}

		public bool StopOnTouch()
		{
			return false;
		}

		public void ShowCentered(ScrollElement element)
		{
		}
	}
}
