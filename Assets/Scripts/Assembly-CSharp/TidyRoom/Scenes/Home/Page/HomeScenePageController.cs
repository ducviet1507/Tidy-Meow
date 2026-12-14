using UnityEngine;

namespace TidyRoom.Scenes.Home.Page
{
	public class HomeScenePageController : MonoBehaviour
	{
		[SerializeField]
		private GameObject shopPanel;

		[SerializeField]
		private GameObject leaderboardPage;

		[SerializeField]
		private GameObject homePage;

		[SerializeField]
		private GameObject teamsPage;

		[SerializeField]
		private GameObject settingsPage;

		private GameObject[] _pages;

		public Vector2 LastTargetPos { get; set; }

		protected void Awake()
		{
		}
	}
}
