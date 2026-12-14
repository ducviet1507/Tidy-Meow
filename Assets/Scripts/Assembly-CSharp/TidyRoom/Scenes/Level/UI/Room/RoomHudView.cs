using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TidyRoom.Core.UI.Tooltip;
using TidyRoom.Core.Utils.Pooling;
using TidyRoom.Scenes.Level.UI.Room.ItemFly.EnterStars;
using TidyRoom.Scenes.Level.UI.Room.ItemFly.Shadow;
using TidyRoom.Scenes.Level.UI.Room.ItemFly.Trail;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Room
{
	public class RoomHudView : MonoBehaviour
	{
		public BasketView[] Baskets;

		public TraySlotView[] Slots;

		public Transform Tray;

		public EgoBucketView EgoBucket;

		public EgoBucketPopupView EgoBucketPopup;

		public Transform PhotoTarget;

		public Transform ToastRoot;

		public float ToastRaisedOffset;

		public float ToastTooltipOffset;

		public float ToastEgoBucketTooltipOffset;

		public ToastView CoveredToastPrefab;

		public ToastView ExtraSlotToastPrefab;

		public ToastView PhotoToastPrefab;

		public ToastView OneSlotLeftToastPrefab;

		public ToastView NotEnoughToastPrefab;

		public ToastView AdNotReadyToastPrefab;

		public Sprite CorrectSprite;

		public float CorrectScale;

		public string FxSortingLayer;

		public int FxSortingOrder;

		public ItemFlyTrail ItemFlyTrailPrefab;

		public ItemFlyShadow ItemFlyShadowPrefab;

		public ItemFlyEnterStars ItemFlyEnterStarsPrefab;

		public BasketRowLayout BasketRow;

		public TooltipView CategoryTooltipPrefab;

		public TooltipThemeAssets CategoryTooltipTheme;

		public float CategoryTooltipScale;

		public float CategoryTooltipMaxFontSize;

		public float CategoryTooltipDuration;

		public float CategoryTooltipCornerClearance;

		public float CategoryTooltipEdgeMargin;

		public float EgoBucketTooltipScale;

		public float EgoBucketTooltipMaxFontSize;

		public Vector2 EgoBucketTooltipSize;

		public float EgoBucketTooltipExtendRight;

		public float EgoBucketTooltipRightMargin;

		public float EgoBucketTooltipCornerWidth;

		public float EgoBucketTooltipArrowHalfWidth;

		public float EgoBucketTooltipMinDetailScale;

		private Sequence _toast;

		private readonly Dictionary<ToastView, ToastView> _toasts;

		private ToastView _activeToast;

		private Tween _toastMove;

		private float _toastLoweredY;

		private bool _isCategoryTooltipShown;

		private TooltipView _categoryTooltip;

		private bool _isEgoBucketTooltipShown;

		private TooltipView _egoBucketTooltip;

		private Vector3 _egoBucketTooltipTextPosition;

		private (string Text, Bounds Anchor)? _waitingCategoryTooltip;

		private (string Text, Bounds Anchor)? _waitingEgoBucketTooltip;

		private bool _isReplacingTooltip;

		private Vector3 _trayPosition;

		private Tween _traySlide;

		public const int FxPrewarmCount = 24;

		private FxPool<SpriteRenderer> _fx;

		private const float ToastShowDuration = 0.26f;

		private const float ToastStayDuration = 1.2f;

		private const float ToastHideDuration = 0.2f;

		private const float ToastSwapDuration = 0.12f;

		private const float ToastMoveDuration = 0.25f;

		private const float TooltipHalfScale = 2f / 3f;

		private const float TooltipHeight = 1.16f;

		private const float TooltipArrowInset = 0.209f;

		private const float TooltipArrowTip = 0.27f;

		private const float TooltipArrowCornerInset = 0.35f;

		private const float TooltipTextPadding = 0.85f;

		private const float TooltipMinWidth = 0.9f;

		private const float TooltipMaxWidth = 2.6f;

		private const float TooltipScreenMargin = 0.1f;

		private const float TooltipBodyInset = 0.072f;

		public event Action OnEgoBucketTooltipDismissed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Awake()
		{
		}

		public void ShowCategoryTooltip(string category, Bounds anchor)
		{
		}

		public void ShowEgoBucketTooltip(string text, Bounds anchor)
		{
		}

		private float DetailScaleFor(Bounds anchor)
		{
			return 0f;
		}

		public void DismissEgoBucketTooltip()
		{
		}

		public void HideEgoBucketTooltip()
		{
		}

		private void OnEgoBucketTooltipHide()
		{
		}

		private void PlaceBelow(TooltipView tooltip, float width, float height, float tooltipScale, Bounds anchor)
		{
		}

		private void ClearCorners(TooltipView tooltip, float width, float height, float tooltipScale)
		{
		}

		private void ExtendRight(TooltipView tooltip, float width, float height, float tooltipScale, float extend, float margin, Vector3 textPosition)
		{
		}

		public void HideCategoryTooltip()
		{
		}

		private void OnCategoryTooltipHide()
		{
		}

		public void ShowToast(ToastView prefab, string message)
		{
		}

		public void HideToast()
		{
		}

		private bool IsToastShown()
		{
			return false;
		}

		private void MoveToast()
		{
		}

		public void ShowEgoBucket(bool animate)
		{
		}

		public void PlayHideEgoBucket()
		{
		}

		public void PlayTrayReturn()
		{
		}

		public void FinishTraySlide()
		{
		}

		public void HideEgoBucket()
		{
		}

		public void PrewarmFx(FxWarmup warmup)
		{
		}

		public SpriteRenderer CreateFx(Sprite sprite, Vector3 position, int orderOffset = 0, Transform parent = null)
		{
			return null;
		}

		public void ReleaseFx(SpriteRenderer fx)
		{
		}

		public void ReleaseAllFx()
		{
		}

		public void PlayCorrect(Vector3 position, Transform parent, float rise = 0.14f)
		{
		}
	}
}
