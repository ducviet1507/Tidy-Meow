using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.Save;
using UnityEngine;
using UnityEngine.Rendering;

namespace TidyRoom.Core.UI.Tooltip
{
	public class TooltipView : MonoBehaviour
	{
		public Transform Root;

		public TextMeshPro Text;

		public GameObject TopArrow;

		public GameObject BottomArrow;

		public GameObject SideArrow;

		public SpriteRenderer[] Background;

		public Transform RewardContent;

		public SortingGroup SortingGroup;

		public TooltipThemeModifier ThemeModifier;

		[SerializeField]
		private TextMeshPro plusSignPrefab;

		private bool _isActive;

		private bool _isFirstFrame;

		private bool _closeOnClick;

		private bool _closeOnMouseInput;

		private float _width;

		private float _height;

		private readonly List<TextMeshPro> _plusSignTexts;

		private GameObject _activeArrow;

		private const float ResolutionScale = 1.5f;

		private const float ViewSpacing = 1f;

		private const float TooltipHeightPerRow = 1.9f;

		private const float RowYOffset = 0.45f;

		public float Width => 0f;

		public float Height => 0f;

		public event Action OnClick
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

		public event Action OnTooltipHide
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

		public void OnContinueClicked()
		{
		}

		public void SetCloseOnClick(bool isCloseOnClick)
		{
		}

		public void SetCloseOnMouseInput(bool isCloseOnMouseInput)
		{
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}

		public void SetSize(float width, float height)
		{
		}

		public void SetArrowDirection(int direction)
		{
		}

		public void SetArrowPosition(float x, float y)
		{
		}

		public void SetText(string text)
		{
		}

		public void Show(float hideTime = 0f, float scale = 1f)
		{
		}

		public void Hide(bool isInstant = true)
		{
		}

		public void SetSortingOrder(int order)
		{
		}

		public void SetRewardPackage(InventoryPackage package, bool show1X)
		{
		}

		private void SpawnRewardRow(InventoryAssets inventoryAssets, List<KeyValuePair<CurrencyType, int>> items, int startIndex, int count, float yOffset, bool show1X)
		{
		}
	}
}
