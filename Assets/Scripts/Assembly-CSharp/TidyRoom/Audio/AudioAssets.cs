using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace TidyRoom.Audio
{
	[CreateAssetMenu(fileName = "AudioAssets", menuName = "Tidy Room/Audio/AudioAssets")]
	public class AudioAssets : ScriptableObject
	{
		[SerializeField]
		private AudioClip HomeSceneMusic;

		[FormerlySerializedAs("MainSceneMusicVolume")]
		[Range(0f, 1f)]
		[SerializeField]
		private float HomeSceneMusicVolume;

		[SerializeField]
		private AudioClip LevelSceneMusic;

		[Range(0f, 1f)]
		[SerializeField]
		private float LevelSceneMusicVolume;

		[Tooltip("Gain in dB applied on top of both music volumes. AudioSource.volume caps at 1, so a positive value only helps while volume x gain stays below 1.")]
		[Range(-20f, 10f)]
		[SerializeField]
		private float MusicBusDb;

		[Tooltip("Gain in dB applied on top of every SFX Volume.")]
		[Range(-20f, 10f)]
		[SerializeField]
		private float SfxBusDb;

		public List<SfxClipAssets> AudioClipsList;

		[Space(20f)]
		public Dictionary<AudioClipType, SfxClipAssets> AudioClips;

		private static AudioAssets _instance;

		public static void Load()
		{
		}

		public static SfxClipAssets GetSfxClipAssets(AudioClipType type)
		{
			return null;
		}

		public static AudioClip LoadHomeSceneMusic()
		{
			return null;
		}

		public static float GetHomeSceneMusicVolume()
		{
			return 0f;
		}

		public static AudioClip LoadLevelSceneMusic()
		{
			return null;
		}

		public static float GetLevelSceneMusicVolume()
		{
			return 0f;
		}

		public static float GetMusicBusGain()
		{
			return 0f;
		}

		public static float GetSfxBusGain()
		{
			return 0f;
		}

		private static float DbToLinear(float db)
		{
			return 0f;
		}
	}
}
