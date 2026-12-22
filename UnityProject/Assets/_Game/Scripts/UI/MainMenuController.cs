using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NgaBaHoaVang.Core;
using NgaBaHoaVang.Data;

namespace NgaBaHoaVang.UI
{
    /// <summary>
    /// Điều khiển màn hình Menu Chính (MainMenuScene):
    /// Chơi Mới, Tiếp Tục, Chọn Đêm (mở khóa sau khi đạt ít nhất 1 Ending), Bộ Sưu Tập Kết Thúc (5/5) và Thoát.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("Dữ liệu dự phòng khi khởi động từ MainMenuScene")]
        [SerializeField] private GameDatabaseSO fallbackDatabase;
        [SerializeField] private AudioClip mainMenuBgm;

        [Header("Các nút điều hướng chính")]
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private TMP_Text continueButtonLabel;
        [SerializeField] private Button nightSelectButton;
        [SerializeField] private TMP_Text nightSelectButtonLabel;
        [SerializeField] private Button endingGalleryButton;
        [SerializeField] private TMP_Text endingGalleryButtonLabel;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;

        [Header("Thông báo phụ & Popup")]
        [SerializeField] private TMP_Text statusHintText;
        [SerializeField] private NightSelectUI nightSelectUI;
        [SerializeField] private EndingGalleryUI endingGalleryUI;
        [SerializeField] private SettingsUI settingsUI;
        [SerializeField] private ConfirmDialogUI confirmDialogUI;

        private void Awake()
        {
            if (newGameButton != null) newGameButton.onClick.AddListener(OnNewGameClicked);
            if (continueButton != null) continueButton.onClick.AddListener(OnContinueClicked);
            if (nightSelectButton != null) nightSelectButton.onClick.AddListener(OnNightSelectClicked);
            if (endingGalleryButton != null) endingGalleryButton.onClick.AddListener(OnEndingGalleryClicked);
            if (settingsButton != null) settingsButton.onClick.AddListener(OnSettingsClicked);
            if (quitButton != null) quitButton.onClick.AddListener(OnQuitClicked);
        }

        private void Start()
        {
            EnsureCoreManagers();
            GameManager.Instance?.SetGameState(GameState.MainMenu);
            AudioManager.Instance?.StopAmbience();
            if (mainMenuBgm != null)
            {
                AudioManager.Instance?.PlayBgm(mainMenuBgm);
            }
            RefreshMenuState();
        }

        /// <summary>
        /// Đảm bảo GameManager và AudioManager luôn tồn tại kể cả khi mở trực tiếp MainMenuScene.
        /// </summary>
        private void EnsureCoreManagers()
        {
            if (AudioManager.Instance == null)
            {
                GameObject audioObj = new GameObject("_AudioManager");
                audioObj.AddComponent<AudioManager>();
            }

            if (GameManager.Instance == null)
            {
                GameObject gmObj = new GameObject("_CoreManagers");
                gmObj.AddComponent<StoryFlagManager>();
                GameManager gm = gmObj.AddComponent<GameManager>();
                AssignFallbackDatabaseIfNeeded(gm);
            }
            else
            {
                AssignFallbackDatabaseIfNeeded(GameManager.Instance);
            }
        }

        private void AssignFallbackDatabaseIfNeeded(GameManager gm)
        {
            if (gm == null || gm.Database != null || fallbackDatabase == null) return;

            var field = typeof(GameManager).GetField("database",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            field?.SetValue(gm, fallbackDatabase);
        }

        /// <summary>
        /// Cập nhật trạng thái nút Tiếp Tục, Chọn Đêm và tiến độ Bộ Sưu Tập Kết Thúc từ SaveSystem.
        /// </summary>
        public void RefreshMenuState()
        {
            bool hasActiveRun = SaveSystem.HasActiveRun();
            if (continueButton != null)
            {
                continueButton.interactable = hasActiveRun;
            }

            if (continueButtonLabel != null)
            {
                if (hasActiveRun)
                {
                    RunSaveData run = SaveSystem.LoadRun();
                    continueButtonLabel.text = $"Tiếp Tục (Đêm {run.currentNight})";
                }
                else
                {
                    continueButtonLabel.text = "Tiếp Tục";
                }
            }

            bool nightSelectUnlocked = SaveSystem.IsNightSelectUnlocked();
            if (nightSelectButton != null)
            {
                nightSelectButton.interactable = nightSelectUnlocked;
            }

            if (nightSelectButtonLabel != null)
            {
                nightSelectButtonLabel.text = nightSelectUnlocked
                    ? "Chọn Đêm"
                    : "Chọn Đêm (Khóa)";
            }

            int totalEndings = GetTotalEndingsCount();
            int unlockedEndings = SaveSystem.GetUnlockedEndingCount();
            if (endingGalleryButtonLabel != null)
            {
                endingGalleryButtonLabel.text = $"Bộ Sưu Tập Kết Thúc ({unlockedEndings}/{totalEndings})";
            }

            if (statusHintText != null)
            {
                statusHintText.text = nightSelectUnlocked
                    ? "Đã mở khóa Chọn Đêm — Bạn có thể quay lại chơi từ đầu các đêm bạn đã từng đặt chân tới."
                    : "Hoàn thành ít nhất 1 Kết thúc bất kỳ để mở khóa tính năng Chọn Đêm.";
            }
        }

        private int GetTotalEndingsCount()
        {
            if (GameManager.Instance != null &&
                GameManager.Instance.Database != null &&
                GameManager.Instance.Database.endings != null &&
                GameManager.Instance.Database.endings.Count > 0)
            {
                return GameManager.Instance.Database.endings.Count;
            }

            return 5;
        }

        private void OnNewGameClicked()
        {
            AudioManager.Instance?.PlaySfx("ui_click");
            if (SaveSystem.HasActiveRun() && confirmDialogUI != null)
            {
                confirmDialogUI.Show(
                    "Bắt Đầu Lượt Chơi Mới?",
                    "Bạn đang có một lượt chơi dang dở. Bắt đầu Chơi Mới sẽ thay thế lượt Tiếp Tục hiện tại (các Checkpoint Chọn Đêm và Bộ Sưu Tập Kết Thúc vẫn được giữ nguyên).",
                    () => GameManager.Instance?.StartNewGame(),
                    "Chơi Mới",
                    "Hủy");
                return;
            }

            GameManager.Instance?.StartNewGame();
        }

        private void OnContinueClicked()
        {
            AudioManager.Instance?.PlaySfx("ui_click");
            GameManager.Instance?.ContinueGame();
        }

        private void OnNightSelectClicked()
        {
            AudioManager.Instance?.PlaySfx("ui_click");
            nightSelectUI?.Show();
        }

        private void OnEndingGalleryClicked()
        {
            AudioManager.Instance?.PlaySfx("ui_click");
            endingGalleryUI?.Show();
        }

        private void OnSettingsClicked()
        {
            if (settingsUI != null)
            {
                settingsUI.Show();
            }
            else
            {
                AudioManager.Instance?.PlaySfx("ui_click");
            }
        }

        private void OnQuitClicked()
        {
            AudioManager.Instance?.PlaySfx("ui_click");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
