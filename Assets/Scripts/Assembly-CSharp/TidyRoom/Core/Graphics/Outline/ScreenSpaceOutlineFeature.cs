using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TidyRoom.Core.Graphics.Outline
{
	public class ScreenSpaceOutlineFeature : ScriptableRendererFeature
	{
		[Serializable]
		public class Settings
		{
			[Tooltip("Must run before the transparents: the composite quad (OutlineComposite) is a transparent renderer that samples this pass's result.")]
			public RenderPassEvent PassEvent;

			[Tooltip("Runs only on game cameras that render one of these layers, i.e. the camera that draws the targets. In TidyRoom that is the UI overlay camera.")]
			public LayerMask CameraLayers;

			[Tooltip("Mask resolution relative to the camera target. Lower is cheaper; the dilate samples grow with the stroke radius in mask pixels.")]
			[Range(0.25f, 1f)]
			public float MaskScale;

			[Tooltip("Cap on the stroke radius in mask pixels. The dilate shader stops at 12 rings.")]
			[Range(1f, 12f)]
			public float MaxRadius;

			[Tooltip("Blur passes that smooth the dilated contour. The composite sets the outer fade itself (OutlineTargets.OuterFade), so one is enough.")]
			[Range(0f, 4f)]
			public int BlurPasses;

			[Tooltip("MSAA samples of the mask, where the platform supports them. Meshes need them for smooth edges; sprites get theirs from alpha, so 1 is enough for them.")]
			public int MaskMsaaSamples;
		}

		[SerializeField]
		private Shader shader;

		[SerializeField]
		private Settings settings;

		private Material _material;

		private ScreenSpaceOutlinePass _pass;

		public override void Create()
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}
	}
}
