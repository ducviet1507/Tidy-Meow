using UnityEngine;

namespace TidyRoom.Core.Graphics.ShaderPrewarming
{
	[CreateAssetMenu(fileName = "ShaderPrewarmList", menuName = "Tidy Room/Graphics/Shader Prewarm List", order = 0)]
	public class ShaderPrewarmList : ScriptableObject
	{
		[Tooltip("Materials whose shader variants should be warmed up by drawing a tiny sphere on the splash screen.")]
		public Material[] Materials;

		[Tooltip("Meshes whose vertex layout differs from a sphere (gameplay meshes with UV3). Layout materials are drawn on these so Metal/Vulkan PSOs match gameplay.")]
		public Mesh[] LayoutMeshes;

		[Tooltip("Materials drawn on LayoutMeshes. Use the rainbow set that only appears when the brush paints.")]
		public Material[] LayoutMaterials;

		[Tooltip("Assigned together as sharedMaterials on one extra renderer per layout mesh, matching the in-game chunk combo (sub, base, shadow).")]
		public Material[] LayoutComboMaterials;

		[Tooltip("How many frames the dummy spheres are kept alive before being destroyed. 2 is usually enough to cover forward + shadow caster passes.")]
		[Min(1f)]
		public int FramesToRender;

		[Tooltip("Whether the dummy spheres should cast shadows. Enable so the shadow caster pass variants also get warmed.")]
		public bool CastShadows;
	}
}
