using Google.Protobuf;
using TidyRoom.Core.Units;

namespace TidyRoom.LiveOps
{
	public abstract class ALiveOpsManager : IManagerUnit, IInitializableUnit
	{
		public bool IsExpired { get; protected set; }

		public abstract int Id { get; }

		public abstract void Bind();

		public abstract void Clear();

		public abstract void Initialize();

		public abstract void SetNewData<T>(T data) where T : ALiveOpsData;

		public abstract void UpdateData<T>(T data) where T : ALiveOpsData;

		public abstract void SyncData<T>(T data) where T : IMessage;

		public abstract long LoadLocalData();

		public abstract bool IsEligible();

		public abstract bool CheckLiveOpsExpired();

		public abstract void Expire();
	}
}
