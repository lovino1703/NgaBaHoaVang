using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NgaBaHoaVang.Core;
using NgaBaHoaVang.Data;

namespace NgaBaHoaVang.UI
{
    /// <summary>
    /// Popup Bộ Sưu Tập Kết Thúc (Ending Gallery 5/5) trong MainMenuScene.
    /// Hiển thị các kết thúc đã mở khóa (có thể xem lại CG Slideshow) và gợi ý mơ hồ cho kết thúc còn thiếu.
    /// </summary>
    public class EndingGalleryUI : MonoBehaviour
    {
        [Header("Khung chính & Danh sách 5 kết thúc")]
        [SerializeField] private GameObject rootPanel;
        [SerializeField] private TMP_Text headerProgressText;
        [SerializeField] private Transform endingListContainer;
        [SerializeField] private Button endingSlotTemplate;
        [SerializeField] private Button closeButton;

        [Header("Khung chi tiết kết thúc đang chọn")]
        [SerializeField] private Image detailThumbnailImage;
        [SerializeField] private TMP_Text detailCategoryText;
        [SerializeField] private TMP_Text detailTitleText;
        [SerializeField] private TMP_Text detailBodyText;
        [SerializeField] private Button replayEndingButton;
        [SerializeField] private TMP_Text replayEndingButtonLabel;

        [Header("Màu trạng thái ô kết thúc")]
        [SerializeField] private Color normalSlotColor = new Color(0.22f, 0.17f, 0.13f, 0.96f);
        [SerializeField] private Color selectedSlotColor = new Color(0.56f, 0.17f, 0.13f, 0.98f);
        [SerializeField] private Color lockedSlotColor = new Color(0.13f, 0.12f, 0.12f, 0.86f);

        private class EndingSlotView
        {
            public EndingDataSO Data;
            public Button Button;
            public Image Background;
            public TMP_Text TitleText;
            public TMP_Text StatusText;
        }

        private readonly List<EndingSlotView> _slotViews = new List<EndingSlotView>();
        private EndingDataSO _selectedEnding;
        private bool _isShowing;

        private void Awake()
        {
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(Hide);
            }

            if (replayEndingButton != null)
            {
                replayEndingButton.onClick.AddListener(OnReplaySelectedEndingClicked);
            }

            if (!_isShowing)
            {
                Hide();
            }
        }

        /// <summary>
        /// Mở popup Ending Gallery và nạp dữ liệu 5 kết thúc từ GameDatabaseSO.
        /// </summary>
        public void Show()
        {
            _isShowing = true;
            if (rootPanel != null) rootPanel.SetActive(true);
            RebuildGallery();
        }

        public void Hide()
        {
            _isShowing = false;
            if (rootPanel != null) rootPanel.SetActive(false);
        }

        private void RebuildGallery()
        {
            ClearSlots();

            GameDatabaseSO db = GameManager.Instance != null ? GameManager.Instance.Database : null;
            List<EndingDataSO> endings = db != null ? db.endings : null;

            int totalCount = endings != null && endings.Count > 0 ? endings.Count : 5;
            int unlockedCount = SaveSystem.GetUnlockedEndingCount();

            if (headerProgressText != null)
            {
                headerProgressText.text = $"BỘ SƯU TẬP KẾT THÚC ({unlockedCount}/{totalCount})";
            }

            if (endingListContainer == null || endingSlotTemplate == null || endings == null) return;

            endingSlotTemplate.gameObject.SetActive(false);

            foreach (EndingDataSO ending in endings)
            {
                if (ending == null) continue;

                Button btn = Instantiate(endingSlotTemplate, endingListContainer);
                btn.name = $"EndingSlot_{ending.endingType}";
                btn.gameObject.SetActive(true);

                TMP_Text titleText = FindChildText(btn.transform, "TitleText");
                TMP_Text statusText = FindChildText(btn.transform, "StatusText");

                EndingDataSO captured = ending;
                btn.onClick.AddListener(() => SelectEnding(captured));

                _slotViews.Add(new EndingSlotView
                {
                    Data = ending,
                    Button = btn,
                    Background = btn.GetComponent<Image>(),
                    TitleText = titleText,
                    StatusText = statusText
                });
            }

            if (_selectedEnding == null && _slotViews.Count > 0)
            {
                _selectedEnding = _slotViews[0].Data;
            }

            RefreshVisuals();
        }

