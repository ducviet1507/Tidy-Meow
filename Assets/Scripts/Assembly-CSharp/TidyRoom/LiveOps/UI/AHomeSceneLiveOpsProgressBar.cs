using TMPro;
using UnityEngine;

namespace TidyRoom.LiveOps.UI
{
	public abstract class AHomeSceneLiveOpsProgressBar<TManager, TStepData> : ALiveOpsProgressBar<TManager, TStepData> where TManager : ALiveOpsManager where TStepData : EventStep
	{
		[SerializeField]
		protected TextMeshPro unlockText;

		[SerializeField]
		protected GameObject lockObject;

		[SerializeField]
		protected SpriteRenderer[] desaturatedSprites;

		[SerializeField]
		protected Shader desaturatedShader;

		[SerializeField]
		protected GameObject timerRoot;

		[SerializeField]
		protected TextMeshPro TimerText;

		private Material[] _desaturationMaterials;

		protected override void OnManagerNotEligible()
		{
		}

		public override void OnBarClicked()
		{
		}

		public override void OnRewardClicked()
		{
		}

		protected virtual void SetToBeUnlocked()
		{
		}

		protected override void SetProgressBar(int amount, int total)
		{
		}

		protected void PlayLockAnimation()
		{
		}

		protected void ShowToBeUnlockedFloatingText()
		{
		}

		protected virtual void Update()
		{
		}

		protected override void OnDestroy()
		{
		}
	}
}
