using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace TidyRoom.Core.Graphics.Outline
{
	public class ScreenSpaceOutlinePass : ScriptableRenderPass
	{
		private class MaskPassData
		{
			public RendererListHandle Renderers;
		}

		private class BlitPassData
		{
			public TextureHandle Source;

			public Material Material;

			public int ShaderPass;

			public bool UseScissor;

			public Rect Scissor;
		}

		private const int DilateShaderPass = 0;

		private const int BlurShaderPass = 1;

		private const float ReferenceShortSide = 1080f;

		private static readonly int TexelId;

		private static readonly int ColorId;

		private static readonly int AlphaId;

		private static readonly int RingTextureId;

		private static readonly int RectId;

		private static readonly int BandsId;

		private static readonly int BandParamsId;

		private static readonly Vector4 FullRect;

		private static readonly Vector4 IdentityScaleBias;

		private static readonly List<ShaderTagId> MaskShaderTags;

		private static readonly FilteringSettings MaskFiltering;

		private static readonly RenderStateBlock MaskState;

		private static readonly ShaderTagId[] MaskStateTags;

		private static readonly RenderStateBlock[] MaskStates;

		private readonly ScreenSpaceOutlineFeature.Settings _settings;

		private readonly GraphicsFormat _maskFormat;

		private readonly GraphicsFormat _silhouetteFormat;

		private readonly MSAASamples _maskMsaa;

		private Material _material;

		public ScreenSpaceOutlinePass(ScreenSpaceOutlineFeature.Settings settings)
		{
		}

		public void Setup(Material material)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private static void SetBandGlobals(Camera camera)
		{
		}

		private static bool TryGetArea(Camera camera, int width, int height, out Rect area)
		{
			area = default(Rect);
			return false;
		}

		private static Rect Grow(Rect rect, float margin, int width, int height)
		{
			return default(Rect);
		}

		private void AddFullscreenPass(RenderGraph renderGraph, string name, TextureHandle source, TextureHandle destination, int shaderPass, bool publish, bool useScissor, Rect scissor)
		{
		}
	}
}
