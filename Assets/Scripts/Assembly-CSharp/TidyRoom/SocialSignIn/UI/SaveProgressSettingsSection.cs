using TidyRoom.Core.UI.Common;
using UnityEngine;

namespace TidyRoom.SocialSignIn.UI
{
	public class SaveProgressSettingsSection : MonoBehaviour
	{
		[SerializeField]
		private CustomButton button;

		[SerializeField]
		private Transform sectionsBelow;

		[Tooltip("How far the sections below move up when the button is hidden.")]
		[SerializeField]
		private float hiddenSectionShift;

		private SocialSignInManager _socialSignInManager;

		private Vector3 _sectionsBelowPosition;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Refresh()
		{
		}
	}
}
