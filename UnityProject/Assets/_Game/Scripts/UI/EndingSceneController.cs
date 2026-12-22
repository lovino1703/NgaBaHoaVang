using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using NgaBaHoaVang.Core;
using NgaBaHoaVang.Data;

namespace NgaBaHoaVang.UI
{
    /// <summary>
    /// Điều khiển màn hình EndingScene: trình chiếu tuần tự tranh CG + lời dẫn chuyện từ EndingDataSO,
    /// phát nhạc kết thúc (nếu có) và đưa người chơi quay về MainMenuScene.
    /// </summary>
    public class EndingSceneController : MonoBehaviour
    {
        [Header("Dữ liệu dự phòng khi bấm Play trực tiếp trong EndingScene")]
        [SerializeField] private GameDatabaseSO fallbackDatabase;
        [SerializeField] private EndingType fallbackEndingType = EndingType.ChuyenDoBinhYen;

        [Header("Hiển thị CG & Lời dẫn chuyện")]
        [SerializeField] private Image cgImage;
        [SerializeField] private CanvasGroup cgCanvasGroup;
        [SerializeField] private TMP_Text categoryBadgeText;
        [SerializeField] private TMP_Text endingTitleText;
        [SerializeField] private TMP_Text slideProgressText;
        [SerializeField] private TMP_Text narrationText;

        [Header("Điều hướng")]
        [SerializeField] private Button nextSlideButton;
        [SerializeField] private TMP_Text nextSlideButtonLabel;
        [SerializeField] private Button returnMenuButton;

        [Header("Tốc độ chạy chữ")]
        [SerializeField] private float charactersPerSecond = 45f;

        private readonly List<EndingSlideData> _slides = new List<EndingSlideData>();
        private int _currentSlideIndex;
        private bool _isTyping;
        private Coroutine _typingCoroutine;
        private Coroutine _cgFadeCoroutine;

        private void Awake()
        {
            DisableButtonNavigation(nextSlideButton);
            DisableButtonNavigation(returnMenuButton);

            if (cgImage != null && cgCanvasGroup == null)
            {
                cgCanvasGroup = cgImage.GetComponent<CanvasGroup>();
                if (cgCanvasGroup == null)
                {
                    cgCanvasGroup = cgImage.gameObject.AddComponent<CanvasGroup>();
                }
            }

            if (nextSlideButton != null)
            {
                nextSlideButton.onClick.AddListener(OnNextOrFinishClicked);
            }

            if (returnMenuButton != null)
            {
                returnMenuButton.onClick.AddListener(OnReturnMenuClicked);
            }
        }

        private void Start()
        {
            EnsureCoreManagers();
            LoadAndStartEnding();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
            {
                OnNextOrFinishClicked();
            }
        }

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
        /// Nạp EndingDataSO tương ứng với PendingEnding của GameManager (hoặc fallback khi chạy thử trực tiếp).
        /// </summary>
        private void LoadAndStartEnding()
        {
            EndingType targetType = GameManager.Instance != null && GameManager.Instance.PendingEnding != EndingType.None
                ? GameManager.Instance.PendingEnding
                : fallbackEndingType;

            GameDatabaseSO db = GameManager.Instance != null && GameManager.Instance.Database != null
                ? GameManager.Instance.Database
                : fallbackDatabase;

            EndingDataSO endingData = db != null ? db.GetEnding(targetType) : null;
            _slides.Clear();

            AudioManager.Instance?.StopAmbience();

            if (endingData == null)
            {
                if (categoryBadgeText != null) categoryBadgeText.text = "KẾT THÚC";
                if (endingTitleText != null) endingTitleText.text = targetType.ToString();
                _slides.Add(new EndingSlideData
                {
                    narrationText = "Chưa tìm thấy EndingDataSO tương ứng trong GameDatabase."
                });
            }
            else
            {
                if (categoryBadgeText != null) categoryBadgeText.text = endingData.categoryLabel;
                if (endingTitleText != null) endingTitleText.text = endingData.endingTitle;

                if (endingData.endingBgm != null)
                {
                    AudioManager.Instance?.PlayBgm(endingData.endingBgm);
                }

                if (endingData.slides != null && endingData.slides.Count > 0)
                {
                    _slides.AddRange(endingData.slides);
                }
                else
                {
                    _slides.Add(new EndingSlideData
                    {
                        cgSprite = endingData.galleryThumbnail,
                        narrationText = endingData.unlockedSummary
                    });
                }
            }

            _currentSlideIndex = 0;
            ShowCurrentSlide();
        }

