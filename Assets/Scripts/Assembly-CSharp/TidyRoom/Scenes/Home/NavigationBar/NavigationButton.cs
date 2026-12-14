using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TMPro;
using TidyRoom.Core.UI.Common;
using UnityEngine;

namespace TidyRoom.Scenes.Home.NavigationBar
{
	public class NavigationButton : CustomButton
	{
		[SerializeField]
		private GameObject defaultBase;

		[SerializeField]
		private GameObject leftDefaultConcealer;

		[SerializeField]
		private GameObject rightDefaultConcealer;

		[SerializeField]
		private GameObject selectedBase;

		[SerializeField]
		private TextMeshPro text;

		public HomeScenePages Pages;

		public SpriteRenderer IconSpriteRenderer;

		public Vector3 DefaultIconPosition;

		public Vector3 SelectedIconPosition;

		public Vector3 DefaultIconScale;

		public Vector3 SelectedIconScale;

		public Vector3 DefaultTextPosition;

		public Vector3 SelectedTextPosition;

		public Vector3 DefaultTextScale;

		public Vector3 SelectedTextScale;

		public Vector3 DefaultColliderSize;

		public Vector3 SelectedColliderSize;

		[Header("Notification Badge")]
		public Transform NotificationBadge;

		public Vector3 DefaultNotificationBadgePosition;

		public Vector3 SelectedNotificationBadgePosition;

		public Tween ColorTween;

		public Tween IconPositionTween;

		public Tween IconScaleTween;

		public Tween TextPositionTween;

		public Tween TextScaleTween;

		public Tween ScaleTween;

		private const float TweenDuration = 0.2f;

		public event Action<HomeScenePages> OnButtonClicked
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

		protected override void Interaction()
		{
		}

		public void SetSelected(float width, bool instant)
		{
		}

		public void SetDeselected(float width, bool instant)
		{
		}

		protected override void ScaleDown()
		{
		}

		protected override void NormalizeScale()
		{
		}

		public void KillAllTweens()
		{
		}
	}
}
