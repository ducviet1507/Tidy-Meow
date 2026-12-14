using System.Collections.Generic;
using DG.Tweening;
using TidyRoom.Core.Graphics.Outline;
using TidyRoom.Scenes.Level.Managers;
using TidyRoom.Scenes.Level.Room;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Boosters
{
	public class MagnifierMark
	{
		private class Mark
		{
			public RoomItemModel Item;

			public bool Hidden;
		}

		private const float ScreenMargin = 0.2f;

		private static readonly object PanTweenId;

		private readonly Material _glowMaterial;

		private readonly List<Mark> _marks;

		private readonly List<RoomItemModel> _targets;

		private OutlineComposite _outline;

		private Tween _fade;

		private bool _isRingSuspended;

		private int _sortedRemoveCount;

		public IReadOnlyList<RoomItemModel> Targets => null;

		public bool IsActive => false;

		private static RoomView Room => null;

		private static RoomManager RoomManager => null;

		private static CollectManager CollectManager => null;

		private static BoosterEffectsView Look => null;

		public static void PanIntoView(RoomItemModel item)
		{
		}

		public void GetShown(List<RoomItemModel> into)
		{
		}

		public bool Contains(RoomItemModel item)
		{
			return false;
		}

		public void Show(RoomItemModel item)
		{
		}

		public void ManualUpdate()
		{
		}

		public void SuspendRing()
		{
		}

		public void ResumeRing()
		{
		}

		public void Hide()
		{
		}

		public void Forget()
		{
		}

		private void Reveal(Mark mark)
		{
		}

		private void Conceal(Mark mark)
		{
		}

		private bool HasShown()
		{
			return false;
		}

		private void RemoveAt(int index)
		{
		}

		private void HideOutline()
		{
		}

		private void ShowOutline(SpriteRenderer renderer, bool isFirst)
		{
		}

		private void EnsureOutline()
		{
		}

		private void ApplySorting()
		{
		}

		private Bounds MarkedBounds()
		{
			return default(Bounds);
		}

		public static int TopSortingOrder()
		{
			return 0;
		}

		public static bool IsReachable(RoomItemModel item)
		{
			return false;
		}

		private static void PanTo(RoomItemModel item)
		{
		}

		private static Rect ScreenRect()
		{
			return default(Rect);
		}
	}
}
