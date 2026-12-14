using UnityEngine;

namespace TidyRoom.Scenes.Level.MidLevelAd
{
	public class MidLevelAdGiftCover : MonoBehaviour
	{
		[Tooltip("Scaled to the screen in Show.")]
		[SerializeField]
		private BoxCollider _collider;

		[Tooltip("How far in front of the HUD along the UI camera's view, the cover and the reward screen: in front of the full-screen countdown (1).")]
		[SerializeField]
		private float _inFrontOfHud;

		[Tooltip("How much the cover reaches past the screen's edges.")]
		[SerializeField]
		private float _margin;

		[Tooltip("The reward's height on the reward screen (GenericRewardAnimationConfig.PositionHelperY), as the FTUE reward has it.")]
		[SerializeField]
		private float _rewardY;

		[Tooltip("Seconds in the app the reward screen may stay without calling back: then the gift ends as claimed and the level resumes, so a screen that broke off can't keep the level paused.")]
		[SerializeField]
		private float _timeoutSeconds;

		public float InFrontOfHud => 0f;

		public float RewardY => 0f;

		public float TimeoutSeconds => 0f;

		public void Show(Vector3 screenCenter, Vector2 screenSize)
		{
		}
	}
}