        private void ShowCurrentSlide()
        {
            if (_slides.Count == 0) return;

            EndingSlideData slide = _slides[_currentSlideIndex];

            if (cgImage != null)
            {
                cgImage.sprite = slide.cgSprite;
                cgImage.color = slide.cgSprite != null ? Color.white : new Color(0.11f, 0.14f, 0.13f, 1f);
            }

            if (cgCanvasGroup != null)
            {
                if (_cgFadeCoroutine != null) StopCoroutine(_cgFadeCoroutine);
                cgCanvasGroup.alpha = 0f;
                _cgFadeCoroutine = StartCoroutine(FadeInCgRoutine(0.35f));
            }

            if (slideProgressText != null)
            {
                slideProgressText.text = $"{_currentSlideIndex + 1} / {_slides.Count}";
            }

            bool isLastSlide = _currentSlideIndex >= _slides.Count - 1;
            if (nextSlideButtonLabel != null)
            {
                nextSlideButtonLabel.text = isLastSlide ? "Quay Về Menu Chính >>" : "Tiếp Theo >>";
            }

            if (_typingCoroutine != null)
            {
                StopCoroutine(_typingCoroutine);
            }
            _typingCoroutine = StartCoroutine(TypeNarrationRoutine(slide.narrationText ?? string.Empty));
        }

        private IEnumerator TypeNarrationRoutine(string fullText)
        {
            _isTyping = true;

            if (narrationText == null)
            {
                _isTyping = false;
                yield break;
            }

            narrationText.text = fullText;
            narrationText.ForceMeshUpdate();
            int totalChars = narrationText.textInfo.characterCount;
            narrationText.maxVisibleCharacters = 0;

            float cps = Mathf.Max(10f, charactersPerSecond);
            float elapsed = 0f;

            while (narrationText.maxVisibleCharacters < totalChars)
            {
                elapsed += Time.unscaledDeltaTime * cps;
                narrationText.maxVisibleCharacters = Mathf.Min(totalChars, Mathf.FloorToInt(elapsed));
                yield return null;
            }

            narrationText.maxVisibleCharacters = totalChars;
            _isTyping = false;
            _typingCoroutine = null;
        }

        private IEnumerator FadeInCgRoutine(float duration)
        {
            float elapsed = 0f;
            float safeDuration = Mathf.Max(0.05f, duration);
            while (elapsed < safeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                if (cgCanvasGroup != null)
                {
                    cgCanvasGroup.alpha = Mathf.Clamp01(elapsed / safeDuration);
                }
                yield return null;
            }

            if (cgCanvasGroup != null) cgCanvasGroup.alpha = 1f;
            _cgFadeCoroutine = null;
        }

        private void FinishTypingImmediately()
        {
            if (_typingCoroutine != null)
            {
                StopCoroutine(_typingCoroutine);
                _typingCoroutine = null;
            }

            // Đảm bảo bấm nhanh không bao giờ làm tranh CG bị kẹt alpha < 1
            if (_cgFadeCoroutine != null)
            {
                StopCoroutine(_cgFadeCoroutine);
                _cgFadeCoroutine = null;
            }
            if (cgCanvasGroup != null)
            {
                cgCanvasGroup.alpha = 1f;
            }

            if (narrationText != null)
            {
                narrationText.ForceMeshUpdate();
                narrationText.maxVisibleCharacters = narrationText.textInfo.characterCount;
            }

            _isTyping = false;
        }

        private void OnNextOrFinishClicked()
        {
            EventSystem.current?.SetSelectedGameObject(null);
            AudioManager.Instance?.PlaySfx("ui_click", 0.75f);

            if (_isTyping)
            {
                FinishTypingImmediately();
                return;
            }

            if (_currentSlideIndex < _slides.Count - 1)
            {
                _currentSlideIndex++;
                ShowCurrentSlide();
                return;
            }

            OnReturnMenuClicked();
        }

        private void OnReturnMenuClicked()
        {
            EventSystem.current?.SetSelectedGameObject(null);
            AudioManager.Instance?.PlaySfx("ui_click");
            GameManager.Instance?.ReturnToMainMenu();
        }

        private static void DisableButtonNavigation(Button button)
        {
            if (button == null) return;
            Navigation nav = button.navigation;
            nav.mode = Navigation.Mode.None;
            button.navigation = nav;
        }
    }
}
