using System.Collections.Generic;
using TidyRoom.Scenes.Level.Data;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Room
{
	public class RoomItemModel
	{
		public const string PhotoKind = "photo";

		public readonly int Index;

		public readonly string Id;

		public readonly int Type;

		public readonly bool IsPhoto;

		public readonly Vector2 Position;

		public readonly Vector2 Scale;

		public readonly float Angle;

		public readonly Sprite Sprite;

		public bool Alive;

		public RoomItemView View;

		public readonly Dictionary<int, float> SharesOn;

		public Vector2[] Poly { get; private set; }

		public Vector2[] Touch { get; private set; }

		public Rect Bounds { get; private set; }

		public RoomItemModel(int index, RoomItemData data, Sprite sprite, RoomItemShape shape)
		{
		}

		private void BuildShape(RoomItemShape shape)
		{
		}

		public bool Contains(Vector2 point)
		{
			return false;
		}
	}
}
