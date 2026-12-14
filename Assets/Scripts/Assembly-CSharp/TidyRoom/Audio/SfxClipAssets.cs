using System;
using UnityEngine;

namespace TidyRoom.Audio
{
	[Serializable]
	[CreateAssetMenu(fileName = "SfxClipAssets", menuName = "Tidy Room/Audio/SfxClipAssets")]
	public class SfxClipAssets : ScriptableObject
	{
		public AudioClipType Type;

		public AudioClip[] Clips;

		[Range(0f, 10f)]
		public float Volume;

		public Vector2 PitchDeviation;
	}
}
