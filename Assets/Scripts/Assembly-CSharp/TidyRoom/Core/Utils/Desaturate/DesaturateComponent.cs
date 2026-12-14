using System;
using DG.Tweening;
using UnityEngine;

namespace TidyRoom.Core.Utils.Desaturate
{
	public class DesaturateComponent : MonoBehaviour
	{
		private const string DesaturationShaderName = "Pixel Crush/Desaturation2D";

		private static readonly int DesaturationStrengthID;

		[SerializeField]
		private Shader _desaturationShader;

		private Tuple<SpriteRenderer, Material, Material>[] _spriteMaterialTuple;

		private Sequence _desaturate;

		private bool _isInitialized;

		private void Awake()
		{
		}

		public void Init(bool includeInactive = false)
		{
		}

		public void Stop()
		{
		}

		public Sequence Desaturate(bool desaturated, float duration, Action onComplete = null, bool includeInactive = false, bool setInitialState = false)
		{
			return null;
		}

		public void DesaturateImmediate(bool desaturated)
		{
		}

		private void RestoreOriginalMaterials()
		{
		}

		private void OnDestroy()
		{
		}

		private void DestroyDesaturatedMaterials()
		{
		}
	}
}
