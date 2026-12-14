using System.Collections.Generic;
using TidyRoom.Scenes.Level.Data;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Top
{
	public class LevelLivesView : MonoBehaviour
	{
		[SerializeField]
		private SpriteRenderer[] baseSpriteRenderers;

		[SerializeField]
		private Sprite normalBaseSprite;

		[SerializeField]
		private Sprite hardBaseSprite;

		[SerializeField]
		private Sprite superHardBaseSprite;

		[SerializeField]
		private SpriteRenderer[] heartIcons;

		public void SetTheme(LevelDifficulty difficulty)
		{
		}

		public void SetLives(int count)
		{
		}

		public List<Transform> GetLivesTransforms()
		{
			return null;
		}
	}
}
