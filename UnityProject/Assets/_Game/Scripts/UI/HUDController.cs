using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NgaBaHoaVang.Core;
using NgaBaHoaVang.Data;

namespace NgaBaHoaVang.UI
{
    /// <summary>
    /// Thanh trạng thái góc trên màn hình: Dương khí (4 ngọn nến), Hương hỏa, Đêm hiện tại,
    /// trạng thái Bùa Hộ Thân dưới quầy, nút mở Sổ Hóa Vàng và thông báo Toast.
    /// (Không hiển thị bộ đếm số lượng khách còn lại để giữ sự hồi hộp trong đêm).
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Dương Khí (4 ngọn nến/hồn đăng)")]
        [SerializeField] private List<Image> candleIcons = new List<Image>();
        [SerializeField] private Sprite litCandleSprite;
        [SerializeField] private Sprite extinguishedCandleSprite;
        [SerializeField] private Color litCandleColor = new Color(0.95f, 0.72f, 0.25f, 1f);
        [SerializeField] private Color extinguishedCandleColor = new Color(0.28f, 0.28f, 0.30f, 0.65f);
        [SerializeField] private TMP_Text duongKhiValueText;

        [Header("Hương Hỏa & Thông tin Đêm")]
        [SerializeField] private TMP_Text huongHoaText;
        [SerializeField] private TMP_Text nightDateText;
        [SerializeField] private TMP_Text nightTitleText;

        [Header("Trạng thái Bùa Hộ Thân & Nút chức năng")]
        [SerializeField] private GameObject hoThanBadgeObject;
        [SerializeField] private Button openLedgerButton;
        [SerializeField] private GameObject ledgerUnreadDot;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button mainMenuButton;

        [Header("Thông báo ngắn (Toast)")]
        [SerializeField] private GameObject toastPanel;
        [SerializeField] private TMP_Text toastText;

        [Header("Liên kết Sổ Hóa Vàng, Cài đặt, Hộp thoại & Phản hồi Juice")]
        [SerializeField] private LedgerUI ledgerUI;
        [SerializeField] private SettingsUI settingsUI;
        [SerializeField] private ConfirmDialogUI confirmDialogUI;
        [SerializeField] private CustomerStageUI customerStageUI;

        private static readonly Color ColDamageFlash = new Color(0.451f, 0.102f, 0.141f, 1f); // #731A24
        private static readonly Color ColHoThanFlash = new Color(0.910f, 0.773f, 0.431f, 1f); // #E8C56E

        private Coroutine _toastCoroutine;
        private Coroutine _candleFlashCoroutine;
        private int _lastDuongKhi = -1;
        private bool _wasHoThanArmed;
        private bool _hasSyncedInitialState;

        private void Awake()
        {
            if (openLedgerButton != null)
            {
                openLedgerButton.onClick.AddListener(OnOpenLedgerClicked);
            }

            if (settingsButton != null)
            {
                settingsButton.onClick.AddListener(OnSettingsClicked);
            }

            if (mainMenuButton != null)
            {
                mainMenuButton.onClick.AddListener(OnMenuClicked);
            }

            if (toastPanel != null) toastPanel.SetActive(false);
            if (ledgerUnreadDot != null) ledgerUnreadDot.SetActive(false);
            if (hoThanBadgeObject != null) hoThanBadgeObject.SetActive(false);
        }

        private void OnEnable()
        {
            GameEvents.OnDuongKhiChanged += UpdateDuongKhiUI;
            GameEvents.OnHuongHoaChanged += UpdateHuongHoaUI;
            GameEvents.OnHoThanArmedChanged += UpdateHoThanBadge;
            GameEvents.OnLedgerEntryUnlocked += HandleLedgerUnlocked;
            GameEvents.OnNotificationToast += ShowToast;
        }

        private void OnDisable()
        {
            GameEvents.OnDuongKhiChanged -= UpdateDuongKhiUI;
            GameEvents.OnHuongHoaChanged -= UpdateHuongHoaUI;
            GameEvents.OnHoThanArmedChanged -= UpdateHoThanBadge;
            GameEvents.OnLedgerEntryUnlocked -= HandleLedgerUnlocked;
            GameEvents.OnNotificationToast -= ShowToast;
        }

        /// <summary>
        /// Đồng bộ toàn bộ thông số HUD với trạng thái hiện tại trong GameManager.
        /// </summary>
        public void RefreshAll()
        {
            if (GameManager.Instance == null) return;

            // Đồng bộ trạng thái gốc trước khi vẽ HUD để không kích hoạt nháy/rung khi mới vào đêm
            _lastDuongKhi = GameManager.Instance.DuongKhi;
            _wasHoThanArmed = GameManager.Instance.IsHoThanArmed;
            _hasSyncedInitialState = true;

            UpdateDuongKhiUI(GameManager.Instance.DuongKhi, GameManager.MaxDuongKhi);
            UpdateHuongHoaUI(GameManager.Instance.HuongHoa);
            UpdateHoThanBadge(GameManager.Instance.IsHoThanArmed);
        }

        public void SetNightHeader(int nightNumber, string lunarDate, string nightTitle)
        {
            if (nightDateText != null)
            {
                nightDateText.text = $"ĐÊM {nightNumber} • {lunarDate}";
            }

            if (nightTitleText != null)
            {
                nightTitleText.text = nightTitle;
            }
        }

