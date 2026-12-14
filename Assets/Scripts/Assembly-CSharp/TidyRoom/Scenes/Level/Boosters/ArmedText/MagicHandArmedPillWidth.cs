using TMPro;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Boosters.ArmedText
{
	public class MagicHandArmedPillWidth : MagicHandArmedPanelPart
	{
		[SerializeField]
		private SpriteRenderer background;

		[SerializeField]
		private Transform icon;

		[SerializeField]
		private TextMeshPro text;

		[SerializeField]
		private BoxCollider tapArea;

		[Tooltip("The pill's width (2.4157, 3.72 world units; the tray is 2.554).")]
		[SerializeField]
		private float width;

		[Tooltip("From the pill's left end to the icon's middle.")]
		[SerializeField]
		private float iconInset;

		[Tooltip("From the pill's left end to the text's left edge, and from its right end to the text's right edge.")]
		[SerializeField]
		private Vector2 textInsets;

		public override void Place()
		{
		}
	}
}
