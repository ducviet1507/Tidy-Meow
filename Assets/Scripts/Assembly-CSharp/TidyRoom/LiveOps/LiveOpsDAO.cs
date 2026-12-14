using Proto.TidyRoom.Backend;
using TidyRoom.Core.Managers;

namespace TidyRoom.LiveOps
{
	public class LiveOpsDAO
	{
		private readonly SaveManager _saveManager;

		private LiveOpsDataModel Data => null;

		public LiveOpsDAO(SaveManager saveManager)
		{
		}

		public void SetId(LiveOpsType opsTypeType, long id)
		{
		}

		public bool TryGetId(LiveOpsType opsType, out long value)
		{
			value = default(long);
			return false;
		}
	}
}
