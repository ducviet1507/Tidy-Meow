using TMPro;
using UnityEngine;

namespace TidyRoom.Core.Utils.Text
{
	[ExecuteInEditMode]
	public class TextMeshProOnAnArc : TextProOnACurve
	{
		public float CurveAngle;

		public float Radius;

		private float _oldCurveAngle;

		private float _oldRadius;

		public TMP_Text GetTextComponent()
		{
			return null;
		}

		protected override void UpdateVertices(Vector3 charMidBaselinePos, TMP_TextInfo textInfo, int i)
		{
		}

		protected override bool ParametersHaveChanged()
		{
			return false;
		}

		protected override Matrix4x4 ComputeTransformationMatrix(Vector3 charMidBaselinePos, float zeroToOnePos, TMP_TextInfo textInfo, int charIdx)
		{
			return default(Matrix4x4);
		}

		private float LineBottom(TMP_TextInfo textInfo, int lineNumber, int charIdx)
		{
			return 0f;
		}

		protected virtual Vector3 GetCharScale(int charIdx)
		{
			return default(Vector3);
		}
	}
}
