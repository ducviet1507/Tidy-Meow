using System.Collections.Generic;
using TidyRoom.Core.Managers;
using TidyRoom.Core.RoomArt;
using TidyRoom.Core.Units;
using TidyRoom.Scenes.Level.Data;
using TidyRoom.Scenes.Level.Room;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Managers
{
	public class RoomManager : IManagerUnit
	{
		private const string RoomSortingLayer = "Background";

		public const int ItemSortingStep = 2;

		private readonly List<RoomItemModel> _items;

		private RoomArtManager _roomArtManager;

		private RemoteConfigManager _remoteConfigManager;

		private RoomLevelArt _art;

		public int Id => 0;

		public IReadOnlyList<RoomItemModel> Items => null;

		public float CoverOwn { get; private set; }

		public RoomView View => null;

		public RoomLevelArt Art => null;

		public int RemoveCount { get; private set; }

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		public void LoadRoom(LevelData level)
		{
		}

		public void ClearRoom()
		{
		}

		public RoomItemModel ItemAt(Vector2 roomPoint)
		{
			return null;
		}

		public bool IsCovered(RoomItemModel item)
		{
			return false;
		}

		public void Remove(RoomItemModel item)
		{
		}

		public void RemoveItems(List<int> indices)
		{
		}

		public void FillRemovedIndices(List<int> indices)
		{
		}

		public int CountRemoved()
		{
			return 0;
		}

		public int CountAlive(int type)
		{
			return 0;
		}

		public List<RoomItemModel> GetAlive(int type, int count)
		{
			return null;
		}
	}
}
