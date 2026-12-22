using System;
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
    /// Giao diện Cửa hàng Hương Hỏa giữa hai đêm:
    /// cho phép chế tạo/bổ sung các lá bùa (giới hạn tồn kho mỗi đêm) và đốt Bùa Tịnh Quán hồi +1 Dương Khí.
    /// </summary>
    public class InterNightShopUI : MonoBehaviour
    {
        [Header("Liên kết Gameplay")]
        [SerializeField] private TalismanController talismanController;

        [Header("Khung chính & Thông số tài nguyên")]
        [SerializeField] private GameObject rootPanel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text huongHoaText;

        [Header("Danh sách bùa có thể chế tạo")]
        [SerializeField] private Transform shopListContainer;
        [SerializeField] private GameObject shopRowTemplate;

        [Header("Khu vực thanh tẩy bằng Bùa Tịnh Quán")]
        [SerializeField] private TMP_Text tinhQuanInfoText;
        [SerializeField] private Button useTinhQuanButton;
        [SerializeField] private TMP_Text useTinhQuanButtonLabel;

        [Header("Nút sang đêm tiếp theo")]
        [SerializeField] private Button continueButton;
        [SerializeField] private TMP_Text continueButtonLabel;

        private class ShopRowView
        {
            public TalismanDataSO Data;
            public GameObject RowObject;
            public Image IconImage;
            public TMP_Text NameText;
            public TMP_Text DescText;
            public TMP_Text StockAndOwnedText;
            public Button BuyButton;
            public TMP_Text BuyButtonLabel;
        }

        private readonly List<ShopRowView> _spawnedRows = new List<ShopRowView>();
        private readonly Dictionary<TalismanType, int> _remainingStock = new Dictionary<TalismanType, int>();
        private readonly Dictionary<TalismanType, int> _rolledMaxStock = new Dictionary<TalismanType, int>();

        private NightConfigSO _finishedNight;
        private int _nextNightNumber;
        private Action _onShopClosed;
        private bool _isShowing;

        private void Awake()
        {
            if (useTinhQuanButton != null)
            {
                useTinhQuanButton.onClick.AddListener(OnUseTinhQuanClicked);
            }

            if (continueButton != null)
            {
                continueButton.onClick.AddListener(OnContinueClicked);
            }

            if (!_isShowing)
            {
                Hide();
            }
        }

        private void OnEnable()
        {
            GameEvents.OnHuongHoaChanged += HandleHuongHoaChanged;
            GameEvents.OnDuongKhiChanged += HandleDuongKhiChanged;
            GameEvents.OnTalismanCountChanged += HandleTalismanCountChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnHuongHoaChanged -= HandleHuongHoaChanged;
            GameEvents.OnDuongKhiChanged -= HandleDuongKhiChanged;
            GameEvents.OnTalismanCountChanged -= HandleTalismanCountChanged;
        }

        /// <summary>
        /// Mở giao diện chế tạo bùa giữa hai đêm để chuẩn bị cho đêm kế tiếp.
        /// </summary>
        public void Show(NightConfigSO finishedNight, Action onShopClosed)
        {
            _finishedNight = finishedNight;
            _onShopClosed = onShopClosed;
            _nextNightNumber = finishedNight != null ? Mathf.Min(5, finishedNight.nightNumber + 1) : 2;
            _isShowing = true;

            if (rootPanel != null) rootPanel.SetActive(true);

            if (titleText != null)
            {
                titleText.text = $"CHẾ TẠO BÙA • CHUẨN BỊ ĐÊM {_nextNightNumber}";
            }

            if (continueButtonLabel != null)
            {
                continueButtonLabel.text = $"Hoàn Tất — Sang Đêm {_nextNightNumber} >>";
            }

            BuildShopCatalog(finishedNight);
            RefreshAll();
        }

        public void Hide()
        {
            _isShowing = false;
            if (rootPanel != null) rootPanel.SetActive(false);
        }

        private void BuildShopCatalog(NightConfigSO finishedNight)
        {
            ClearRows();
            _remainingStock.Clear();
            _rolledMaxStock.Clear();

            if (shopListContainer == null || shopRowTemplate == null) return;
            shopRowTemplate.SetActive(false);

            List<TalismanDataSO> sourceList = null;
            if (finishedNight != null && finishedNight.shopTalismans != null && finishedNight.shopTalismans.Count > 0)
            {
                sourceList = finishedNight.shopTalismans;
            }
            else if (GameManager.Instance != null && GameManager.Instance.Database != null)
            {
                sourceList = GameManager.Instance.Database.talismans;
            }

            if (sourceList == null) return;

            int finishedNightNumber = finishedNight != null ? finishedNight.nightNumber : Mathf.Max(1, _nextNightNumber - 1);
            Dictionary<TalismanType, int> savedRoll = SaveSystem.LoadInterNightShopRoll(finishedNightNumber);
            bool rolledFresh = savedRoll == null;

            foreach (TalismanDataSO data in sourceList)
            {
                if (data == null || data.maxStockPerNight <= 0) continue;

                // Chốt 5A + chống save-scum Shop + R2-M3: luôn áp lại sàn bảo hiểm TinhQuan/HoThan ngay cả khi đọc cache
                int rolledStock = (savedRoll != null && savedRoll.TryGetValue(data.talismanType, out int savedCount))
                    ? savedCount
                    : RollInterNightCraftStock(data.talismanType);
                rolledStock = ApplyStockSafetyFloor(data.talismanType, rolledStock);
                _rolledMaxStock[data.talismanType] = rolledStock;
                _remainingStock[data.talismanType] = rolledStock;

                GameObject rowObj = Instantiate(shopRowTemplate, shopListContainer);
                rowObj.name = $"ShopRow_{data.talismanType}";
                rowObj.SetActive(true);

                Transform iconTf = rowObj.transform.Find("IconImage");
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

                TMP_Text nameText = FindChildText(rowObj.transform, "NameText");
                TMP_Text descText = FindChildText(rowObj.transform, "DescText");
                TMP_Text stockOwnedText = FindChildText(rowObj.transform, "StockOwnedText");
                Button buyBtn = FindChildButton(rowObj.transform, "BuyButton");
                TMP_Text buyLabel = buyBtn != null ? buyBtn.GetComponentInChildren<TMP_Text>(true) : null;

                TalismanDataSO captured = data;
                if (buyBtn != null)
                {
                    buyBtn.onClick.AddListener(() => OnBuyTalismanClicked(captured));
                }

                _spawnedRows.Add(new ShopRowView
                {
                    Data = data,
                    RowObject = rowObj,
                    IconImage = iconImage,
                    NameText = nameText,
                    DescText = descText,
                    StockAndOwnedText = stockOwnedText,
                    BuyButton = buyBtn,
                    BuyButtonLabel = buyLabel
                });
            }

            if (rolledFresh && _rolledMaxStock.Count > 0)
            {
                SaveSystem.SaveInterNightShopRoll(finishedNightNumber, _rolledMaxStock);
            }
        }

        private void RefreshAll()
        {
            if (rootPanel == null || !rootPanel.activeSelf || GameManager.Instance == null) return;

            int currentHuongHoa = GameManager.Instance.HuongHoa;
            int currentDuongKhi = GameManager.Instance.DuongKhi;

            if (huongHoaText != null)
            {
                huongHoaText.text = $"Hương Hỏa: <b>{currentHuongHoa}</b>";
            }

            foreach (ShopRowView row in _spawnedRows)
            {
                if (row.Data == null) continue;

                TalismanType type = row.Data.talismanType;
                int stock = _remainingStock.TryGetValue(type, out int s) ? s : 0;
                int rolledMax = _rolledMaxStock.TryGetValue(type, out int m) ? m : 0;
                int owned = GameManager.Instance.GetTalismanCount(type);
                bool unlockedForNextNight = IsUnlockedForCrafting(row.Data);
                bool canAfford = currentHuongHoa >= row.Data.huongHoaCost;
                bool canCraft = unlockedForNextNight && stock > 0 && canAfford;

                if (row.IconImage != null && row.Data.icon != null)
                {
                    row.IconImage.sprite = row.Data.icon;
                    row.IconImage.color = (unlockedForNextNight && stock > 0)
                        ? Color.white
                        : new Color(0.55f, 0.50f, 0.45f, 0.55f);
                }

                if (row.NameText != null)
                {
                    row.NameText.text = row.Data.displayName;
                }

                if (row.DescText != null)
                {
                    row.DescText.text = row.Data.shortDescription;
                }

                if (row.StockAndOwnedText != null)
                {
                    if (!unlockedForNextNight)
                    {
                        row.StockAndOwnedText.text = type == TalismanType.HoThan
                            ? "<color=#A89984>Chưa mở khóa</color>"
                            : $"<color=#A89984>Mở từ chuẩn bị Đêm {row.Data.unlockNight}</color>";
                    }
                    else
                    {
                        row.StockAndOwnedText.text = $"Trong túi: <b>{owned}</b>  •  Còn lượt: <b>{stock}/{rolledMax}</b>";
                    }
                }

                if (row.BuyButton != null)
                {
                    row.BuyButton.interactable = canCraft;
                }

                if (row.BuyButtonLabel != null)
                {
                    if (!unlockedForNextNight)
                    {
                        row.BuyButtonLabel.text = type == TalismanType.HoThan
                            ? "Chưa mở"
                            : $"Đêm {row.Data.unlockNight}";
                    }
                    else if (stock <= 0)
                    {
                        row.BuyButtonLabel.text = "Hết lượt";
                    }
                    else
                    {
                        row.BuyButtonLabel.text = $"Chế tạo ({row.Data.huongHoaCost} HH)";
                    }
                }
            }

            RefreshTinhQuanSection(currentDuongKhi);
        }

        private void RefreshTinhQuanSection(int currentDuongKhi)
        {
            int tinhQuanCount = GameManager.Instance.GetTalismanCount(TalismanType.TinhQuan);
            bool needHeal = currentDuongKhi < GameManager.MaxDuongKhi;
            bool canBurn = tinhQuanCount > 0 && needHeal;

            if (tinhQuanInfoText != null)
            {
                tinhQuanInfoText.text =
                    $"<b>Bùa Tịnh Quán hiện có: {tinhQuanCount}</b>  |  " +
                    (needHeal
                        ? "Đốt 1 lá để thanh tẩy gian tiệm và hồi phục +1 Dương Khí."
                        : $"Dương Khí đang đầy ({GameManager.MaxDuongKhi}/{GameManager.MaxDuongKhi}).");
            }

            if (useTinhQuanButton != null)
            {
                useTinhQuanButton.interactable = canBurn;
            }

            if (useTinhQuanButtonLabel != null)
            {
                if (tinhQuanCount <= 0)
                {
                    useTinhQuanButtonLabel.text = "Chưa Có Tịnh Quán";
                }
                else if (!needHeal)
                {
                    useTinhQuanButtonLabel.text = "Dương Khí Đã Đầy";
                }
                else
                {
                    useTinhQuanButtonLabel.text = "Đốt Tịnh Quán (+1 Dương Khí)";
                }
            }
        }

        private bool IsUnlockedForCrafting(TalismanDataSO data)
        {
            if (data == null) return false;

            // Bùa Hộ Thân CHỈ mở khóa sau khi vạch trần & xử lý đúng Khách Đặc Biệt Đêm 3 (HasDiaryPage == true)
            if (data.talismanType == TalismanType.HoThan)
            {
                return StoryFlagManager.Instance != null && StoryFlagManager.Instance.HasDiaryPage;
            }

            return data.unlockNight <= _nextNightNumber;
        }

        private int ApplyStockSafetyFloor(TalismanType type, int stock)
        {
            if (type == TalismanType.TinhQuan &&
                GameManager.Instance != null &&
                GameManager.Instance.DuongKhi <= 2)
            {
                return Mathf.Max(stock, 1);
            }

            if (type == TalismanType.HoThan &&
                StoryFlagManager.Instance != null &&
                StoryFlagManager.Instance.HasDiaryPage &&
                GameManager.Instance != null &&
                GameManager.Instance.GetTalismanCount(TalismanType.HoThan) == 0 &&
                !GameManager.Instance.IsHoThanArmed)
            {
                return Mathf.Max(stock, 1);
            }

            return stock;
        }

        private int RollInterNightCraftStock(TalismanType type)
        {
            switch (type)
            {
                case TalismanType.KinhChieu:
                    return UnityEngine.Random.Range(1, 4); // 1-3 lượt

                case TalismanType.SoiBong:
                case TalismanType.TroGao:
                case TalismanType.EpKhai:
                    return UnityEngine.Random.Range(1, 3); // 1-2 lượt mỗi đêm (chống thiếu bùa Đ3/Đ4/Đ5)

                case TalismanType.TinhQuan:
                    if (GameManager.Instance != null && GameManager.Instance.DuongKhi <= 2)
                    {
                        return 1; // Bảo hiểm khi Dương Khí thấp
                    }
                    return UnityEngine.Random.Range(0, 2); // 0-1 lượt

                case TalismanType.HoThan:
                    if (StoryFlagManager.Instance != null &&
                        StoryFlagManager.Instance.HasDiaryPage &&
                        GameManager.Instance != null &&
                        GameManager.Instance.GetTalismanCount(TalismanType.HoThan) == 0 &&
                        !GameManager.Instance.IsHoThanArmed)
                    {
                        return 1; // Đảm bảo 1 lượt nếu đã mở khóa mà chưa có sẵn
                    }
                    return UnityEngine.Random.Range(0, 2); // 0-1 lượt

                default:
                    return UnityEngine.Random.Range(1, 3);
            }
        }

        private void OnBuyTalismanClicked(TalismanDataSO talisman)
        {
            if (talisman == null || GameManager.Instance == null) return;

            TalismanType type = talisman.talismanType;
            if (!IsUnlockedForCrafting(talisman))
            {
                GameEvents.RaiseNotificationToast($"{talisman.displayName} chưa được mở khóa để chế tạo.");
                return;
            }

            int stock = _remainingStock.TryGetValue(type, out int s) ? s : 0;
            if (stock <= 0)
            {
                GameEvents.RaiseNotificationToast($"Đã hết lượt chế tạo {talisman.displayName} cho đêm nay.");
                return;
            }

            if (GameManager.Instance.HuongHoa < talisman.huongHoaCost)
            {
                GameEvents.RaiseNotificationToast($"Không đủ Hương Hỏa (cần {talisman.huongHoaCost}).");
                return;
            }

            GameManager.Instance.ModifyHuongHoa(-talisman.huongHoaCost);
            GameManager.Instance.AddTalisman(type, 1);
            _remainingStock[type] = stock - 1;

            AudioManager.Instance?.PlaySfx("shop_craft");
            GameEvents.RaiseNotificationToast($"Đã chế tạo 1 {talisman.displayName} (-{talisman.huongHoaCost} Hương Hỏa).");
            RefreshAll();
        }

        private void OnUseTinhQuanClicked()
        {
            if (talismanController != null)
            {
                if (!talismanController.TryUseTinhQuanInterNight(out string feedback) && !string.IsNullOrEmpty(feedback))
                {
                    GameEvents.RaiseNotificationToast(feedback);
                }
            }
            else if (GameManager.Instance != null)
            {
                if (GameManager.Instance.DuongKhi < GameManager.MaxDuongKhi &&
                    GameManager.Instance.ConsumeTalisman(TalismanType.TinhQuan))
                {
                    GameManager.Instance.ModifyDuongKhi(1);
                    AudioManager.Instance?.PlaySfx("talisman_burn");
                    GameEvents.RaiseNotificationToast("Đốt Bùa Tịnh Quán thanh tẩy gian tiệm! (+1 Dương Khí)");
                }
            }

            RefreshAll();
        }

        private void OnContinueClicked()
        {
            AudioManager.Instance?.PlaySfx("ui_click");
            Action callback = _onShopClosed;
            _onShopClosed = null;
            Hide();
            callback?.Invoke();
        }

        private void ClearRows()
        {
            foreach (ShopRowView row in _spawnedRows)
            {
                if (row.RowObject != null) Destroy(row.RowObject);
            }
            _spawnedRows.Clear();
        }

        private void HandleHuongHoaChanged(int amount) => RefreshAll();
        private void HandleDuongKhiChanged(int current, int max) => RefreshAll();
        private void HandleTalismanCountChanged(TalismanType type, int newCount) => RefreshAll();

        private static TMP_Text FindChildText(Transform root, string childName)
        {
            Transform child = root.Find(childName);
            return child != null ? child.GetComponent<TMP_Text>() : null;
        }

        private static Button FindChildButton(Transform root, string childName)
        {
            Transform child = root.Find(childName);
            return child != null ? child.GetComponent<Button>() : null;
        }
    }
}
