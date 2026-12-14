using UnityEngine;

namespace TidyRoom.Core.Graphics.Outline
{
	public static class OutlineTargets
	{
		public const uint RenderingLayer = 256u;

		public const float OuterFade = 3.5f;

		public static object Owner { get; private set; }

		public static bool Active => false;

		public static Color Color { get; private set; }

		public static float Thickness { get; private set; }

		public static float Alpha { get; set; }

		public static Bounds? Area { get; set; }

		public static Texture BandTexture { get; set; }

		public static float BandOffset { get; set; }

		public static void Set(object owner, Color color, float thickness)
		{
		}

		public static void Clear(object owner)
		{
		}

		public static void SetLayer(Renderer renderer, bool outlined)
		{
		}
	}
}
