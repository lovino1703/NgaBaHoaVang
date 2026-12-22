using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using NgaBaHoaVang.Core;

namespace NgaBaHoaVang.UI
{
    /// <summary>
    /// Bảng Cài đặt âm thanh (BGM / Ambience / SFX) và chế độ màn hình (Toàn màn hình / Cửa sổ),
    /// dùng chung cho cả MainMenuScene và GameplayScene. Lưu gọn vào MetaSave.json khi Đóng hoặc bấm Mặc định.
    /// </summary>
    public class SettingsUI : MonoBehaviour
    {
        private const float DefaultBgmVolume = 0.70f;
        private const float DefaultAmbienceVolume = 0.65f;
        private const float DefaultSfxVolume = 0.85f;
        private const bool DefaultFullscreen = true;
        private const float SfxPreviewDebounceSeconds = 0.15f;

        [Header("Khung chính")]
        [SerializeField] private GameObject rootPanel;

        [Header("3 Thanh trượt âm lượng")]
        [SerializeField] private Slider bgmSlider;
        [SerializeField] private TMP_Text bgmPercentText;
        [SerializeField] private Slider ambienceSlider;
        [SerializeField] private TMP_Text ambiencePercentText;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private TMP_Text sfxPercentText;

        [Header("Chế độ hiển thị & Nút chức năng")]
        [SerializeField] private Button fullscreenToggleButton;
        [SerializeField] private TMP_Text fullscreenStatusLabel;
        [SerializeField] private Button resetDefaultButton;
        [SerializeField] private Button closeButton;

        private bool _isShowing;
        private bool _isFullscreen = DefaultFullscreen;
        private bool _hasPendingSave;
        private float _lastSfxPreviewTime = -10f;

        public bool IsOpen => rootPanel != null && rootPanel.activeSelf;

        private void Awake()
        {
            DisableSelectableNavigation(bgmSlider);
            DisableSelectableNavigation(ambienceSlider);
            DisableSelectableNavigation(sfxSlider);
            DisableSelectableNavigation(fullscreenToggleButton);
            DisableSelectableNavigation(resetDefaultButton);
            DisableSelectableNavigation(closeButton);

            if (bgmSlider != null) bgmSlider.onValueChanged.AddListener(OnBgmSliderChanged);
            if (ambienceSlider != null) ambienceSlider.onValueChanged.AddListener(OnAmbienceSliderChanged);
            if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(OnSfxSliderChanged);
            if (fullscreenToggleButton != null) fullscreenToggleButton.onClick.AddListener(OnFullscreenToggleClicked);
            if (resetDefaultButton != null) resetDefaultButton.onClick.AddListener(OnResetDefaultClicked);
            if (closeButton != null) closeButton.onClick.AddListener(Hide);

            if (!_isShowing && rootPanel != null)
            {
                rootPanel.SetActive(false);
            }
        }

        private void Update()
        {
            if (IsOpen && Input.GetKeyDown(KeyCode.Escape))
            {
                Hide();
            }
        }

        public void Toggle()
        {
            if (IsOpen) Hide();
            else Show();
        }

        public void Show()
        {
            if (rootPanel == null) return;

            _isShowing = true;
            _hasPendingSave = false;

            MetaSaveData meta = SaveSystem.LoadMeta();
            float bgm = AudioManager.Instance != null ? AudioManager.Instance.BgmVolume : Mathf.Clamp01(meta.bgmVolume);
            float amb = AudioManager.Instance != null ? AudioManager.Instance.AmbienceVolume : Mathf.Clamp01(meta.ambienceVolume);
            float sfx = AudioManager.Instance != null ? AudioManager.Instance.SfxVolume : Mathf.Clamp01(meta.sfxVolume);
            _isFullscreen = meta.isFullscreen;

            SyncControlsWithoutNotify(bgm, amb, sfx, _isFullscreen);
            rootPanel.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(null);
            AudioManager.Instance?.PlaySfx("ui_click");
        }

        public void Hide()
        {
            if (_hasPendingSave)
            {
                SaveCurrentSettingsToDisk();
            }

            _isShowing = false;
            if (rootPanel != null)
            {
                rootPanel.SetActive(false);
            }
            EventSystem.current?.SetSelectedGameObject(null);
            AudioManager.Instance?.PlaySfx("ui_click", 0.75f);
        }

        private void OnBgmSliderChanged(float value)
        {
            UpdatePercentText(bgmPercentText, value);
            ApplyVolumesRealTime(saveToDisk: false);
            _hasPendingSave = true;
        }

