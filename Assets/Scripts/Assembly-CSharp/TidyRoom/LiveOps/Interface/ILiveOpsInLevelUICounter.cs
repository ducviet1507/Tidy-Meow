using System.Reflection;
using Proto.TidyRoom.Backend;
using UnityEngine;

namespace TidyRoom.LiveOps.Interface
{
	[Obfuscation(Exclude = true)]
	public interface ILiveOpsInLevelUICounter
	{
		LiveOpsType LiveOpsType { get; }

		Bounds GetBounds();
	}
}
