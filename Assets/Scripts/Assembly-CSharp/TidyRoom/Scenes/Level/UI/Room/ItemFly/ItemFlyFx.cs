using System.Collections.Generic;
using DG.Tweening;
using TidyRoom.Scenes.Level.UI.Room.ItemFly.EnterStars;
using TidyRoom.Scenes.Level.UI.Room.ItemFly.Shadow;
using TidyRoom.Scenes.Level.UI.Room.ItemFly.Trail;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Room.ItemFly
{
	public class ItemFlyFx
	{
		private const string LogTag = "[ItemFlyFx]";

		private const int TrailPrewarmCount = 16;

		private const int ShadowPrewarmCount = 24;

		private readonly Dictionary<BasketView, Tween> _squashes;

		private readonly ItemFlyTrails _trails;

		private readonly ItemFlyShadows _shadows;

		private readonly ItemFlyEnterStarsPool _enterStars;

		public Sequence Fly(ItemFlight flight)
		{
			return null;
		}

		public ItemFlyShadow AttachShadow(SpriteRenderer flyer)
		{
			return null;
		}

		public void Prewarm(RoomHudView hud)
		{
		}

		private static void CheckMouthMasks(RoomHudView hud)
		{
		}

		public void Detach(SpriteRenderer flyer)
		{
		}

		public void Stop()
		{
		}

		public void Land(ItemFlight flight)
		{
		}

		public void SquashBasket(BasketView view, float amount, float duration, int bounces)
		{
		}

		private static void SetLocalY(Transform t, float y)
		{
		}
	}
}
