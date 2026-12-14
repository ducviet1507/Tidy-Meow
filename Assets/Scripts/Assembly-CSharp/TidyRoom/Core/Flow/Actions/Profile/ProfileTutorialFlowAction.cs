using TidyRoom.Core.Managers;
using TidyRoom.Core.Profile;
using TidyRoom.Core.Profile.UI;
using TidyRoom.Core.UI.Common.TextBubble;
using TidyRoom.Core.UI.Common.TutorialHand;
using TidyRoom.Scenes.Home.Managers;
using UnityEngine;
using UnityEngine.Rendering;

namespace TidyRoom.Core.Flow.Actions.Profile
{
	public class ProfileTutorialFlowAction : FlowAction
	{
		private const int BlackoutSortingOrder = 450;

		private const int AvatarSortingOrder = 500;

		private const int HandSortingOrder = 550;

		private ProfileManager _profileManager;

		private ProfileAvatarButton _avatarButton;

		private TutorialHand _tutorialHand;

		private TextBubbleView _textBubble;

		private SpriteRenderer _blackout;

		private HomeInputManager _homeInputManager;

		private SortingGroup _avatarSortingGroup;

		private bool _addedSortingGroup;

		private int _defaultSortingOrder;

		private int _defaultSortingLayerId;

		private float _defaultPositionZ;

		public override GameSceneType SceneType => default(GameSceneType);

		public override bool AllowMultiple => false;

		public override void Execute()
		{
		}

		public override void Complete()
		{
		}
	}
}
