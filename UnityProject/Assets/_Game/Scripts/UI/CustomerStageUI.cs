using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NgaBaHoaVang.Core;
using NgaBaHoaVang.Data;

namespace NgaBaHoaVang.UI
{
    /// <summary>
    /// Quản lý khu vực sân khấu quầy hàng: ô cửa gỗ hiển thị chân dung khách (có thể bấm vào để xem lại hội thoại),
    /// bóng trên vách, vật phẩm khách đặt lên bàn và Chiếc Đò Giấy ở góc phải mặt bàn.
    /// </summary>
    public class CustomerStageUI : MonoBehaviour
    {
        [Header("Ô cửa gỗ & Chân dung khách")]
        [SerializeField] private GameObject customerRoot;
        [SerializeField] private Image customerPortraitImage;
        [SerializeField] private Button customerPortraitButton;
        [SerializeField] private TMP_Text customerNamePlateText;
        [SerializeField] private TMP_Text customerStatusBadgeText;
        [SerializeField] private GameObject reviewDialogueHintObject;

        [Header("Bóng trên vách (Bùa Soi Bóng)")]
        [SerializeField] private Image wallShadowImage;
        [SerializeField] private GameObject shadowNoteBanner;
        [SerializeField] private TMP_Text shadowNoteText;

        [Header("Vật phẩm trên mặt bàn")]
        [SerializeField] private Button counterItemButton;
        [SerializeField] private Image counterItemImage;
        [SerializeField] private TMP_Text counterItemLabelText;

        [Header("Hộp xem chi tiết vật phẩm / xem lại lời thoại")]
        [SerializeField] private GameObject inspectPopupPanel;
        [SerializeField] private TMP_Text inspectPopupTitle;
        [SerializeField] private TMP_Text inspectPopupBody;
        [SerializeField] private ScrollRect inspectPopupScrollRect;
        [SerializeField] private Button inspectPopupCloseButton;

        [Header("Chiếc Đò Giấy ở góc phải quầy")]
        [SerializeField] private Image ferryBoatImage;
        [SerializeField] private TMP_Text ferryBoatStatusText;
        [SerializeField] private List<GameObject> liberatedSpiritLights = new List<GameObject>();

        public event Action OnCustomerPortraitClicked;

        private CustomerDataSO _currentCustomer;
        private bool _isRevealed;
        private bool _hasUsedKinhChieu;
        private bool _delayHideBoatForScapegoat;
        private Action _onInspectPopupClosed;

        private void Awake()
        {
            if (counterItemButton != null)
            {
                counterItemButton.onClick.AddListener(OnCounterItemClicked);
            }

            if (customerPortraitButton != null)
            {
                customerPortraitButton.onClick.AddListener(HandlePortraitClicked);
            }

            if (inspectPopupCloseButton != null)
            {
                inspectPopupCloseButton.onClick.AddListener(OnInspectPopupCloseClicked);
            }

            if (inspectPopupScrollRect == null && inspectPopupPanel != null)
            {
                inspectPopupScrollRect = inspectPopupPanel.GetComponentInChildren<ScrollRect>(true);
            }

            HideCustomer();
            HideInspectPopup();
        }

        private void OnEnable()
        {
            GameEvents.OnStoryFlagsChanged += SyncFerryBoatFromStoryFlags;
        }

        private void OnDisable()
        {
            GameEvents.OnStoryFlagsChanged -= SyncFerryBoatFromStoryFlags;
        }

        private void SyncFerryBoatFromStoryFlags()
        {
            if (StoryFlagManager.Instance == null) return;
            bool boatTaken = !_delayHideBoatForScapegoat && StoryFlagManager.Instance.DidScapegoatRitual;
            UpdateFerryBoatDisplay(
                StoryFlagManager.Instance.HasCraftedOffering,
                StoryFlagManager.Instance.LiberatedFerrySpiritsCount,
                StoryFlagManager.Instance.TotalFerrySpirits,
                boatTaken);
        }

