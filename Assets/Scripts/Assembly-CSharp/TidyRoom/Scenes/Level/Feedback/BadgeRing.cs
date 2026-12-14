using TMPro;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Feedback
{
	public static class BadgeRing
	{
		private static readonly int FillId;

		private static readonly int UVRectId;

		private static readonly int StartAngleId;

		private static readonly int ClockwiseId;

		public static void SetFill(SpriteRenderer fill, Transform capPivot, SpriteRenderer cap, Transform startCapPivot, SpriteRenderer startCap, float capDegrees, float minArcDegrees, float progress, ref MaterialPropertyBlock block)
		{
		}

		public static void SetText(TMP_Text text, string value)
		{
		}

		public static float FitCaption(TMP_Text caption, TMP_Text shadow, float fontSize)
		{
			return 0f;
		}

		public static void SetCountdownNumber(float remaining, ref int shownNumber, TMP_Text text, TMP_Text shadow, TMP_Text glow, Vector3 restScale, float punchScale, float punchDuration)
		{
		}

		public static void SetNumber(TMP_Text text, TMP_Text shadow, TMP_Text glow, int number)
		{
		}

		public static void ResetPunch(Transform number, Vector3 restScale)
		{
		}

		private static void SetCap(SpriteRenderer cap, bool isShown, float alpha)
		{
		}

		private static Vector4 UVRect(Sprite sprite)
		{
			return default(Vector4);
		}
	}
}