        private void UpdateDuongKhiUI(int current, int max)
        {
            bool lostDuongKhi = _hasSyncedInitialState && _lastDuongKhi >= 0 && current < _lastDuongKhi;
            _lastDuongKhi = current;
            _hasSyncedInitialState = true;

            bool hasArtSprites = litCandleSprite != null && extinguishedCandleSprite != null;
            for (int i = 0; i < candleIcons.Count; i++)
            {
                if (candleIcons[i] != null)
                {
                    bool isLit = i < current;
                    if (hasArtSprites)
                    {
                        candleIcons[i].sprite = isLit ? litCandleSprite : extinguishedCandleSprite;
                        candleIcons[i].color = Color.white;
                        candleIcons[i].preserveAspect = true;
                    }
                    else
                    {
                        candleIcons[i].color = isLit ? litCandleColor : extinguishedCandleColor;
                    }
                }
            }

            if (duongKhiValueText != null)
            {
                duongKhiValueText.text = $"Dương Khí: {current}/{max}";
            }

            if (lostDuongKhi)
            {
                if (customerStageUI == null) customerStageUI = FindObjectOfType<CustomerStageUI>();
                customerStageUI?.PlayStageShake(8f, 0.25f);
                customerStageUI?.PlayScreenFlash(ColDamageFlash, 0.24f, 0.35f);

                // Chớp nhẹ ngọn nến vừa tắt (vị trí index = current)
                if (current >= 0 && current < candleIcons.Count && candleIcons[current] != null && gameObject.activeInHierarchy)
                {
                    if (_candleFlashCoroutine != null) StopCoroutine(_candleFlashCoroutine);
                    _candleFlashCoroutine = StartCoroutine(ExtinguishedCandlePulseRoutine(candleIcons[current]));
                }
            }
        }

        private void UpdateHuongHoaUI(int amount)
        {
            if (huongHoaText != null)
            {
                huongHoaText.text = $"Hương Hỏa: {amount}";
            }
        }

        private void UpdateHoThanBadge(bool isArmed)
        {
            // Đã bỏ nhãn "Hộ Thân: Bật/Tắt" trên HUD theo thiết kế UI mới (chỉ hiển thị bùa dán dưới bàn & ô trong khay bùa)
            if (hoThanBadgeObject != null)
            {
                hoThanBadgeObject.SetActive(false);
            }

            // Phản hồi ánh vàng ấm khi Bùa Hộ Thân tự cháy đỡ đòn trong lượt khách (true -> false)
            bool shieldConsumedInEncounter =
                _hasSyncedInitialState &&
                _wasHoThanArmed &&
                !isArmed &&
                GameManager.Instance != null &&
                GameManager.Instance.CurrentState == GameState.Encounter;

            _wasHoThanArmed = isArmed;

            if (shieldConsumedInEncounter)
            {
                if (customerStageUI == null) customerStageUI = FindObjectOfType<CustomerStageUI>();
                customerStageUI?.PlayScreenFlash(ColHoThanFlash, 0.18f, 0.30f);
            }
        }

        private IEnumerator ExtinguishedCandlePulseRoutine(Image candle)
        {
            RectTransform rt = candle.rectTransform;
            Vector3 baseScale = Vector3.one;
            const float duration = 0.35f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float pulse = Mathf.Sin(t * Mathf.PI);
                if (rt != null) rt.localScale = baseScale * (1f + 0.22f * pulse);
                if (candle != null) candle.color = Color.Lerp(Color.white, new Color(0.95f, 0.35f, 0.30f, 1f), pulse * 0.7f);
                yield return null;
            }

            if (rt != null) rt.localScale = baseScale;
            if (candle != null) candle.color = Color.white;
            _candleFlashCoroutine = null;
        }

        private void HandleLedgerUnlocked(string entryId)
        {
            if (ledgerUnreadDot != null)
            {
                ledgerUnreadDot.SetActive(true);
            }

            // Bỏ qua các khóa phụ _epkhai để không phát trùng tiếng bút lông 2 lần cùng lúc
            if (!string.IsNullOrEmpty(entryId) &&
                !entryId.EndsWith("_epkhai", System.StringComparison.OrdinalIgnoreCase))
            {
                AudioManager.Instance?.PlaySfx("clue_unlock", 0.85f);
            }
        }

        public void ShowToast(string message)
        {
            if (toastPanel == null || toastText == null || string.IsNullOrEmpty(message)) return;

            if (_toastCoroutine != null) StopCoroutine(_toastCoroutine);
            _toastCoroutine = StartCoroutine(ToastRoutine(message));
        }

        private IEnumerator ToastRoutine(string message)
        {
            toastText.text = message;
            toastPanel.SetActive(true);
            yield return new WaitForSeconds(3.2f);
            toastPanel.SetActive(false);
            _toastCoroutine = null;
        }

        private void OnOpenLedgerClicked()
        {
            if (ledgerUnreadDot != null) ledgerUnreadDot.SetActive(false);
            if (ledgerUI != null)
            {
                ledgerUI.Toggle();
            }
        }

        private void OnSettingsClicked()
        {
            if (settingsUI != null)
            {
                settingsUI.Toggle();
            }
            else
            {
                AudioManager.Instance?.PlaySfx("ui_click");
            }
        }

        private void OnMenuClicked()
        {
            AudioManager.Instance?.PlaySfx("ui_click");
            if (confirmDialogUI != null)
            {
                confirmDialogUI.Show(
                    "Quay Về Menu Chính?",
                    "Tiến trình chưa lưu của đêm hiện tại sẽ không được giữ lại (lượt Tiếp Tục sẽ bắt đầu lại từ Checkpoint đầu đêm). Bạn có chắc muốn thoát ra Menu?",
                    () => GameManager.Instance?.ReturnToMainMenu(),
                    "Về Menu",
                    "Ở Lại");
                return;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.ReturnToMainMenu();
            }
        }
    }
}