        /// <summary>
        /// Đánh dấu đã dùng Bùa Kính Chiếu lên khách hiện tại (chỉ khi đó mới cho phép hiển thị dòng [Đã soi rõ] trên vật phẩm quầy).
        /// </summary>
        public void MarkKinhChieuInspected()
        {
            _hasUsedKinhChieu = true;
        }

        /// <summary>
        /// Tạm giữ nguyên hình chiếc đò trên bàn trong lúc phát các dòng đầu của Lễ Thế Mạng Đêm 4, chờ đúng câu n4_c10_scape_03 mới ẩn.
        /// </summary>
        public void SetDelayHideBoatForScapegoat(bool delay)
        {
            _delayHideBoatForScapegoat = delay;
        }

        /// <summary>
        /// Ẩn Chiếc Đò Giấy trên góc bàn khi Thủ phạm Đêm 4 ôm đò bước vào màn mưa.
        /// </summary>
        public void RevealBoatTakenByCulprit()
        {
            _delayHideBoatForScapegoat = false;
            SyncFerryBoatFromStoryFlags();
        }

        /// <summary>
        /// Hiển thị khách mới bước vào ô cửa và đặt vật phẩm lên bàn.
        /// </summary>
        public void ShowCustomer(CustomerDataSO customer)
        {
            _currentCustomer = customer;
            _isRevealed = false;
            _hasUsedKinhChieu = false;

            if (customer == null)
            {
                HideCustomer();
                return;
            }

            if (customerRoot != null) customerRoot.SetActive(true);

            if (customerPortraitImage != null)
            {
                customerPortraitImage.gameObject.SetActive(true);
                customerPortraitImage.sprite = customer.baseSprite;
                customerPortraitImage.color = Color.white;
            }

            if (customerNamePlateText != null)
            {
                customerNamePlateText.text = customer.displayName;
            }

            if (customerStatusBadgeText != null)
            {
                customerStatusBadgeText.gameObject.SetActive(false);
            }

            SetReviewHintVisible(false);

            if (wallShadowImage != null) wallShadowImage.gameObject.SetActive(false);
            if (shadowNoteBanner != null) shadowNoteBanner.SetActive(false);

            bool hasItem = !string.IsNullOrEmpty(customer.counterItemName);
            if (counterItemButton != null) counterItemButton.gameObject.SetActive(hasItem);
            if (hasItem)
            {
                if (counterItemImage != null) counterItemImage.sprite = customer.counterItemSprite;
                if (counterItemLabelText != null) counterItemLabelText.text = customer.counterItemName;
            }

            HideInspectPopup();
        }

        public void HideCustomer()
        {
            _currentCustomer = null;
            if (customerRoot != null) customerRoot.SetActive(false);
            if (wallShadowImage != null) wallShadowImage.gameObject.SetActive(false);
            if (shadowNoteBanner != null) shadowNoteBanner.SetActive(false);
            if (counterItemButton != null) counterItemButton.gameObject.SetActive(false);
            SetReviewHintVisible(false);
            HideInspectPopup();
        }

        /// <summary>
        /// Hiện gợi ý cho phép bấm vào khách để xem lại lời thoại khi đang ở giai đoạn quyết định.
        /// </summary>
        public void SetReviewHintVisible(bool visible)
        {
            if (reviewDialogueHintObject != null)
            {
                reviewDialogueHintObject.SetActive(visible);
            }
        }

        /// <summary>
        /// Mở bảng xem lại toàn bộ lời thoại đã nghe của vị khách hiện tại (kể cả thoại sau khi dùng bùa).
        /// </summary>
        public void ShowDialogueReviewPopup(string customerName, List<DialogueLineData> heardLines)
        {
            if (heardLines == null || heardLines.Count == 0) return;

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < heardLines.Count; i++)
            {
                DialogueLineData line = heardLines[i];
                if (line == null) continue;

                if (!string.IsNullOrEmpty(line.speakerName))
                {
                    sb.Append($"<color=#E8C56E><b>{line.speakerName}:</b></color> ");
                }

                sb.Append(line.text);
                if (i < heardLines.Count - 1)
                {
                    sb.Append("\n\n");
                }
            }

