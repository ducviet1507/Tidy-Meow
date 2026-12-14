using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using DG.Tweening;
using TMPro;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI.Common;
using TidyRoom.Core.Utils.Pooling;
using TidyRoom.Scenes.Level.UI.Room.BasketComplete;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Room
{
	public class BasketView : MonoBehaviour
	{
		public Transform Root;

		public MirroredSprite Box;

		public Transform ItemTarget;

		public Vector2 ItemTargetSize;

		public Transform Mouth;

		public MirroredSprite Lid;

		public GameObject InfoRoot;

		public TextMeshPro NameText;

		public Transform CountRoot;

		public TextMeshPro CountText;

		public CustomButton FillButton;

		public LateRewardSpinner FillSpinner;

		public GameObject LockedRoot;

		public CustomButton UnlockButton;

		public LateRewardSpinner UnlockSpinner;

		public GameObject AdIcon;

		public GameObject CoinRoot;

		public TextMeshPro PriceText;

		private static readonly Regex WordRegex;

		private Vector3 _rootPosition;

		private BasketCompleteFx _completeFx;

		public event Action OnFillClicked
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

		public void SetFillActive(bool active)
		{
		}

		public void ResetVisuals()
		{
		}

		public void ShowLocked()
		{
		}

		public void SetCost(UnlockStepConfig step, bool purchasable)
		{
		}

		public void ShowEmpty()
		{
		}

		public void ShowOrder(string itemName, int got, int total)
		{
		}

		private static string KeepWordsTogether(string text)
		{
			return null;
		}

		public void SetCount(int got, int total)
		{
		}

		public void PlayLand()
		{
		}

		public void PrewarmCompleteFx()
		{
		}

		public void WarmCompleteFx(FxWarmup warmup)
		{
		}

		public void StopCompleteFx()
		{
		}

		public Sequence PlayComplete()
		{
			return null;
		}

		public Tween PlayNewOrder()
		{
			return null;
		}

		public void PlayUnlock()
		{
		}

		public void PlayDeny()
		{
		}
	}
}
