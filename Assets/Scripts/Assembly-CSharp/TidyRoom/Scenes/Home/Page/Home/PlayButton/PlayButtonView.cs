using System.Collections.Generic;
using TMPro;
using TidyRoom.Scenes.Level.Data;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Page.Home.PlayButton
{
	public class PlayButtonView : MonoBehaviour
	{
		[SerializeField]
		private SpriteRenderer[] backgroundSpriteRenderers;

		[SerializeField]
		private SpriteRenderer[] baseSpriteRenderers;

		[SerializeField]
		private SpriteRenderer[] frameSpriteRenderers;

		[SerializeField]
		private Sprite defaultFrameSprite;

		[SerializeField]
		private Sprite roundsFrameSprite;

		[SerializeField]
		private Sprite normalBaseSprite;

		[SerializeField]
		private Sprite hardBaseSprite;

		[SerializeField]
		private Sprite superHardBaseSprite;

		[SerializeField]
		private Sprite newItemBaseSprite;

		[SerializeField]
		private Sprite normalBackgroundSprite;

		[SerializeField]
		private Sprite hardBackgroundSprite;

		[SerializeField]
		private Sprite superHardBackgroundSprite;

		[SerializeField]
		private Sprite newItemBackgroundSprite;

		[SerializeField]
		private Transform playTextTransform;

		[SerializeField]
		private Transform playHardTextTransform;

		[SerializeField]
		private Transform playSuperHardTextTransform;

		[SerializeField]
		private Transform defaultTextTransform;

		[SerializeField]
		private Transform hardTextTransform;

		[SerializeField]
		private Transform superHardTextTransform;

		[SerializeField]
		private Transform newItemTextTransform;

		[SerializeField]
		private TextMeshPro[] levelTexts;

		[SerializeField]
		private bool enableSimpleButton;

		[SerializeField]
		private bool disableNewItemButton;

		private LevelDifficulty _difficulty;

		private int _levelNumber;

		private bool _isLeagueLevel;

		private bool _isWIPLevel;

		private List<int> _obstacleLevels;

		public void Initialize(LevelDifficulty difficulty, int levelNumber, bool isLeagueLevel, bool isWip = false)
		{
		}

		private void SetFrameSprite()
		{
		}

		private void SetBackgroundSprite()
		{
		}

		private void SetBaseSprite()
		{
		}

		private void SetText()
		{
		}
	}
}
