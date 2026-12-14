using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TMPro;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI.Common;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Room
{
	public class TraySlotView : MonoBehaviour
	{
		public Transform Root;

		public MirroredSprite Background;

		public SpriteRenderer Icon;

		public float IconMaxSize;

		public GameObject LockedRoot;

		public CustomButton UnlockButton;

		public LateRewardSpinner UnlockSpinner;

		public GameObject AdIcon;

		public GameObject CoinRoot;

		public TextMeshPro PriceText;

		public Color WarnColor;

		private const float ShiftDuration = 0.2f;

		private Tween _warnTween;

		private Tween _landPunch;

		private Vector3 _iconScale;

		public Vector3 ItemTarget => default(Vector3);

		public event Action OnUnlockClicked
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

		public void SetLocked(bool locked)
		{
		}

		public void SetCost(UnlockStepConfig step)
		{
		}

		public void SetItem(Sprite sprite, bool mirrorX = false, bool mirrorY = false)
		{
		}

		public void PlayShiftFrom(TraySlotView from)
		{
		}

		public void PlayLand()
		{
		}

		public void PlayUnlock()
		{
		}

		public void SetWarn(bool warn)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
