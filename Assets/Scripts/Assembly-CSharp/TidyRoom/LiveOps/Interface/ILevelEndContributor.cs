using Proto.TidyRoom.Backend;

namespace TidyRoom.LiveOps.Interface
{
	public interface ILevelEndContributor
	{
		void ContributeToLevelEndRequest(LevelEndRequest request);
	}
}
