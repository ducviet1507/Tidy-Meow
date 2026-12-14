using TidyRoom.Core.UI.Common.TextBubble;
using TidyRoom.Core.UI.Common.TutorialHand;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Tutorial
{
	public class LevelTutorialView : MonoBehaviour
	{
		private const string HandSortingLayer = "UI";

		private const int HandSortingOrder = 550;

		public TutorialHand TapHand;

		public TutorialHand PinchHandA;

		public TutorialHand PinchHandB;

		public TextBubbleView Bubble;

		public Vector2 BubbleSize;

		public float BubbleGap;

		public float PinchBubbleOffset;

		public float PinchStartGap;

		public float PinchEndGap;

		private void Awake()
		{
		}

		public void ShowTap(string text)
		{
		}

		public void PointAt(Vector3 target, float radius, int direction = 3)
		{
		}

		public void ShowPinch(string text)
		{
		}

		public void Hide()
		{
		}

		public void HideBubble()
		{
		}

		private void ShowBubble(string text)
		{
		}
	}
}
