using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.LevelPause
{
	public class HintButtonLayout : MonoBehaviour
	{
		[Tooltip("The Hint button (its label included); hidden while boosters are on.")]
		[SerializeField]
		private GameObject hintButton;

		[Tooltip("The row's other buttons.")]
		[SerializeField]
		private Transform[] buttons;

		[Tooltip("The local x of each of Buttons, in the same order, while boosters are on and the Hint button is gone.")]
		[SerializeField]
		private float[] xWithoutHint;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void Apply()
		{
		}
	}
}