        private void OnAmbienceSliderChanged(float value)
        {
            UpdatePercentText(ambiencePercentText, value);
            ApplyVolumesRealTime(saveToDisk: false);
            _hasPendingSave = true;
        }

        private void OnSfxSliderChanged(float value)
        {
            UpdatePercentText(sfxPercentText, value);
            ApplyVolumesRealTime(saveToDisk: false);
            _hasPendingSave = true;

            if (Time.unscaledTime - _lastSfxPreviewTime >= SfxPreviewDebounceSeconds)
            {
                _lastSfxPreviewTime = Time.unscaledTime;
                AudioManager.Instance?.PlaySfx("ui_click", 0.85f);
            }
        }

        private void OnFullscreenToggleClicked()
        {
            EventSystem.current?.SetSelectedGameObject(null);
            _isFullscreen = !_isFullscreen;
            Screen.fullScreen = _isFullscreen;

            MetaSaveData meta = SaveSystem.LoadMeta();
            meta.isFullscreen = _isFullscreen;
            _hasPendingSave = true;

            UpdateFullscreenLabel();
            AudioManager.Instance?.PlaySfx("ui_click");
        }

        private void OnResetDefaultClicked()
        {
            EventSystem.current?.SetSelectedGameObject(null);
            _isFullscreen = DefaultFullscreen;
            Screen.fullScreen = _isFullscreen;

            SyncControlsWithoutNotify(DefaultBgmVolume, DefaultAmbienceVolume, DefaultSfxVolume, _isFullscreen);

            MetaSaveData meta = SaveSystem.LoadMeta();
            meta.bgmVolume = DefaultBgmVolume;
            meta.ambienceVolume = DefaultAmbienceVolume;
            meta.sfxVolume = DefaultSfxVolume;
            meta.isFullscreen = DefaultFullscreen;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetVolumes(DefaultBgmVolume, DefaultAmbienceVolume, DefaultSfxVolume, saveToDisk: true);
            }
            else
            {
                SaveSystem.SaveMeta();
            }

            _hasPendingSave = false;
            AudioManager.Instance?.PlaySfx("ui_click");
        }

        private void ApplyVolumesRealTime(bool saveToDisk)
        {
            float bgm = bgmSlider != null ? bgmSlider.value : DefaultBgmVolume;
            float amb = ambienceSlider != null ? ambienceSlider.value : DefaultAmbienceVolume;
            float sfx = sfxSlider != null ? sfxSlider.value : DefaultSfxVolume;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetVolumes(bgm, amb, sfx, saveToDisk);
            }
            else
            {
                MetaSaveData meta = SaveSystem.LoadMeta();
                meta.bgmVolume = Mathf.Clamp01(bgm);
                meta.ambienceVolume = Mathf.Clamp01(amb);
                meta.sfxVolume = Mathf.Clamp01(sfx);
                if (saveToDisk) SaveSystem.SaveMeta();
            }
        }

        private void SaveCurrentSettingsToDisk()
        {
            MetaSaveData meta = SaveSystem.LoadMeta();
            meta.isFullscreen = _isFullscreen;
            ApplyVolumesRealTime(saveToDisk: true);
            _hasPendingSave = false;
        }

        private void SyncControlsWithoutNotify(float bgm, float amb, float sfx, bool fullscreen)
        {
            if (bgmSlider != null) bgmSlider.SetValueWithoutNotify(Mathf.Clamp01(bgm));
            if (ambienceSlider != null) ambienceSlider.SetValueWithoutNotify(Mathf.Clamp01(amb));
            if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(Mathf.Clamp01(sfx));

            UpdatePercentText(bgmPercentText, bgm);
            UpdatePercentText(ambiencePercentText, amb);
            UpdatePercentText(sfxPercentText, sfx);
            UpdateFullscreenLabel();
        }

        private void UpdateFullscreenLabel()
        {
            if (fullscreenStatusLabel != null)
            {
                fullscreenStatusLabel.text = _isFullscreen
                    ? "Toàn màn hình (Bật)"
                    : "Cửa sổ (Tắt toàn màn hình)";
            }
        }

        private static void UpdatePercentText(TMP_Text label, float value)
        {
            if (label != null)
            {
                label.text = $"{Mathf.RoundToInt(Mathf.Clamp01(value) * 100f)}%";
            }
        }

        private static void DisableSelectableNavigation(Selectable selectable)
        {
            if (selectable == null) return;
            Navigation nav = selectable.navigation;
            nav.mode = Navigation.Mode.None;
            selectable.navigation = nav;
        }
    }
}