        private void SelectEnding(EndingDataSO ending)
        {
            AudioManager.Instance?.PlaySfx("ui_click", 0.75f);
            _selectedEnding = ending;
            RefreshVisuals();
        }

        private void RefreshVisuals()
        {
            foreach (EndingSlotView view in _slotViews)
            {
                if (view.Data == null) continue;

                bool unlocked = SaveSystem.IsEndingUnlocked(view.Data.endingType);
                bool isSelected = _selectedEnding != null && _selectedEnding.endingType == view.Data.endingType;

                if (view.TitleText != null)
                {
                    view.TitleText.text = unlocked
                        ? view.Data.endingTitle
                        : "???";
                }

                if (view.StatusText != null)
                {
                    view.StatusText.text = unlocked
                        ? $"{view.Data.categoryLabel} • Đã mở"
                        : $"{view.Data.categoryLabel} • Chưa mở";
                }

                if (view.Background != null)
                {
                    if (isSelected) view.Background.color = selectedSlotColor;
                    else view.Background.color = unlocked ? normalSlotColor : lockedSlotColor;
                }
            }

            RefreshDetailPane();
        }

        private void RefreshDetailPane()
        {
            if (_selectedEnding == null)
            {
                if (detailCategoryText != null) detailCategoryText.text = string.Empty;
                if (detailTitleText != null) detailTitleText.text = "Chưa có dữ liệu kết thúc";
                if (detailBodyText != null) detailBodyText.text = string.Empty;
                if (replayEndingButton != null) replayEndingButton.interactable = false;
                return;
            }

            bool unlocked = SaveSystem.IsEndingUnlocked(_selectedEnding.endingType);

            if (detailCategoryText != null)
            {
                detailCategoryText.text = _selectedEnding.categoryLabel;
            }

            if (detailTitleText != null)
            {
                detailTitleText.text = unlocked ? _selectedEnding.endingTitle : "Kết thúc chưa mở khóa";
            }

            if (detailBodyText != null)
            {
                detailBodyText.text = unlocked
                    ? _selectedEnding.unlockedSummary
                    : $"<b>Gợi ý:</b>\n{_selectedEnding.lockedGalleryHint}";
            }

            if (detailThumbnailImage != null)
            {
                if (unlocked)
                {
                    Sprite thumb = _selectedEnding.galleryThumbnail;
                    if (thumb == null && _selectedEnding.slides != null && _selectedEnding.slides.Count > 0)
                    {
                        thumb = _selectedEnding.slides[0].cgSprite;
                    }

                    detailThumbnailImage.sprite = thumb;
                    detailThumbnailImage.color = thumb != null ? Color.white : new Color(0.24f, 0.20f, 0.16f, 1f);
                }
                else
                {
                    detailThumbnailImage.sprite = null;
                    detailThumbnailImage.color = new Color(0.10f, 0.11f, 0.11f, 1f);
                }
            }

            if (replayEndingButton != null)
            {
                replayEndingButton.interactable = unlocked;
            }

            if (replayEndingButtonLabel != null)
            {
                replayEndingButtonLabel.text = unlocked ? "Xem Lại Kết Thúc" : "Chưa Mở Khóa";
            }
        }

        private void OnReplaySelectedEndingClicked()
        {
            if (_selectedEnding == null) return;
            if (!SaveSystem.IsEndingUnlocked(_selectedEnding.endingType)) return;

            AudioManager.Instance?.PlaySfx("ui_click");
            GameManager.Instance?.PreviewEndingFromGallery(_selectedEnding.endingType);
        }

        private void ClearSlots()
        {
            foreach (EndingSlotView view in _slotViews)
            {
                if (view.Button != null) Destroy(view.Button.gameObject);
            }
            _slotViews.Clear();
        }

        private static TMP_Text FindChildText(Transform root, string childName)
        {
            Transform child = root.Find(childName);
            return child != null ? child.GetComponent<TMP_Text>() : null;
        }
    }
}
