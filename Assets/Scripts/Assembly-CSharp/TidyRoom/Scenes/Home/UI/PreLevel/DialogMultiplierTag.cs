using System;
using DG.Tweening;
using TMPro;
using TidyRoom.Core.Utils.Fade;
using UnityEngine;

namespace TidyRoom.Scenes.Home.UI.PreLevel
{
	public class DialogMultiplierTag : MonoBehaviour
	{
		private static readonly int DialogMultiplierTagSwingAnimation;

		[SerializeField]
		private SpriteRenderer tagLeftSpriteRenderer;

		[SerializeField]
		private SpriteRenderer tagRightSpriteRenderer;

		[SerializeField]
		private TextMeshPro rewardsText;

		[SerializeField]
		private GameObject rewardRoot;

		[SerializeField]
		private GameObject multiplierRoot;

		[Space(20f)]
		[SerializeField]
		private Sprite hardTagSprite;

		[SerializeField]
		private Sprite superHardTagSprite;

		[SerializeField]
		private Sprite packTagSprite;

		[Space(20f)]
		[SerializeField]
		private Material hardMaterial;

		[SerializeField]
		private Material superHardMaterial;

		[SerializeField]
		private Material packMaterial;

		[Space(20f)]
		[SerializeField]
		private Material xHardMaterial;

		[SerializeField]
		private Material xSuperHardMaterial;

		[SerializeField]
		private Material multiplierHardMaterial;

		[SerializeField]
		private Material multiplierSuperHardMaterial;

		public Animator Animator;

		public TextMeshPro XText;

		public TextMeshPro MultiplierText;

		public TextMeshPro RewardText;

		[SerializeField]
		private FadeComponent fadeComponent;

		public void SetMultiplier(int multiplier)
		{
		}

		public void SetReward(int reward)
		{
		}

		public void PlaySwingAnimation()
		{
		}

		public Sequence PlayHitAnimation(Vector3 startLocalPos, Vector3 endPos, Vector3 startScale, Action onComplete = null)
		{
			return null;
		}
	}
}
