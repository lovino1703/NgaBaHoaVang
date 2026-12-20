using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NgaBaHoaVang.Core;
using NgaBaHoaVang.Data;
using NgaBaHoaVang.Gameplay;

namespace NgaBaHoaVang.UI
{
    /// <summary>
    /// Giao diện Khay Lá Bùa bên trái màn hình (6 lá bùa theo GDD).
    /// Hiển thị số lượng real-time, trạng thái khóa theo đêm, mô tả chiến thuật và kích hoạt bùa qua TalismanController.
    /// </summary>
    public class TalismanTrayUI : MonoBehaviour
    {
        [Header("Liên kết Gameplay")]
        [SerializeField] private TalismanController talismanController;

        [Header("Danh sách 6 ô lá bùa")]
        [SerializeField] private Transform slotContainer;
        [SerializeField] private Button slotButtonTemplate;

        [Header("Khung chi tiết & Nút kích hoạt")]
        [SerializeField] private TMP_Text selectedNameText;
        [SerializeField] private TMP_Text selectedDescText;
        [SerializeField] private TMP_Text hoThanStatusText;
        [SerializeField] private Button useSelectedButton;
        [SerializeField] private TMP_Text useSelectedButtonLabel;

        [Header("Màu trạng thái ô bùa")]
        [SerializeField] private Color readySlotColor = new Color(0.24f, 0.18f, 0.13f, 0.96f);
        [SerializeField] private Color selectedSlotColor = new Color(0.56f, 0.17f, 0.13f, 0.98f);
        [SerializeField] private Color armedSlotColor = new Color(0.46f, 0.34f, 0.12f, 0.96f);
        [SerializeField] private Color disabledSlotColor = new Color(0.14f, 0.12f, 0.11f, 0.78f);

        private class TalismanSlotView
        {
            public TalismanDataSO Data;
            public Button Button;
            public Image Background;
            public Image IconImage;
            public TMP_Text NameText;
            public TMP_Text StatusText;
        }

        private readonly List<TalismanSlotView> _slotViews = new List<TalismanSlotView>();
        private TalismanDataSO _selectedTalisman;
        private bool _slotsBuilt;

        private void Awake()
        {
            if (useSelectedButton != null)
            {
                useSelectedButton.onClick.AddListener(OnUseSelectedClicked);
            }

            if (hoThanStatusText != null)
            {
                hoThanStatusText.gameObject.SetActive(false);
            }
        }

        private void OnEnable()
        {
            if (talismanController != null)
            {
                talismanController.OnTalismanStateChanged += RefreshAll;
            }

            GameEvents.OnTalismanCountChanged += HandleTalismanCountChanged;
            GameEvents.OnHoThanArmedChanged += HandleHoThanArmedChanged;
            GameEvents.OnNightStarted += HandleNightStarted;
        }

        private void OnDisable()
        {
            if (talismanController != null)
            {
                talismanController.OnTalismanStateChanged -= RefreshAll;
            }

            GameEvents.OnTalismanCountChanged -= HandleTalismanCountChanged;
            GameEvents.OnHoThanArmedChanged -= HandleHoThanArmedChanged;
            GameEvents.OnNightStarted -= HandleNightStarted;
        }

        private void Start()
        {
            EnsureSlotsBuilt();
            RefreshAll();
        }

        /// <summary>
        /// Tạo danh sách 6 ô lá bùa từ GameDatabaseSO (không hardcode).
        /// </summary>
        public void EnsureSlotsBuilt()
        {
            if (_slotsBuilt) return;
            if (slotContainer == null || slotButtonTemplate == null) return;
            if (GameManager.Instance == null || GameManager.Instance.Database == null) return;

            foreach (var view in _slotViews)
            {
                if (view.Button != null) Destroy(view.Button.gameObject);
            }
            _slotViews.Clear();

            List<TalismanDataSO> talismans = GameManager.Instance.Database.talismans;
            if (talismans == null || talismans.Count == 0) return;

            slotButtonTemplate.gameObject.SetActive(false);

            foreach (TalismanDataSO data in talismans)
            {
                if (data == null) continue;

                Button btn = Instantiate(slotButtonTemplate, slotContainer);
                btn.name = $"Slot_{data.talismanType}";
                btn.gameObject.SetActive(true);

                TMP_Text nameText = FindChildText(btn.transform, "NameText");
                TMP_Text statusText = FindChildText(btn.transform, "CountText");
                Transform iconTf = btn.transform.Find("IconImage");
                Image iconImage = iconTf != null ? iconTf.GetComponent<Image>() : null;
                if (iconImage != null)
                {
                    bool hasIcon = data.icon != null;
                    iconImage.gameObject.SetActive(hasIcon);
                    if (hasIcon)
                    {
                        iconImage.sprite = data.icon;
                        iconImage.preserveAspect = true;
                    }
                }

                // Fallback an toàn nếu người dùng tự kéo prefab tùy chỉnh
                if (nameText == null || statusText == null)
                {
                    TMP_Text[] texts = btn.GetComponentsInChildren<TMP_Text>(true);
                    if (nameText == null && texts.Length > 0) nameText = texts[0];
                    if (statusText == null && texts.Length > 1) statusText = texts[1];
                }

                TalismanDataSO captured = data;
                btn.onClick.AddListener(() => OnSlotSelected(captured));

                _slotViews.Add(new TalismanSlotView
                {
                    Data = data,
                    Button = btn,
                    Background = btn.GetComponent<Image>(),
                    IconImage = iconImage,
                    NameText = nameText,
                    StatusText = statusText
                });
            }

            _slotsBuilt = _slotViews.Count > 0;
            if (_selectedTalisman == null && _slotViews.Count > 0)
            {
                _selectedTalisman = _slotViews[0].Data;
            }
        }

