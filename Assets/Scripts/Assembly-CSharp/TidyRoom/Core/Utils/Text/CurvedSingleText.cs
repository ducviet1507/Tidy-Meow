using UnityEngine;

namespace TidyRoom.Core.Utils.Text
{
	[ExecuteInEditMode]
	public class CurvedSingleText : TextMeshProOnAnArc
	{
		private Vector3[] _scaleArray;

		private bool _isAnimating;

		public int ChatCount { get; private set; }

		public void Init()
		{
		}

		public void ResetAllScales()
		{
		}

		public void ShowAllChars()
		{
		}

		private void SetAllScales(Vector3 scale)
		{
		}

		public void SetScaleForCharAtIndex(int index, Vector3 scale)
		{
		}

		private Vector3 GetScaleForIndex(int index)
		{
			return default(Vector3);
		}

		public void AnimationCompleted()
		{
		}

		protected override bool ParametersHaveChanged()
		{
			return false;
		}

		protected override Vector3 GetCharScale(int charIdx)
		{
			return default(Vector3);
		}
	}
}
