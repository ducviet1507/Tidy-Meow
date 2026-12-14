using TMPro;
using TidyRoom.Core.UI;
using TidyRoom.Core.UI.Common;
using UnityEngine;

namespace TidyRoom.SocialSignIn.UI
{
	public abstract class SocialSignInCommonDialog : BaseDialog
	{
		[SerializeField]
		protected TextMeshPro descriptionText;

		[SerializeField]
		protected CustomButton closeButton;

		protected SocialSignInType Type { get; private set; }

		protected abstract string LocalizationKey { get; }

		protected override void Awake()
		{
		}

		public virtual void Initialize(SocialSignInType type)
		{
		}
	}
}
