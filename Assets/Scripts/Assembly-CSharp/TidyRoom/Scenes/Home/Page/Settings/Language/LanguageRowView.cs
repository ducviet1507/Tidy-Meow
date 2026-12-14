using System;
using TMPro;
using TidyRoom.Core.UI.Common;
using TidyRoom.Core.UI.Common.Scroll;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Page.Settings.Language
{
	public class LanguageRowView : MonoBehaviour
	{
		[SerializeField]
		private CustomButton button;

		[SerializeField]
		private ScrollElement scrollElement;

		[SerializeField]
		private BoxCollider hitArea;

		[SerializeField]
		private Transform root;

		[SerializeField]
		private Transform bottom;

		[SerializeField]
		private SpriteRenderer[] backgroundHalves;

		[SerializeField]
		private TextMeshPro nameText;

		[SerializeField]
		private SpriteRenderer checkIcon;

		[Header("Layout")]
		[SerializeField]
		private float width;

		[SerializeField]
		private float height;

		[Tooltip("From the row's leading edge to the start of the name.")]
		[SerializeField]
		private float nameInset;

		[Tooltip("From the row's trailing edge to the centre of the check mark.")]
		[SerializeField]
		private float checkInset;

		[Header("Look")]
		[SerializeField]
		private Sprite normalBackground;

		[SerializeField]
		private Sprite selectedBackground;

		[SerializeField]
		private Color normalTextColor;

		[SerializeField]
		private Color selectedTextColor;

		[SerializeField]
		private float fontSize;

		private LanguageScrollArea _scrollArea;

		private bool _touchStoppedList;

		public ScrollElement ScrollElement => null;

		public void Initialize(string languageName, string code, string nativeName, bool selected, LanguageScrollArea scrollArea, Action onPicked)
		{
		}

		public void SetVisible(bool visible)
		{
		}

		private void OnMouseDown()
		{
		}

		private void ApplyLayout()
		{
		}
	}
}
