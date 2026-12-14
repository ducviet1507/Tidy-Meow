using DG.Tweening;
using TMPro;
using UnityEngine;

namespace TidyRoom.Core.UI.Common
{
	public abstract class DynamicProgressBar : MonoBehaviour
	{
		[SerializeField]
		protected Sprite separatorFillSprite;

		[SerializeField]
		protected Sprite separatorDisabledSprite;

		[SerializeField]
		protected Sprite separatorBackgroundSprite;

		[Space(10f)]
		[SerializeField]
		protected Sprite progressBarLeftSprite;

		[SerializeField]
		protected Sprite progressBarFillSprite;

		[SerializeField]
		protected Sprite progressBarLeftDisabledSprite;

		[SerializeField]
		protected Sprite progressBarFillDisabledSprite;

		[Space(10f)]
		[SerializeField]
		protected Transform backgroundSeparatorParent;

		[SerializeField]
		protected Transform progressBarSeparatorParent;

		[SerializeField]
		protected SpriteRenderer progressBarLeft;

		[SerializeField]
		protected SpriteRenderer progressBarRight;

		[SerializeField]
		protected SpriteRenderer progressBarFill;

		[SerializeField]
		protected TextMeshPro progressBarText;

		[SerializeField]
		protected GameObject lockBadge;

		protected int _stageCount;

		protected GameObject[] _stageSeparators;

		protected float _separatorOffset;

		private Sequence _sequence;

		protected virtual float ProgressBarWidth => 0f;

		protected virtual float ProgressBarLeftWidth => 0f;

		protected virtual float ProgressBarRightWidth => 0f;

		protected abstract bool IsProgressBarEligible();

		protected abstract int GetCurrentStage();

		protected abstract int GetStageCount();

		public virtual void UpdateVisual()
		{
		}

		protected virtual void DestroyExistingSeparators()
		{
		}

		protected virtual void CreateSeparators()
		{
		}

		public virtual void SetStage(int stage)
		{
		}

		public Sequence DOSetStage(int stage)
		{
			return null;
		}

		protected virtual float CalculateProgressBarWidth(int stage)
		{
			return 0f;
		}

		protected virtual void OnDestroy()
		{
		}
	}
}