        /// <summary>
        /// Đồng bộ toàn bộ hiển thị số lượng, trạng thái khóa, trạng thái Hộ Thân và nút kích hoạt.
        /// </summary>
        public void RefreshAll()
        {
            EnsureSlotsBuilt();
            if (GameManager.Instance == null) return;

            bool isHoThanArmed = GameManager.Instance.IsHoThanArmed;

            foreach (var view in _slotViews)
            {
                if (view.Data == null) continue;

                TalismanType type = view.Data.talismanType;
                int count = GameManager.Instance.GetTalismanCount(type);
                bool unlocked = talismanController != null
                    ? talismanController.IsTalismanUnlocked(view.Data)
                    : GameManager.Instance.CurrentNight >= view.Data.unlockNight;
                bool alreadyUsed = talismanController != null && talismanController.HasUsedOnCurrentCustomer(type);
                bool canUseNow = talismanController != null && talismanController.CanUseTalisman(type, out _);
                bool isSelected = _selectedTalisman != null && _selectedTalisman.talismanType == type;

                if (view.IconImage != null && view.Data.icon != null)
                {
                    view.IconImage.sprite = view.Data.icon;
                    view.IconImage.color = unlocked ? Color.white : new Color(0.55f, 0.50f, 0.45f, 0.55f);
                }

                if (view.NameText != null)
                {
                    view.NameText.text = view.Data.displayName;
                    view.NameText.color = unlocked ? new Color(0.95f, 0.89f, 0.74f, 1f) : new Color(0.60f, 0.56f, 0.50f, 0.85f);
                }

                if (view.StatusText != null)
                {
                    if (!unlocked)
                    {
                        view.StatusText.text = type == TalismanType.HoThan
                            ? "Chưa mở"
                            : $"Đêm {view.Data.unlockNight}";
                        view.StatusText.color = new Color(0.65f, 0.58f, 0.48f, 0.85f);
                    }
                    else if (view.Data.isInterNightOnly || type == TalismanType.TinhQuan)
                    {
                        view.StatusText.text = $"Cuối đêm (x{count})";
                        view.StatusText.color = new Color(0.86f, 0.76f, 0.48f, 0.92f);
                    }
                    else if (type == TalismanType.HoThan && isHoThanArmed)
                    {
                        view.StatusText.text = $"ĐANG BẬT (x{count})";
                        view.StatusText.color = new Color(0.96f, 0.82f, 0.36f, 1f);
                    }
                    else if (alreadyUsed)
                    {
                        view.StatusText.text = $"Đã dùng (x{count})";
                        view.StatusText.color = new Color(0.70f, 0.66f, 0.58f, 0.85f);
                    }
                    else
                    {
                        view.StatusText.text = $"x{count}";
                        view.StatusText.color = count > 0
                            ? new Color(0.95f, 0.80f, 0.42f, 1f)
                            : new Color(0.58f, 0.52f, 0.48f, 0.80f);
                    }
                }

                if (view.Background != null)
                {
                    if (isSelected)
                    {
                        view.Background.color = selectedSlotColor;
                    }
                    else if (type == TalismanType.HoThan && isHoThanArmed)
                    {
                        view.Background.color = armedSlotColor;
                    }
                    else if (canUseNow)
                    {
                        view.Background.color = readySlotColor;
                    }
                    else
                    {
                        view.Background.color = disabledSlotColor;
                    }
                }
            }

            if (hoThanStatusText != null)
            {
                // Đã bỏ dòng chữ phụ "Dưới quầy: Bùa Hộ Thân ĐANG BẬT" cho gọn giao diện
                hoThanStatusText.gameObject.SetActive(false);
            }

            RefreshSelectedDetailPanel();
        }

