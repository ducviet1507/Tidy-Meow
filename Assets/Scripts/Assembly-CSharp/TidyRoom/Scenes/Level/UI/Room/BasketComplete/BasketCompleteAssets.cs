using TidyRoom.Core.UI;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Room.BasketComplete
{
	[CreateAssetMenu(menuName = "TidyRoom/Basket Complete Assets", fileName = "BasketCompleteAssets")]
	public class BasketCompleteAssets : ScriptableObject
	{
		public const string ResourcePath = "BasketCompleteAssets";

		public Material AdditiveMaterial;

		public Sprite StampHalf;

		public Sprite StampCheck;

		public Sprite Star;

		public UIHitParticle RewardHit;

		public ParticleSystem Burst;
	}
}
