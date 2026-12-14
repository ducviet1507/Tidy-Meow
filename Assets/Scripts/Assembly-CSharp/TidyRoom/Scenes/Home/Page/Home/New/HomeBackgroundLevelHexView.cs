using System.Collections.Generic;
using TMPro;
using TidyRoom.Scenes.Level.Data;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Page.Home.New
{
	public class HomeBackgroundLevelHexView : MonoBehaviour
	{
		public SpriteRenderer HexSpriteRenderer;

		public SpriteRenderer HexHighlightSpriteRenderer;

		public SpriteRenderer ToastSpriteRenderer;

		public SpriteRenderer ToastHighlightSpriteRenderer;

		public TextMeshPro LevelText;

		public TextMeshPro DifficultyText;

		public Sprite[] HexSprites;

		public Material[] TextMaterial;

		public Sprite[] ToastSprites;

		public Sprite[] ToastHighlightSprites;

		private LevelDifficulty _difficulty;

		private int _levelNumber;

		private bool _isCurrentLevel;

		private bool _isLeagueLevel;

		private bool _isWIPLevel;

		private List<int> _obstacleLevels;

		public void Initialize(LevelDifficulty difficulty, int levelNumber, bool isCurrentLevel, bool isLeagueLevel, bool isWip = false)
		{
		}

		private void PlayPulseAnimation()
		{
		}

		private void SetTextMaterial()
		{
		}

		private void SetToastText()
		{
		}

		private void SetHexSprite()
		{
		}

		private void SetToastSprite()
		{
		}

		private void SetHexHighlightSprite()
		{
		}

		private void SetToastHighlightSprite()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
