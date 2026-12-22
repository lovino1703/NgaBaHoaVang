using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NgaBaHoaVang.Core
{
    /// <summary>
    /// Quản lý âm thanh 3 kênh độc lập: BGM (nhạc nền), Ambience (mưa/sông/đêm) và SFX (hiệu ứng).
    /// Tự động đồng bộ mức âm lượng với MetaSave.json.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Serializable]
        public class SfxEntry
        {
            public string key;
            public AudioClip clip;
        }

        [Header("Nguồn phát 3 kênh")]
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioSource ambienceSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Thư viện SFX đặt tên sẵn")]
        [SerializeField] private List<SfxEntry> sfxLibrary = new List<SfxEntry>();

        private readonly Dictionary<string, AudioClip> _sfxLookup = new Dictionary<string, AudioClip>(StringComparer.OrdinalIgnoreCase);
        private Coroutine _bgmFadeCoroutine;
        private float _bgmVolume = 0.7f;
        private float _ambienceVolume = 0.65f;
        private float _sfxVolume = 0.85f;
        private float _currentAmbienceScale = 1f;

        public float BgmVolume => _bgmVolume;
        public float AmbienceVolume => _ambienceVolume;
        public float SfxVolume => _sfxVolume;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            EnsureAudioSources();
            RebuildSfxLookup();
            LoadVolumesFromMeta();
        }

        /// <summary>
        /// Tự tạo AudioSource nếu chưa được kéo thả trong Inspector.
        /// </summary>
        private void EnsureAudioSources()
        {
            if (bgmSource == null)
            {
                bgmSource = gameObject.AddComponent<AudioSource>();
                bgmSource.loop = true;
                bgmSource.playOnAwake = false;
            }

            if (ambienceSource == null)
            {
                ambienceSource = gameObject.AddComponent<AudioSource>();
                ambienceSource.loop = true;
                ambienceSource.playOnAwake = false;
            }

            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
            }
        }

        public void RebuildSfxLookup()
        {
            _sfxLookup.Clear();
            foreach (var entry in sfxLibrary)
            {
                if (entry != null && !string.IsNullOrEmpty(entry.key) && entry.clip != null)
                {
                    _sfxLookup[entry.key] = entry.clip;
                }
            }
        }

        private void LoadVolumesFromMeta()
        {
            MetaSaveData meta = SaveSystem.LoadMeta();
            _bgmVolume = Mathf.Clamp01(meta.bgmVolume);
            _ambienceVolume = Mathf.Clamp01(meta.ambienceVolume);
            _sfxVolume = Mathf.Clamp01(meta.sfxVolume);
            ApplyVolumes();
        }

        private void ApplyVolumes()
        {
            if (bgmSource != null && _bgmFadeCoroutine == null)
            {
                bgmSource.volume = _bgmVolume;
            }
            if (ambienceSource != null)
            {
                ambienceSource.volume = _ambienceVolume * _currentAmbienceScale;
            }
            // Giữ sfxSource.volume = 1f vì PlayOneShot đã nhân trực tiếp với _sfxVolume (tránh suy giảm thành _sfxVolume²)
            if (sfxSource != null) sfxSource.volume = 1f;
        }

        /// <summary>
        /// Cập nhật âm lượng real-time; chỉ ghi MetaSave.json ra ổ đĩa khi saveToDisk == true (tránh ghi JSON mỗi frame lúc kéo Slider).
        /// </summary>
        public void SetVolumes(float bgm, float ambience, float sfx, bool saveToDisk = true)
        {
            _bgmVolume = Mathf.Clamp01(bgm);
            _ambienceVolume = Mathf.Clamp01(ambience);
            _sfxVolume = Mathf.Clamp01(sfx);
            ApplyVolumes();

            MetaSaveData meta = SaveSystem.LoadMeta();
            meta.bgmVolume = _bgmVolume;
            meta.ambienceVolume = _ambienceVolume;
            meta.sfxVolume = _sfxVolume;

            if (saveToDisk)
            {
                SaveSystem.SaveMeta();
            }
        }

        /// <summary>
        /// Chuyển nhạc nền mượt mà (fade out -> đổi clip -> fade in).
        /// </summary>
        public void PlayBgm(AudioClip clip, float fadeDuration = 0.8f)
        {
            if (clip == null) return;
            if (bgmSource.clip == clip && bgmSource.isPlaying) return;

            if (_bgmFadeCoroutine != null)
            {
                StopCoroutine(_bgmFadeCoroutine);
            }
            _bgmFadeCoroutine = StartCoroutine(FadeBgmRoutine(clip, fadeDuration));
        }

        private IEnumerator FadeBgmRoutine(AudioClip newClip, float duration)
        {
            float half = Mathf.Max(0.05f, duration * 0.5f);
            float startVol = bgmSource.volume;

            if (bgmSource.isPlaying)
            {
                for (float t = 0f; t < half; t += Time.unscaledDeltaTime)
                {
                    bgmSource.volume = Mathf.Lerp(startVol, 0f, t / half);
                    yield return null;
                }
            }

            bgmSource.clip = newClip;
            bgmSource.Play();

            for (float t = 0f; t < half; t += Time.unscaledDeltaTime)
            {
                bgmSource.volume = Mathf.Lerp(0f, _bgmVolume, t / half);
                yield return null;
            }

            bgmSource.volume = _bgmVolume;
            _bgmFadeCoroutine = null;
        }

        /// <summary>
        /// Phát âm thanh môi trường lặp lại (mưa, nước sông, côn trùng đêm).
        /// </summary>
        public void PlayAmbience(AudioClip clip, float intensityScale = 1f)
        {
            if (clip == null) return;
            _currentAmbienceScale = Mathf.Clamp01(intensityScale);
            if (ambienceSource.clip != clip)
            {
                ambienceSource.clip = clip;
                ambienceSource.Play();
            }
            else if (!ambienceSource.isPlaying)
            {
                ambienceSource.Play();
            }

            ambienceSource.volume = _ambienceVolume * _currentAmbienceScale;
        }

        public void StopAmbience()
        {
            if (ambienceSource != null && ambienceSource.isPlaying)
            {
                ambienceSource.Stop();
            }
        }

        /// <summary>
        /// Phát hiệu ứng âm thanh theo tên đã đăng ký trong sfxLibrary.
        /// </summary>
        public void PlaySfx(string key, float volumeScale = 1f)
        {
            if (string.IsNullOrEmpty(key)) return;
            if (_sfxLookup.TryGetValue(key, out AudioClip clip) && clip != null)
            {
                sfxSource.PlayOneShot(clip, _sfxVolume * Mathf.Clamp01(volumeScale));
            }
        }

        /// <summary>
        /// Phát hiệu ứng âm thanh trực tiếp từ AudioClip.
        /// </summary>
        public void PlaySfxClip(AudioClip clip, float volumeScale = 1f)
        {
            if (clip == null) return;
            sfxSource.PlayOneShot(clip, _sfxVolume * Mathf.Clamp01(volumeScale));
        }
    }
}
