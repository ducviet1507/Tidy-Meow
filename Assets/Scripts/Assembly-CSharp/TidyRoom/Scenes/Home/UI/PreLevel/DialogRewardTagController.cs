using TidyRoom.Core.UI.Tooltip;
using UnityEngine;

namespace TidyRoom.Scenes.Home.UI.PreLevel
{
	public class DialogRewardTagController : MonoBehaviour
	{
		[SerializeField]
		private Animator animator;

		[SerializeField]
		private TooltipView tooltip;

		[SerializeField]
		private DialogRewardTag[] dialogRewardTags;

		private int _tagCount;

		public void PlaySwingAnimation()
		{
		}
	}
}
