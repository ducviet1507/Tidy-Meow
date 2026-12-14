using System.Collections.Generic;
using TidyRoom.Audio;
using TidyRoom.Core.Database;
using TidyRoom.Core.Units;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Core.Managers
{
	public class AudioManager : IManagerUnit, IInitializableUnit
	{
		private readonly List<AudioSource> _soundSources;

		private AudioSource _musicSource;

		private bool _sfxMute;

		private Dictionary<AudioClipType, float> _audioStartTimeDict;

		private bool _isHomeSceneMusicPlaying;

		private bool _isLevelSceneMusicPlaying;

		private AudioClip _currentMusicClip;

		private DatabaseService _databaseService;

		private LevelManager _levelManager;

		private SceneChangeManager _sceneChangeManager;

		public static readonly float[] PitchScale;

		public int Id => 0;

		public static float GetPitch(int scale)
		{
			return 0f;
		}

		public void Bind()
		{
		}

		public void Initialize()
		{
		}

		public void Clear()
		{
		}

		private void OnSceneReady(GameSceneType sceneType)
		{
		}

		private void OnSceneChange(GameSceneType beforeScene)
		{
		}

		public void PlayLevelSceneMusic()
		{
		}

		private void UpdateState()
		{
		}

		public bool IsSfxActive()
		{
			return false;
		}

		public bool IsMusicActive()
		{
			return false;
		}

		private void PlayHomeSceneMusic()
		{
		}

		private void LoadHomeSceneMusic()
		{
		}

		private void LoadLevelSceneMusic()
		{
		}

		private void ForceStopMusic()
		{
		}

		private void ForceStopAllSfx()
		{
		}

		private AudioSource GetFreeSoundSource()
		{
			return null;
		}

		private AudioSource AddSoundSource()
		{
			return null;
		}

		public void PlaySound(AudioClipType type, float offset = 0.04f, float pitch = 1f, float volumeMult = 1f)
		{
		}

		private bool CanPlayAudio(AudioClipType type, float offset)
		{
			return false;
		}

		public void UnmuteSfx()
		{
		}

		public void MuteSfx()
		{
		}

		public void UnmuteMusic()
		{
		}

		public void MuteMusic()
		{
		}

		public void StopSfx()
		{
		}

		public void TryStopLevelMusic()
		{
		}

		public void RestartLevelMusic()
		{
		}
	}
}
