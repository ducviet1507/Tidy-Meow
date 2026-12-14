using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace TidyRoom.Core.Graphics.ShaderPrewarming
{
	public class ShaderPrewarmer : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CPrewarmRoutine_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Camera camera;

			public ShaderPrewarmer _003C_003E4__this;

			private GameObject _003Croot_003E5__2;

			private List<Mesh> _003CspawnedMeshes_003E5__3;

			private int _003Cframes_003E5__4;

			private int _003Cf_003E5__5;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CPrewarmRoutine_003Ed__6(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private const int ArcUvChannel = 3;

		[SerializeField]
		private ShaderVariantCollection shaderVariantCollection;

		[SerializeField]
		private ShaderPrewarmList list;

		private static Mesh _sphereMesh;

		private bool _running;

		public void Prewarm(Camera targetCamera = null)
		{
		}

		[IteratorStateMachine(typeof(_003CPrewarmRoutine_003Ed__6))]
		private IEnumerator PrewarmRoutine(Camera camera)
		{
			return null;
		}

		private void SpawnSphereDraws(Transform root, int layer, ShadowCastingMode shadowMode)
		{
		}

		private void SpawnLayoutDraws(Transform root, int layer, ShadowCastingMode shadowMode, List<Mesh> spawnedMeshes)
		{
		}

		private static Mesh PrepareLayoutMesh(Mesh source)
		{
			return null;
		}

		private static void SpawnDraw(Transform root, int layer, ShadowCastingMode shadowMode, Mesh mesh, Material material, int index)
		{
		}

		private static void SpawnComboDraw(Transform root, int layer, ShadowCastingMode shadowMode, Mesh mesh, Material[] materials, int index)
		{
		}

		private static void ConfigureRenderer(MeshRenderer meshRenderer, ShadowCastingMode shadowMode)
		{
		}

		private static int PickLayerForCamera(Camera camera)
		{
			return 0;
		}

		private static Mesh GetSphereMesh()
		{
			return null;
		}
	}
}
