using System;
using System.Collections.Generic;
using TidyRoom.Core.UI;
using TidyRoom.Core.UI.Common;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Page.Settings.Language
{
	public class LanguageDialog : BaseDialog
	{
		private const string NativeNameTerm = "LANGUAGE_NATIVE_NAME";

		[SerializeField]
		private CustomButton closeButton;

		[Header("List")]
		[SerializeField]
		private LanguageScrollArea scrollArea;

		[SerializeField]
		private LanguageRowView rowPrefab;

		[Tooltip("Gap between rows.")]
		[SerializeField]
		private float rowSpacing;

		[Header("List area: inset from the inner panel's outer edges, so rows are cut where its dark fill is flat")]
		[Tooltip("One half of the inner panel (the halves mirror each other around the dialog's centre).")]
		[SerializeField]
		private SpriteRenderer panelHalf;

		[SerializeField]
		private float listTopInset;

		[SerializeField]
		private float listBottomInset;

		[SerializeField]
		private float listSideInset;

		[SerializeField]
		private BoxCollider tapBlockerAbove;

		[SerializeField]
		private BoxCollider tapBlockerBelow;

		private static LanguageDialog _fontOwner;

		private readonly List<LanguageRowView> _rows;

		private Action<string, string, string> _onSelect;

		protected override void Awake()
		{
		}

		private void ApplyListArea()
		{
		}

		private static void SetBlocker(BoxCollider blocker, float bottom, float top)
		{
		}

		public void Initialize(Action<string, string, string> onSelect)
		{
		}

		private void LateUpdate()
		{
		}

		private void HideRowsOutsideList()
		{
		}

		private static int CompareNativeNames(string a, string b)
		{
			return 0;
		}

		private static int ScriptRank(string name)
		{
			return 0;
		}

		private static string SortKey(string name)
		{
			return null;
		}

		private void OnOptionClicked(string languageName, string code, string nativeName)
		{
		}

		public override void Close()
		{
		}

		protected override void OnDestroy()
		{
		}
	}
}
