using System;
using DG.Tweening;
using TMPro;
using TidyRoom.Core.Utils.Fade;
using TidyRoom.Scenes.Level.Data;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.LevelWin
{
	public class LevelWinDialogMultiplierTag : MonoBehaviour
	{
		[SerializeField]
		private SpriteRenderer tagLeftSpriteRenderer;

		[SerializeField]
		private SpriteRenderer tagRightSpriteRenderer;

		[SerializeField]
		private TextMeshPro rewardsText;

		[SerializeField]
		private GameObject multiplierRoot;

		[Space(20f)]
		[SerializeField]
		private Sprite hardTagSprite;

		[SerializeField]
		private Sprite superHardTagSprite;

		[Space(20f)]
		[SerializeField]
		private Material hardMaterial;

		[SerializeField]
		private Material superHardMaterial;

		[Space(20f)]
		[SerializeField]
		private Material xHardMaterial;

		[SerializeField]
		private Material xSuperHardMaterial;

		[SerializeField]
		private Material multiplierHardMaterial;

		[SerializeField]
		private Material multiplierSuperHardMaterial;

		public TextMeshPro XText;

		public TextMeshPro MultiplierText;

		[SerializeField]
		private FadeComponent fadeComponent;

		public void SetTheme(LevelDifficulty difficulty)
		{
		}

		public void SetMultiplier(int multiplier)
		{
		}

		public Sequence PlayHitAnimation(Vector3 startLocalPos, Vector3 endPos, Vector3 startScale, Action onComplete = null)
		{
			return null;
		}
	}
}
