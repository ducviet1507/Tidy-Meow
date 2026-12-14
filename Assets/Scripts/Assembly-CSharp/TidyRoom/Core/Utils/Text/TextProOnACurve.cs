using TMPro;
using UnityEngine;

namespace TidyRoom.Core.Utils.Text
{
	[ExecuteInEditMode]
	public abstract class TextProOnACurve : MonoBehaviour
	{
		protected TMP_Text m_TextComponent;

		private bool m_forceUpdate;

		protected bool isUpdateEnabled;

		private void Awake()
		{
		}

		protected virtual void Start()
		{
		}

		private void OnEnable()
		{
		}

		public void ForceUpdate()
		{
		}

		public void EnableUpdate(bool enable)
		{
		}

		protected void LateUpdate()
		{
		}

		private void UpdateText()
		{
		}

		protected abstract void UpdateVertices(Vector3 charMidBaselinePos, TMP_TextInfo textInfo, int i);

		protected abstract bool ParametersHaveChanged();

		protected abstract Matrix4x4 ComputeTransformationMatrix(Vector3 charMidBaselinePos, float zeroToOnePos, TMP_TextInfo textInfo, int charIdx);
	}
}
