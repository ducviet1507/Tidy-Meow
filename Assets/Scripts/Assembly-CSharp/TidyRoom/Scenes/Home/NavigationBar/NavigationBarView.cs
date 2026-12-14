using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TidyRoom.Core.Managers;
using UnityEngine;
using UnityEngine.Serialization;

namespace TidyRoom.Scenes.Home.NavigationBar
{
	public class NavigationBarView : MonoBehaviour
	{
		[SerializeField]
		private List<NavigationButton> navigationButtons;

		private readonly float[] _navigationButtonSizes;

		[FormerlySerializedAs("CurrentSelectedPage")]
		public HomeScenePages CurrentSelectedPages;

		private const float BigNavigationButtonSizeConstant = 1.134341f;

		private const float SmallNavigationButtonSizeConstant = 0.8669773f;

		private float _bigNavigationButtonPercentage;

		private float _smallNavigationButtonPercentage;

		private float _offsetPercentage;

		private float _totalWidth;

		private float _scaleRatio;

		private float _offsetX;

		private const float ScreenWidth = 4.6220303f;

		private HelpshiftManager _helpshiftManager;

		public event Action<HomeScenePages> OnNavigationButtonClicked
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

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnUnreadSupportMessagesChanged(bool hasUnreadMessages)
		{
		}

		public void SetNotificationBadgeActive(HomeScenePages page, bool active)
		{
		}

		public void SetSelectedScreen(HomeScenePages pagesType, bool instant = false)
		{
		}

		private float CalculateButtonPositionX(int buttonIndex)
		{
			return 0f;
		}
	}
}
