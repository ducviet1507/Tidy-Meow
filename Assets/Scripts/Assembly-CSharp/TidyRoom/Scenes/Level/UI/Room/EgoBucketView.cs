using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TMPro;
using TidyRoom.Core.UI.Common;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

namespace TidyRoom.Scenes.Level.UI.Room
{
	public class EgoBucketView : MonoBehaviour
	{
		public readonly struct Item
		{
			public readonly CollectManager.TrayIcon Icon;

			public readonly int Spot;

			public Item(CollectManager.TrayIcon icon, int spot)
			{
				Icon = default(CollectManager.TrayIcon);
				Spot = 0;
			}
		}

		public readonly struct RestPose
		{
			public readonly Vector3 Position;

			public readonly float Angle;

			public readonly float Size;

			public RestPose(Vector3 position, float angle, float size)
			{
				Position = default(Vector3);
				Angle = 0f;
				Size = 0f;
			}
		}

		public Transform Root;

		public SortingGroup SortingGroup;

		public SpriteRenderer Body;

		public SpriteMask Mask;

		public TextMeshPro CountText;

		public CustomButton Button;

		public Transform Mouth;

		[FormerlySerializedAs("PeekIcons")]
		public SpriteRenderer[] SpotIcons;

		public int SpotDepth;

		public float PeekIconMaxSize;

		[Header("Items coming in")]
		public float FlyArcHeight;

		public Ease FlyEase;

		public float FlyShrinkShare;

		public float FlySpin;

		public int FlightOrderOffset;

		[Header("HUD layout")]
		public float TrayShiftX;

		public float TraySlideDuration;

		public Ease TraySlideEase;

		public float TrayReturnDelay;

		public float TrayReturnDuration;

		public Ease TrayReturnEase;

		[Header("Timings")]
		public float ShowDuration;

		public float ShowDelay;

		public float HideDuration;

		public float LandPunch;

		public float LandPunchDuration;

		public float CountPunch;

		public float FlyStagger;

		public float JumpDelay;

		private Tween _show;

		private bool _isLandPending;

		private Tween _landPunch;

		private Tween _countPunch;

		private Vector3 _countScale;

		private SpriteRenderer[][] _icons;

		private readonly List<SpriteRenderer> _shown;

		public int SpotCount => 0;

		public Bounds TooltipAnchor => default(Bounds);

		public Vector3 MouthPosition => default(Vector3);

		public event Action OnClicked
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

		public int PickSpot(IReadOnlyList<int> spots)
		{
			return 0;
		}

		public void SetContents(IReadOnlyList<Item> items, int count)
		{
		}

		public bool IsShown(int newerInSpot)
		{
			return false;
		}

		public RestPose GetPose(int spot, Sprite sprite)
		{
			return default(RestPose);
		}

		private RestPose GetRestPose(int spot, Sprite sprite)
		{
			return default(RestPose);
		}

		public Tween FlyIn(SpriteRenderer flyer, int spot, CollectManager.TrayIcon icon, float duration, float spin)
		{
			return null;
		}

		private bool IsOverOpening(SpriteRenderer flyer)
		{
			return false;
		}

		private float Fit(Sprite sprite)
		{
			return 0f;
		}

		private Vector3 RestLocal(Sprite sprite)
		{
			return default(Vector3);
		}

		private void CreateIcons()
		{
		}

		public void ShowInstant()
		{
		}

		public void PlayShow()
		{
		}

		private void PlayPendingLand()
		{
		}

		public void PlayHide()
		{
		}

		public void Hide()
		{
		}

		public void PlayLand()
		{
		}
	}
}
