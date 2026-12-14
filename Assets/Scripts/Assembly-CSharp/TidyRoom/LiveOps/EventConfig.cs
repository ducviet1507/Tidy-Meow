namespace TidyRoom.LiveOps
{
	public abstract class EventConfig
	{
		public int Version;

		public bool TryGetEventStep<T>(int stepIndex, out T step) where T : EventStep
		{
			step = null;
			return false;
		}

		public abstract T[] GetSteps<T>() where T : EventStep;
	}
}
