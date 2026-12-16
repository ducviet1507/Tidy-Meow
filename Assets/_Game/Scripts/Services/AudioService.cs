using System.Collections.Generic;
using TidyMeow.Data;
using UnityEngine;

namespace TidyMeow.Services
{
    public interface IAudioService
    {
        void Play(Sfx sfx);
        void PlayMusic(AudioClip clip);
    }

    public class AudioService : MonoBehaviour, IAudioService
    {
        [SerializeField] private AudioSource _sfxSource;
        [SerializeField] private AudioSource _musicSource;

        private readonly Dictionary<Sfx, AudioClip> _clips = new Dictionary<Sfx, AudioClip>();

        public void Init(GameTheme theme)
        {
            _clips.Clear();
            if (theme.Sfx == null) return;
            foreach (var entry in theme.Sfx)
                if (entry.Clip != null) _clips[entry.Id] = entry.Clip;
        }

        public void Play(Sfx sfx)
        {
            if (_sfxSource != null && _clips.TryGetValue(sfx, out var clip)) _sfxSource.PlayOneShot(clip);
        }

        public void PlayMusic(AudioClip clip)
        {
            if (_musicSource == null || clip == null) return;
            _musicSource.clip = clip;
            _musicSource.loop = true;
            _musicSource.Play();
        }
    }
}
