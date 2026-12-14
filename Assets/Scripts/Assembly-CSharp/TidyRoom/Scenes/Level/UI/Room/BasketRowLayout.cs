using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Room
{
	[Serializable]
	public class BasketRowLayout
	{
		[Tooltip("Seconds a basket takes to leave the row.")]
		public float ExitDuration;

		public Ease SlideOutEase;

		[Tooltip("How far the slide out first pulls back left (Back eases). Above about 1.2 the pull-back reaches the basket on its left.")]
		public float SlideOutOvershoot;

		[Tooltip("How far right a basket slides to leave, in the row's local units.")]
		public float SlideOutDistance;

		[Tooltip("Seconds the baskets left in the row take to slide to their centered places.")]
		public float SlideDuration;

		public AnimationCurve SlideCurve;

		[Tooltip("Seconds between a finished basket's complete animation ending and it leaving the row.")]
		public float ExitDelay;

		[Tooltip("Seconds the baskets left in the row wait after a basket starts to slide out, so the basket next to it doesn't catch up with it.")]
		public float CenterDelayAfterSlideOut;

		private float[] _homeX;

		private float[] _targetX;

		private float _rowCenter;

		private float _spacing;

		public void Reset(BasketView[] views, int index)
		{
		}

		public void Leave(BasketView view, bool animate, bool slide, float delay)
		{
		}

		public void Center(BasketView[] views, List<int> inRow, bool animate, float delay)
		{
		}

		private static void Hide(BasketView view)
		{
		}

		private void CaptureHome(BasketView[] views)
		{
		}
	}
}
