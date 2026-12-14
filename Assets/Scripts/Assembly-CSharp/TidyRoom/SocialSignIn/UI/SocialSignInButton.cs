using TMPro;
using TidyRoom.Core.UI.Common;
using UnityEngine;

namespace TidyRoom.SocialSignIn.UI
{
	public class SocialSignInButton : MonoBehaviour
	{
		[SerializeField]
		private SocialSignInType type;

		[SerializeField]
		private CustomButton button;

		[SerializeField]
		private TextMeshPro label;

		private SocialSignInManager _socialSignInManager;

		public SocialSignInType Type => default(SocialSignInType);

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnClick()
		{
		}

		private void UpdateState()
		{
		}
	}
}
