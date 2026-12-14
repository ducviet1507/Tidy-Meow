using TidyRoom.Core.Inventory;
using TidyRoom.Scenes.Level.Managers;
using TidyRoom.Scenes.Level.UI.Tutorial;

namespace TidyRoom.Core.Flow.Actions.LevelTutorial
{
	public class BoosterTutorialFlowAction : LevelTutorialFlowAction
	{
		private const string LogTag = "[BoosterTutorialFlowAction]";

		private const string TutorialLocalization = "{0}_TUTORIAL";

		private const float ButtonRadius = 0.35f;

		public const string StatusStarted = "Started";

		public const string StatusCompleted = "Completed";

		private readonly LevelBoosterManager _boosterManager;

		private LevelTutorialView _view;

		private bool _isOnButton;

		private bool _hasShown;

		public BoosterType BoosterType { get; }

		public BoosterTutorialFlowAction(BoosterType boosterType)
		{
		}

		public static string GetShownKey(BoosterType boosterType)
		{
			return null;
		}

		public static string GetFreeKey(BoosterType boosterType)
		{
			return null;
		}

		public static string GetDoneKey(BoosterType boosterType)
		{
			return null;
		}

		protected override void Begin()
		{
		}

		protected override void Tick()
		{
		}

		private bool CanPressAct()
		{
			return false;
		}

		protected override void End()
		{
		}

		protected override void Detach()
		{
		}

		private void ShowButtonStep()
		{
		}

		private void OnBoosterUsed(BoosterType boosterType)
		{
		}
	}
}
