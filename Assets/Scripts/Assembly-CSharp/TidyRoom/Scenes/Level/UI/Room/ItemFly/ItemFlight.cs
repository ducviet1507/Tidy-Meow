using DG.Tweening;
using TidyRoom.Scenes.Level.UI.Room.ItemFly.Shadow;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Room.ItemFly
{
	public class ItemFlight
	{
		public SpriteRenderer Flyer;

		public BasketView View;

		public Vector3 Start;

		public Vector3 Hover;

		public Vector3 Inside;

		public Vector3 StartScale;

		public Vector3 EndScale;

		public float Delay;

		public float BaseTravel;

		public ItemFlyShadow Shadow;

		public int MouthOrder;

		private const int RaisedSortingOrder = 228;

		private int _order;

		public Transform Transform => null;

		public float Distance => 0f;

		public float Side => 0f;

		public void EnterMouth()
		{
		}

		public void DrawRaised()
		{
		}

		public void DrawAtOwnOrder()
		{
		}

		public Sequence Sequence()
		{
			return null;
		}

		public Vector3 StartScaled(float x, float y)
		{
			return default(Vector3);
		}

		public Vector3 EndScaled(float x, float y)
		{
			return default(Vector3);
		}
	}
}
