using TidyRoom.Scenes.Level.Room;
using UnityEngine;

namespace TidyRoom.Core.RoomArt
{
	public interface IRoomArtSource
	{
		Sprite Background(string background);

		Sprite Item(string itemId);

		RoomItemShape Shape(string itemId);
	}
}
