using System;
using System.Collections;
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
        [SerializeField] private CanvasGroup customerCanvasGroup;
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
        [SerializeField] private Image inspectPopupIllustration;
        [SerializeField] private ScrollRect inspectPopupScrollRect;
        [SerializeField] private Button inspectPopupCloseButton;

        [Header("Chiếc Đò Giấy ở góc phải quầy")]
        [SerializeField] private Image ferryBoatImage;
        [SerializeField] private Sprite unmannedBoatSprite;
        [SerializeField] private Sprite liberationBoatSprite;
        [SerializeField] private Sprite fullLiberationBoatSprite;
        [SerializeField] private TMP_Text ferryBoatStatusText;
        [SerializeField] private List<GameObject> liberatedSpiritLights = new List<GameObject>();

        [Header("Bùa Hộ Thân dán dưới mép quầy (tùy chọn)")]
        [SerializeField] private GameObject hoThanUnderDeskObject;
        [SerializeField] private Image hoThanUnderDeskImage;

        [Header("Hiệu ứng phản hồi (Polish / Juice)")]
        [SerializeField] private RectTransform shakeTargetRect;
        [SerializeField] private Image screenFlashOverlay;

        public event Action OnCustomerPortraitClicked;

        private CustomerDataSO _currentCustomer;
        private bool _isRevealed;
        private bool _hasUsedKinhChieu;
        private bool _delayHideBoatForScapegoat;
        private Action _onInspectPopupClosed;
        private Sprite _defaultCounterItemSprite;

        private Vector3 _customerRootBaseScale = Vector3.one;
        private Vector2 _stageBaseAnchoredPos = Vector2.zero;
        private Coroutine _customerFadeCoroutine;
        private Coroutine _revealPunchCoroutine;
        private Coroutine _stageShakeCoroutine;
        private Coroutine _screenFlashCoroutine;

        public bool IsInspectPopupOpen => inspectPopupPanel != null && inspectPopupPanel.activeSelf;

        private void Awake()
        {
            if (counterItemImage != null)
            {
                _defaultCounterItemSprite = counterItemImage.sprite;
            }

            if (customerRoot != null)
            {
                _customerRootBaseScale = customerRoot.transform.localScale;
                if (customerCanvasGroup == null)
                {
                    customerCanvasGroup = customerRoot.GetComponent<CanvasGroup>();
                    if (customerCanvasGroup == null)
                    {
                        customerCanvasGroup = customerRoot.AddComponent<CanvasGroup>();
                    }
                }
            }

            if (shakeTargetRect == null)
            {
                shakeTargetRect = GetComponent<RectTransform>();
            }
            if (shakeTargetRect != null)
            {
                _stageBaseAnchoredPos = shakeTargetRect.anchoredPosition;
            }

            if (screenFlashOverlay != null)
            {
                screenFlashOverlay.raycastTarget = false;
                Color c = screenFlashOverlay.color;
                c.a = 0f;
                screenFlashOverlay.color = c;
            }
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
            GameEvents.OnHoThanArmedChanged += UpdateHoThanUnderDeskVisual;
            if (GameManager.Instance != null)
            {
                UpdateHoThanUnderDeskVisual(GameManager.Instance.IsHoThanArmed);
            }
            else if (hoThanUnderDeskObject != null)
            {
                hoThanUnderDeskObject.SetActive(false);
            }
        }

        private void OnDisable()
        {
            GameEvents.OnStoryFlagsChanged -= SyncFerryBoatFromStoryFlags;
            GameEvents.OnHoThanArmedChanged -= UpdateHoThanUnderDeskVisual;
            ResetTransientVisualEffects();
        }

        private void UpdateHoThanUnderDeskVisual(bool isArmed)
        {
            if (hoThanUnderDeskObject != null)
            {
                hoThanUnderDeskObject.SetActive(isArmed);
            }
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

            StopCustomerTransitions();

            if (customerRoot != null)
            {
                customerRoot.transform.localScale = _customerRootBaseScale;
                customerRoot.SetActive(true);

                if (customerCanvasGroup != null)
                {
                    customerCanvasGroup.alpha = 0f;
                    _customerFadeCoroutine = StartCoroutine(FadeCustomerCanvasRoutine(0.28f));
                }
            }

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
                if (counterItemImage != null)
                {
                    // R2-M4: Chỉ ghi đè sprite nếu khách có sprite vật phẩm riêng, giữ nguyên nền hộp mặc định khi null
                    counterItemImage.sprite = customer.counterItemSprite != null
                        ? customer.counterItemSprite
                        : _defaultCounterItemSprite;
                }
                if (counterItemLabelText != null) counterItemLabelText.text = customer.counterItemName;
            }

            HideInspectPopup();
        }

        public void HideCustomer()
        {
            _currentCustomer = null;
            StopCustomerTransitions();
            if (customerRoot != null)
            {
                customerRoot.transform.localScale = _customerRootBaseScale;
                if (customerCanvasGroup != null) customerCanvasGroup.alpha = 1f;
                customerRoot.SetActive(false);
            }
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

            if (revealed && customerRoot != null && customerRoot.activeInHierarchy)
            {
                if (_revealPunchCoroutine != null) StopCoroutine(_revealPunchCoroutine);
                _revealPunchCoroutine = StartCoroutine(RevealScalePunchRoutine(1.035f, 0.22f));
            }
        }

        /// <summary>
        /// Rung nhẹ sân khấu quầy khi mất Dương Khí (luôn trả chính xác anchoredPosition gốc về ban đầu kể cả khi bị ngắt).
        /// </summary>
        public void PlayStageShake(float amplitude = 8f, float duration = 0.25f)
        {
            if (shakeTargetRect == null || !gameObject.activeInHierarchy) return;

            if (_stageShakeCoroutine != null)
            {
                StopCoroutine(_stageShakeCoroutine);
                shakeTargetRect.anchoredPosition = _stageBaseAnchoredPos;
            }
            _stageShakeCoroutine = StartCoroutine(StageShakeRoutine(amplitude, duration));
        }

        /// <summary>
        /// Nháy nhẹ màn hình bằng màu huyết tối (mất Dương Khí) hoặc ánh vàng ấm (Bùa Hộ Thân đỡ đòn).
        /// </summary>
        public void PlayScreenFlash(Color tint, float maxAlpha, float duration)
        {
            if (screenFlashOverlay == null || !gameObject.activeInHierarchy) return;

            if (_screenFlashCoroutine != null)
            {
                StopCoroutine(_screenFlashCoroutine);
            }
            _screenFlashCoroutine = StartCoroutine(ScreenFlashRoutine(tint, Mathf.Clamp01(maxAlpha), Mathf.Max(0.05f, duration)));
        }

        private void StopCustomerTransitions()
        {
            if (_customerFadeCoroutine != null)
            {
                StopCoroutine(_customerFadeCoroutine);
                _customerFadeCoroutine = null;
            }
            if (_revealPunchCoroutine != null)
            {
                StopCoroutine(_revealPunchCoroutine);
                _revealPunchCoroutine = null;
            }
        }

        private void ResetTransientVisualEffects()
        {
            StopCustomerTransitions();
            if (customerRoot != null) customerRoot.transform.localScale = _customerRootBaseScale;
            if (customerCanvasGroup != null) customerCanvasGroup.alpha = 1f;

            if (_stageShakeCoroutine != null)
            {
                StopCoroutine(_stageShakeCoroutine);
                _stageShakeCoroutine = null;
            }
            if (shakeTargetRect != null) shakeTargetRect.anchoredPosition = _stageBaseAnchoredPos;

            if (_screenFlashCoroutine != null)
            {
                StopCoroutine(_screenFlashCoroutine);
                _screenFlashCoroutine = null;
            }
            if (screenFlashOverlay != null)
            {
                Color c = screenFlashOverlay.color;
                c.a = 0f;
                screenFlashOverlay.color = c;
            }
        }

        private IEnumerator FadeCustomerCanvasRoutine(float duration)
        {
            float elapsed = 0f;
            float safeDuration = Mathf.Max(0.05f, duration);
            while (elapsed < safeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                if (customerCanvasGroup != null)
                {
                    customerCanvasGroup.alpha = Mathf.Clamp01(elapsed / safeDuration);
                }
                yield return null;
            }

            if (customerCanvasGroup != null) customerCanvasGroup.alpha = 1f;
            _customerFadeCoroutine = null;
        }

        private IEnumerator RevealScalePunchRoutine(float peakMultiplier, float duration)
        {
            float half = Mathf.Max(0.04f, duration * 0.5f);
            Vector3 peakScale = _customerRootBaseScale * peakMultiplier;

            float t = 0f;
            while (t < half)
            {
                t += Time.unscaledDeltaTime;
                if (customerRoot != null)
                {
                    customerRoot.transform.localScale = Vector3.Lerp(_customerRootBaseScale, peakScale, Mathf.Clamp01(t / half));
                }
                yield return null;
            }

            t = 0f;
            while (t < half)
            {
                t += Time.unscaledDeltaTime;
                if (customerRoot != null)
                {
                    customerRoot.transform.localScale = Vector3.Lerp(peakScale, _customerRootBaseScale, Mathf.Clamp01(t / half));
                }
                yield return null;
            }

            if (customerRoot != null) customerRoot.transform.localScale = _customerRootBaseScale;
            _revealPunchCoroutine = null;
        }

        private IEnumerator StageShakeRoutine(float amplitude, float duration)
        {
            float elapsed = 0f;
            float safeDuration = Mathf.Max(0.05f, duration);

            while (elapsed < safeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = Mathf.Clamp01(elapsed / safeDuration);
                float damper = 1f - progress;
                float offsetX = (UnityEngine.Random.value * 2f - 1f) * amplitude * damper;
                float offsetY = (UnityEngine.Random.value * 2f - 1f) * amplitude * 0.6f * damper;
                if (shakeTargetRect != null)
                {
                    shakeTargetRect.anchoredPosition = _stageBaseAnchoredPos + new Vector2(offsetX, offsetY);
                }
                yield return null;
            }

            if (shakeTargetRect != null) shakeTargetRect.anchoredPosition = _stageBaseAnchoredPos;
            _stageShakeCoroutine = null;
        }

        private IEnumerator ScreenFlashRoutine(Color tint, float maxAlpha, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                if (screenFlashOverlay != null)
                {
                    screenFlashOverlay.color = new Color(tint.r, tint.g, tint.b, Mathf.Lerp(maxAlpha, 0f, t));
                }
                yield return null;
            }

            if (screenFlashOverlay != null)
            {
                screenFlashOverlay.color = new Color(tint.r, tint.g, tint.b, 0f);
            }
            _screenFlashCoroutine = null;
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
                        ? new Color(0.86f, 0.96f, 0.92f, 0.72f)
                        : new Color(0.05f, 0.05f, 0.06f, 0.72f);
                }
            }

            if (shadowNoteBanner != null && shadowNoteText != null)
            {
                string fallbackDesc = _currentCustomer.shadowType switch
                {
                    ShadowType.Normal => "Ánh đèn dầu chiếu ra bóng người rõ nét, ổn định trên vách.",
                    ShadowType.FaintSpirit => "Bóng trên vách nhạt nhòa, viền mờ như sương khói (dấu hiệu vong linh không ác ý).",
                    ShadowType.DistortedOrNone => "Ánh đèn bùng sáng nhưng vách tường hầu như KHÔNG CÓ BÓNG hoặc méo mó dị thường!",
                    _ => ""
                };

                shadowNoteText.text = string.IsNullOrEmpty(_currentCustomer.shadowDescription)
                    ? fallbackDesc
                    : _currentCustomer.shadowDescription;
                shadowNoteBanner.SetActive(true);
            }
        }

        public void ShowInspectPopup(string title, string description, Action onClosed = null, Sprite illustration = null)
        {
            if (inspectPopupPanel == null)
            {
                onClosed?.Invoke();
                return;
            }

            _onInspectPopupClosed = onClosed;
            if (inspectPopupTitle != null) inspectPopupTitle.text = title;
            if (inspectPopupBody != null) inspectPopupBody.text = description;

            if (inspectPopupScrollRect == null)
            {
                inspectPopupScrollRect = inspectPopupPanel.GetComponentInChildren<ScrollRect>(true);
            }

            bool hasIllustration = inspectPopupIllustration != null && illustration != null;
            if (inspectPopupIllustration != null)
            {
                inspectPopupIllustration.gameObject.SetActive(hasIllustration);
                if (hasIllustration)
                {
                    inspectPopupIllustration.sprite = illustration;
                    inspectPopupIllustration.preserveAspect = true;
                }
            }

            if (inspectPopupScrollRect != null)
            {
                RectTransform scrollRt = inspectPopupScrollRect.GetComponent<RectTransform>();
                if (scrollRt != null)
                {
                    scrollRt.anchorMin = new Vector2(0.05f, 0.06f);
                    scrollRt.anchorMax = new Vector2(0.95f, hasIllustration ? 0.45f : 0.81f);
                    scrollRt.offsetMin = Vector2.zero;
                    scrollRt.offsetMax = Vector2.zero;
                }
            }

            inspectPopupPanel.SetActive(true);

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

            bool isFullyLiberated = hasCraftedLiberationBoat && totalFerrySpirits > 0 && liberatedCount >= totalFerrySpirits;
            bool usingFullGlowArt = isFullyLiberated && fullLiberationBoatSprite != null;

            if (ferryBoatImage != null)
            {
                ferryBoatImage.gameObject.SetActive(true);

                // Đêm 1–4: Boat_01_Unmanned | Đêm 5 (0..3): Boat_02_Liberation | Đủ 4/4: Boat_03_SpiritLight (bừng sáng trọn vẹn)
                Sprite targetBoatSprite = usingFullGlowArt
                    ? fullLiberationBoatSprite
                    : (hasCraftedLiberationBoat ? liberationBoatSprite : unmannedBoatSprite);

                if (targetBoatSprite != null)
                {
                    ferryBoatImage.sprite = targetBoatSprite;
                    ferryBoatImage.color = Color.white;
                }
                else
                {
                    ferryBoatImage.color = hasCraftedLiberationBoat
                        ? new Color(0.96f, 0.86f, 0.56f, 1f)
                        : new Color(0.75f, 0.72f, 0.65f, 0.92f);
                }
            }

            if (ferryBoatStatusText != null)
            {
                ferryBoatStatusText.text = hasCraftedLiberationBoat
                    ? "Đò Siêu Thoát"
                    : "Đò Giấy Không Người";
            }

            EnsureSpiritLightCapacity(totalFerrySpirits);

            // Khi đã chuyển sang Boat_03_SpiritLight (sẵn 4 đốm sáng vàng) thì ẩn 4 orb rời
            for (int i = 0; i < liberatedSpiritLights.Count; i++)
            {
                if (liberatedSpiritLights[i] != null)
                {
                    liberatedSpiritLights[i].SetActive(!usingFullGlowArt && hasCraftedLiberationBoat && i < liberatedCount);
                }
            }
        }

        // Tọa độ 4 đốm sáng khớp chính xác vị trí 4 quầng lửa trên thân/mui Chiếc Đò trong Boat_03_SpiritLight
        private static readonly Vector2[] FourSpiritOrbCenters =
        {
            new Vector2(0.375f, 0.61f),
            new Vector2(0.465f, 0.67f),
            new Vector2(0.555f, 0.76f),
            new Vector2(0.640f, 0.71f)
        };

        /// <summary>
        /// Tự mở rộng và căn đều số đốm sáng nằm gọn trên thân/mui Chiếc Đò Siêu Thoát.
        /// </summary>
        private void EnsureSpiritLightCapacity(int requiredCount)
        {
            if (liberatedSpiritLights.Count == 0) return;

            GameObject template = liberatedSpiritLights[0];
            if (template != null && template.transform.parent != null)
            {
                while (liberatedSpiritLights.Count < requiredCount)
                {
                    GameObject clone = Instantiate(template, template.transform.parent);
                    clone.name = $"SpiritOrb_{liberatedSpiritLights.Count + 1}";
                    clone.SetActive(false);
                    liberatedSpiritLights.Add(clone);
                }
            }

            LayoutSpiritLights();
        }

        private void LayoutSpiritLights()
        {
            int count = liberatedSpiritLights.Count;
            if (count == 0) return;

            const float orbW = 0.080f;
            const float orbH = 0.200f;

            for (int i = 0; i < count; i++)
            {
                RectTransform rt = liberatedSpiritLights[i]?.GetComponent<RectTransform>();
                if (rt == null) continue;

                Vector2 center;
                if (count == FourSpiritOrbCenters.Length)
                {
                    center = FourSpiritOrbCenters[i];
                }
                else
                {
                    float t = count > 1 ? (float)i / (count - 1) : 0.5f;
                    center = new Vector2(Mathf.Lerp(0.375f, 0.640f, t), Mathf.Lerp(0.62f, 0.74f, Mathf.Sin(t * Mathf.PI)));
                }

                rt.anchorMin = new Vector2(center.x - orbW * 0.5f, center.y - orbH * 0.5f);
                rt.anchorMax = new Vector2(center.x + orbW * 0.5f, center.y + orbH * 0.5f);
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