            ShowInspectPopup($"Lời thoại của {customerName}", sb.ToString());
        }

        public void SetRevealedVisuals(bool revealed, string statusTag = "ĐÃ VẠCH TRẦN")
        {
            _isRevealed = revealed;
            if (_currentCustomer == null) return;

            if (customerPortraitImage != null)
            {
                Sprite target = revealed && _currentCustomer.revealedSprite != null
                    ? _currentCustomer.revealedSprite
                    : _currentCustomer.baseSprite;
                customerPortraitImage.sprite = target;
            }

            if (counterItemImage != null && revealed && _currentCustomer.revealedCounterItemSprite != null)
            {
                counterItemImage.sprite = _currentCustomer.revealedCounterItemSprite;
            }

            if (customerStatusBadgeText != null && revealed)
            {
                customerStatusBadgeText.text = statusTag;
                customerStatusBadgeText.gameObject.SetActive(true);
            }
        }

        public void RevealShadow()
        {
            if (_currentCustomer == null) return;

            if (wallShadowImage != null)
            {
                wallShadowImage.gameObject.SetActive(_currentCustomer.shadowSprite != null);
                if (_currentCustomer.shadowSprite != null)
                {
                    wallShadowImage.sprite = _currentCustomer.shadowSprite;
                    wallShadowImage.color = _currentCustomer.shadowType == ShadowType.FaintSpirit
                        ? new Color(0.75f, 0.85f, 0.82f, 0.45f)
                        : new Color(0.08f, 0.08f, 0.09f, 0.82f);
                }
            }

            if (shadowNoteBanner != null && shadowNoteText != null)
            {
                string fallbackDesc = _currentCustomer.shadowType switch
                {
                    ShadowType.Normal => "Ánh đèn dầu chiếu ra bóng người rõ nét, ổn định trên vách.",
                    ShadowType.FaintSpirit => "Bóng trên vách nhạt nhòa, viền mờ như sương khói (dấu hiệu vong thiện).",
                    ShadowType.DistortedOrNone => "Ánh đèn bùng sáng nhưng vách tường hầu như KHÔNG CÓ BÓNG hoặc méo mó dị thường!",
                    _ => ""
                };

                shadowNoteText.text = string.IsNullOrEmpty(_currentCustomer.shadowDescription)
                    ? fallbackDesc
                    : _currentCustomer.shadowDescription;
                shadowNoteBanner.SetActive(true);
            }
        }

        public void ShowInspectPopup(string title, string description, Action onClosed = null)
        {
            if (inspectPopupPanel == null)
            {
                onClosed?.Invoke();
                return;
            }

            _onInspectPopupClosed = onClosed;
            if (inspectPopupTitle != null) inspectPopupTitle.text = title;
            if (inspectPopupBody != null) inspectPopupBody.text = description;
            inspectPopupPanel.SetActive(true);

            if (inspectPopupScrollRect == null)
            {
                inspectPopupScrollRect = inspectPopupPanel.GetComponentInChildren<ScrollRect>(true);
            }

            if (inspectPopupScrollRect != null)
            {
                Canvas.ForceUpdateCanvases();
                inspectPopupScrollRect.verticalNormalizedPosition = 1f;
            }
        }

        public void HideInspectPopup()
        {
            _onInspectPopupClosed = null;
            if (inspectPopupPanel != null) inspectPopupPanel.SetActive(false);
        }

        private void OnInspectPopupCloseClicked()
        {
            Action callback = _onInspectPopupClosed;
            _onInspectPopupClosed = null;
            if (inspectPopupPanel != null) inspectPopupPanel.SetActive(false);
            callback?.Invoke();
        }

