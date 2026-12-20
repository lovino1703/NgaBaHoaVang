using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NgaBaHoaVang.Core;
using NgaBaHoaVang.Data;

namespace NgaBaHoaVang.UI
{
    /// <summary>
    /// Giao diện cuốn Sổ Hóa Vàng gồm 3 tab: Quy tắc Phong tục, Dấu hiệu Âm Dương, và Ghi chép & Vật chứng.
    /// </summary>
    public class LedgerUI : MonoBehaviour
    {
        [Header("Khung chính")]
        [SerializeField] private GameObject rootPanel;
        [SerializeField] private Button closeButton;

        [Header("3 Nút Tab")]
        [SerializeField] private Button tabCustomRulesButton;
        [SerializeField] private Button tabYinYangSignsButton;
        [SerializeField] private Button tabJournalButton;
        [SerializeField] private Color activeTabColor = new Color(0.72f, 0.20f, 0.15f, 1f);
        [SerializeField] private Color inactiveTabColor = new Color(0.28f, 0.24f, 0.19f, 1f);

        [Header("Trang trái (Danh sách mục) & Trang phải (Nội dung chi tiết)")]
        [SerializeField] private Transform entryListContainer;
        [SerializeField] private Button entryButtonPrefab;
        [SerializeField] private TMP_Text detailTitleText;
        [SerializeField] private TMP_Text detailBodyText;
        [SerializeField] private ScrollRect detailScrollRect;
        [SerializeField] private Image detailIllustration;

        private LedgerTabType _activeTab = LedgerTabType.CustomRules;
        private readonly List<GameObject> _spawnedEntryButtons = new List<GameObject>();

        public bool IsOpen => rootPanel != null && rootPanel.activeSelf;

        private void Awake()
        {
            if (closeButton != null) closeButton.onClick.AddListener(Close);
            if (tabCustomRulesButton != null) tabCustomRulesButton.onClick.AddListener(() => SelectTab(LedgerTabType.CustomRules));
            if (tabYinYangSignsButton != null) tabYinYangSignsButton.onClick.AddListener(() => SelectTab(LedgerTabType.YinYangSigns));
            if (tabJournalButton != null) tabJournalButton.onClick.AddListener(() => SelectTab(LedgerTabType.JournalAndEvidence));

            if (rootPanel != null) rootPanel.SetActive(false);
        }

        public void Toggle()
        {
            if (IsOpen) Close();
            else Open();
        }

        public void Open()
        {
            if (rootPanel == null) return;
            rootPanel.SetActive(true);
            AudioManager.Instance?.PlaySfx("page_flip");
            SelectTab(_activeTab);
        }

        public void Close()
        {
            if (rootPanel != null) rootPanel.SetActive(false);
            AudioManager.Instance?.PlaySfx("page_flip", 0.7f);
        }

        /// <summary>
        /// Chuyển tab trong Sổ Hóa Vàng và tải danh sách ghi chép đã mở khóa.
        /// </summary>
        public void SelectTab(LedgerTabType tabType)
        {
            _activeTab = tabType;
            UpdateTabVisuals();
            RebuildEntryList();
        }

        private void UpdateTabVisuals()
        {
            SetButtonColor(tabCustomRulesButton, _activeTab == LedgerTabType.CustomRules);
            SetButtonColor(tabYinYangSignsButton, _activeTab == LedgerTabType.YinYangSigns);
            SetButtonColor(tabJournalButton, _activeTab == LedgerTabType.JournalAndEvidence);
        }

        private void SetButtonColor(Button button, bool isActive)
        {
            if (button == null) return;
            Image img = button.GetComponent<Image>();
            if (img != null) img.color = isActive ? activeTabColor : inactiveTabColor;
        }

        private void RebuildEntryList()
        {
            foreach (var obj in _spawnedEntryButtons)
            {
                if (obj != null) Destroy(obj);
            }
            _spawnedEntryButtons.Clear();

            if (GameManager.Instance == null || GameManager.Instance.Database == null || StoryFlagManager.Instance == null)
            {
                return;
            }

            List<LedgerEntrySO> unlockedForTab = new List<LedgerEntrySO>();
            foreach (var entry in GameManager.Instance.Database.ledgerEntries)
            {
                if (entry == null || entry.tabType != _activeTab) continue;
                if (entry.unlockedByDefault || StoryFlagManager.Instance.IsLedgerEntryUnlocked(entry.entryId))
                {
                    unlockedForTab.Add(entry);
                }
            }

            if (unlockedForTab.Count == 0)
            {
                if (detailTitleText != null) detailTitleText.text = "Chưa có ghi chép";
                if (detailBodyText != null) detailBodyText.text = "Những manh mối và vật chứng thu thập trong các đêm sẽ tự động lưu tại trang này.";
                ApplyDetailIllustrationLayout(null);
                return;
            }

            for (int i = 0; i < unlockedForTab.Count; i++)
            {
                LedgerEntrySO entry = unlockedForTab[i];
                if (entryButtonPrefab == null || entryListContainer == null) continue;

                Button btn = Instantiate(entryButtonPrefab, entryListContainer);
                btn.gameObject.SetActive(true);
                TMP_Text label = btn.GetComponentInChildren<TMP_Text>();
                if (label != null) label.text = $"• {entry.title}";

                btn.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.PlaySfx("page_flip", 0.7f);
                    DisplayEntry(entry);
                });

                _spawnedEntryButtons.Add(btn.gameObject);
            }

            DisplayEntry(unlockedForTab[0]);
        }

        private void DisplayEntry(LedgerEntrySO entry)
        {
            if (entry == null) return;

            if (detailTitleText != null) detailTitleText.text = entry.title;

            string fullBody = entry.content ?? string.Empty;
            if (!string.IsNullOrEmpty(entry.epKhaiBonusContent) &&
                StoryFlagManager.Instance != null &&
                StoryFlagManager.Instance.IsLedgerEntryUnlocked($"{entry.entryId}_epkhai"))
            {
                fullBody = string.IsNullOrEmpty(fullBody)
                    ? entry.epKhaiBonusContent
                    : $"{fullBody}\n\n{entry.epKhaiBonusContent}";
            }

            if (detailBodyText != null) detailBodyText.text = fullBody;

            if (detailScrollRect == null && detailBodyText != null)
            {
                detailScrollRect = detailBodyText.GetComponentInParent<ScrollRect>(true);
            }

            ApplyDetailIllustrationLayout(entry.illustration);

            if (detailScrollRect != null)
            {
                Canvas.ForceUpdateCanvases();
                detailScrollRect.verticalNormalizedPosition = 1f;
            }
        }

        private void ApplyDetailIllustrationLayout(Sprite illustration)
        {
            bool hasImg = detailIllustration != null && illustration != null;
            if (detailIllustration != null)
            {
                detailIllustration.gameObject.SetActive(hasImg);
                if (hasImg)
                {
                    detailIllustration.sprite = illustration;
                    detailIllustration.preserveAspect = true;
                }
            }

            // R2-H2: Co vùng chữ xuống Y: 0.03..0.46 khi có ảnh minh họa, trả về full Y: 0.03..0.81 khi chỉ có chữ
            if (detailScrollRect != null)
            {
                RectTransform scrollRt = detailScrollRect.GetComponent<RectTransform>();
                if (scrollRt != null)
                {
                    scrollRt.anchorMin = new Vector2(0.03f, 0.03f);
                    scrollRt.anchorMax = new Vector2(0.97f, hasImg ? 0.46f : 0.81f);
                    scrollRt.offsetMin = Vector2.zero;
                    scrollRt.offsetMax = Vector2.zero;
                }
            }
        }
    }
}
