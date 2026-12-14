using TMPro;
using TidyRoom.Core.UI;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Feedback
{
	[CreateAssetMenu(menuName = "TidyRoom/Level Feedback Assets", fileName = "LevelFeedbackAssets")]
	public class LevelFeedbackAssets : ScriptableObject
	{
		public const string ResourcePath = "LevelFeedbackAssets";

		public TMP_FontAsset Font;

		public Material[] WordMaterials;

		public Material OnFireMaterial;

		public Material AdditiveMaterial;

		public Sprite ThumbsUp;

		public Sprite Clap;

		public Sprite ClapLines;

		public Sprite Glow;

		public Sprite Confetti;

		public Sprite Dot;

		public Sprite Star;

		public UIHitParticle RewardHit;

		public ProgressBadgeView ProgressBadge;

		public Color[] ConfettiColors;
	}
}