        public void UpdateFerryBoatDisplay(
            bool hasCraftedLiberationBoat,
            int liberatedCount,
            int totalFerrySpirits,
            bool boatTakenByCulprit = false)
        {
            if (boatTakenByCulprit)
            {
                if (ferryBoatImage != null) ferryBoatImage.gameObject.SetActive(false);
                if (ferryBoatStatusText != null) ferryBoatStatusText.text = "Góc bàn trống (Đã giao Đò)";

                for (int i = 0; i < liberatedSpiritLights.Count; i++)
                {
                    if (liberatedSpiritLights[i] != null)
                    {
                        liberatedSpiritLights[i].SetActive(false);
                    }
                }
                return;
            }

            if (ferryBoatImage != null)
            {
                ferryBoatImage.gameObject.SetActive(true);
                ferryBoatImage.color = hasCraftedLiberationBoat
                    ? new Color(0.96f, 0.86f, 0.56f, 1f)
                    : new Color(0.75f, 0.72f, 0.65f, 0.92f);
            }

            if (ferryBoatStatusText != null)
            {
                ferryBoatStatusText.text = hasCraftedLiberationBoat
                    ? "Đò Siêu Thoát"
                    : "Đò Giấy Không Người";
            }

            EnsureSpiritLightCapacity(totalFerrySpirits);

            for (int i = 0; i < liberatedSpiritLights.Count; i++)
            {
                if (liberatedSpiritLights[i] != null)
                {
                    liberatedSpiritLights[i].SetActive(hasCraftedLiberationBoat && i < liberatedCount);
                }
            }
        }

        /// <summary>
        /// Tự mở rộng số đốm sáng trên Chiếc Đò Siêu Thoát nếu Đêm 5 có nhiều hơn 3 Oán linh Bến Cũ.
        /// </summary>
        private void EnsureSpiritLightCapacity(int requiredCount)
        {
            if (requiredCount <= liberatedSpiritLights.Count || liberatedSpiritLights.Count == 0) return;

            GameObject template = liberatedSpiritLights[0];
            if (template == null || template.transform.parent == null) return;

            while (liberatedSpiritLights.Count < requiredCount)
            {
                GameObject clone = Instantiate(template, template.transform.parent);
                clone.name = $"SpiritOrb_{liberatedSpiritLights.Count + 1}";
                clone.SetActive(false);
                liberatedSpiritLights.Add(clone);
            }

            // Sắp xếp đều các đốm sáng dọc thân Chiếc Đò Siêu Thoát
            int count = liberatedSpiritLights.Count;
            float spanStart = 0.14f;
            float spanEnd = 0.86f;
            float step = count > 1 ? (spanEnd - spanStart) / (count - 1) : 0f;
            float orbWidth = Mathf.Min(0.08f, 0.56f / count);

            for (int i = 0; i < count; i++)
            {
                RectTransform rt = liberatedSpiritLights[i]?.GetComponent<RectTransform>();
                if (rt == null) continue;
                float centerX = count > 1 ? spanStart + i * step : 0.5f;
                rt.anchorMin = new Vector2(centerX - orbWidth * 0.5f, 0.55f);
                rt.anchorMax = new Vector2(centerX + orbWidth * 0.5f, 0.75f);
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
            }
        }

        private void HandlePortraitClicked()
        {
            if (_currentCustomer == null) return;
            OnCustomerPortraitClicked?.Invoke();
        }

        private void OnCounterItemClicked()
        {
            if (_currentCustomer == null) return;
            AudioManager.Instance?.PlaySfx("ui_click", 0.7f);

            string desc = _currentCustomer.counterItemDescription;
            // Chỉ hiển thị chi tiết [Đã soi rõ] khi người chơi THỰC SỰ đã dùng Bùa Kính Chiếu
            if (_hasUsedKinhChieu && _currentCustomer.hiddenClues != null && _currentCustomer.hiddenClues.Count > 0)
            {
                desc += $"\n\n<color=#B83227>[Đã soi rõ] {_currentCustomer.hiddenClues[0].clueDescription}</color>";
            }

            ShowInspectPopup(_currentCustomer.counterItemName, desc);
        }
    }
}