        private void RefreshSelectedDetailPanel()
        {
            if (_selectedTalisman == null)
            {
                if (selectedNameText != null) selectedNameText.text = "Chọn 1 lá bùa";
                if (selectedDescText != null) selectedDescText.text = "Bấm vào lá bùa phía trên để xem công dụng và kích hoạt.";
                if (useSelectedButton != null) useSelectedButton.interactable = false;
                if (useSelectedButtonLabel != null) useSelectedButtonLabel.text = "Dùng Bùa";
                return;
            }

            TalismanType type = _selectedTalisman.talismanType;
            int count = GameManager.Instance != null ? GameManager.Instance.GetTalismanCount(type) : 0;
            bool unlocked = talismanController != null && talismanController.IsTalismanUnlocked(_selectedTalisman);
            bool canUse = talismanController != null && talismanController.CanUseTalisman(type, out _);

            if (selectedNameText != null)
            {
                selectedNameText.text = $"{GetCategoryTag(_selectedTalisman.category)} {_selectedTalisman.displayName}";
            }

            if (selectedDescText != null)
            {
                string desc = _selectedTalisman.shortDescription;
                if (!string.IsNullOrEmpty(_selectedTalisman.tacticalNote))
                {
                    desc += $"\n<color=#E8C56E>{_selectedTalisman.tacticalNote}</color>";
                }
                selectedDescText.text = desc;
            }

            if (useSelectedButton != null)
            {
                useSelectedButton.interactable = canUse;
            }

            if (useSelectedButtonLabel != null)
            {
                if (!unlocked)
                {
                    useSelectedButtonLabel.text = type == TalismanType.HoThan
                        ? "Chưa Mở Khóa"
                        : $"Mở Khóa Đêm {_selectedTalisman.unlockNight}";
                }
                else if (_selectedTalisman.isInterNightOnly || type == TalismanType.TinhQuan)
                {
                    useSelectedButtonLabel.text = "Chỉ Dùng Cuối Đêm";
                }
                else if (type == TalismanType.HoThan)
                {
                    if (GameManager.Instance != null && GameManager.Instance.IsHoThanArmed)
                    {
                        useSelectedButtonLabel.text = "Đã Dán Dưới Quầy";
                    }
                    else
                    {
                        useSelectedButtonLabel.text = count > 0 ? "Đặt Dưới Quầy" : "Đã Hết Bùa";
                    }
                }
                else if (count <= 0)
                {
                    useSelectedButtonLabel.text = "Đã Hết Bùa";
                }
                else if (talismanController != null && talismanController.HasUsedOnCurrentCustomer(type))
                {
                    useSelectedButtonLabel.text = "Đã Dùng Lên Khách";
                }
                else if (!canUse)
                {
                    useSelectedButtonLabel.text = "Chờ Pha Quan Sát";
                }
                else
                {
                    useSelectedButtonLabel.text = "Kích Hoạt Bùa";
                }
            }
        }

        private void OnSlotSelected(TalismanDataSO data)
        {
            AudioManager.Instance?.PlaySfx("ui_click", 0.75f);
            _selectedTalisman = data;
            RefreshAll();
        }

        private void OnUseSelectedClicked()
        {
            if (_selectedTalisman == null || talismanController == null) return;
            talismanController.TryUseTalisman(_selectedTalisman.talismanType);
            RefreshAll();
        }

        private void HandleTalismanCountChanged(TalismanType type, int newCount)
        {
            RefreshAll();
        }

        private void HandleHoThanArmedChanged(bool isArmed)
        {
            RefreshAll();
        }

        private void HandleNightStarted(int nightNumber)
        {
            RefreshAll();
        }

        private static string GetCategoryTag(TalismanCategory category)
        {
            return category switch
            {
                TalismanCategory.Inspect => "[Soi]",
                TalismanCategory.Interrogate => "[Ép Khai]",
                TalismanCategory.Defense => "[Phòng Thủ]",
                _ => string.Empty
            };
        }

        private static TMP_Text FindChildText(Transform root, string childName)
        {
            Transform child = root.Find(childName);
            return child != null ? child.GetComponent<TMP_Text>() : null;
        }
    }
}
