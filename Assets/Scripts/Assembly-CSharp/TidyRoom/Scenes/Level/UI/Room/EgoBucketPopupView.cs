using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Room
{
	public class EgoBucketPopupView : MonoBehaviour
	{
		public Transform Pivot;

		public Transform Root;

		public SpriteRenderer Background;

		public Transform SlotTemplate;

		public SpriteRenderer IconTemplate;

		public TextMeshPro MoreTemplate;

		public Vector2 CornerOffset;

		public int MaxPerRow;

		public int MaxRows;

		public float SlotSpacing;

		public float RowSpacing;

		public Vector2 Padding;

		public float GridOffsetY;

		public float IconMaxSize;

		public float ShowDuration;

		public Ease ShowEase;

		public float HideDuration;

		public Ease HideEase;

		public float AutoCloseDelay;

		private readonly List<Transform> _slots;

		private readonly List<SpriteRenderer> _icons;

		private readonly List<TextMeshPro> _mores;

		private Tween _tween;

		private Tween _autoClose;

		private int _itemSlots;

		public bool IsShown { get; private set; }

		public bool IsClosingTouch { get; private set; }

		private void Awake()
		{
		}

		private void Update()
		{
		}

		public void Show(IReadOnlyList<CollectManager.TrayIcon> icons, Bounds bucket)
		{
		}

		public void Hide()
		{
		}

		public void HideInstant()
		{
		}

		private void SetItems(IReadOnlyList<CollectManager.TrayIcon> icons)
		{
		}

		public void ClearItem(int index)
		{
		}

		private void Grow(int count)
		{
		}
	}
}
