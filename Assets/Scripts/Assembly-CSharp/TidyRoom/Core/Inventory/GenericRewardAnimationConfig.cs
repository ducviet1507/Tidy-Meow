using UnityEngine;

namespace TidyRoom.Core.Inventory
{
	public class GenericRewardAnimationConfig
	{
		public GameObject TitleGameObject;

		public Sprite TitleSprite;

		public string TitleText;

		public string DescriptionText;

		public string SecondaryDescriptionText;

		public bool IncludeCoinsInRewardPool;

		public bool IncludeLivesInRewardPool;

		public bool IncludeNoAdsInRewardPool;

		public bool ShouldFadeBackground;

		public float? PositionHelperY;

		public static GenericRewardAnimationConfig Simple(string titleText, bool fadeBackground = true)
		{
			return null;
		}

		public static GenericRewardAnimationConfig WithSprite(Sprite titleSprite, bool fadeBackground = true)
		{
			return null;
		}

		public static GenericRewardAnimationConfig WithDescriptions(string titleText, string description1, string description2 = null, bool fadeBackground = true)
		{
			return null;
		}
	}
}
