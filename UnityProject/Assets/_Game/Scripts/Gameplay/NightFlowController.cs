using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using NgaBaHoaVang.Core;
using NgaBaHoaVang.Data;
using NgaBaHoaVang.UI;

namespace NgaBaHoaVang.Gameplay
{
    /// <summary>
    /// Điều phối toàn bộ diễn biến 5 đêm trong GameplayScene duy nhất:
    /// lưu Checkpoint đầu đêm, mở khóa Sổ Hóa Vàng, chế tạo Đò Siêu Thoát đầu Đêm 5,
    /// gọi lần lượt từng khách và chuyển sang tổng kết / cửa hàng giữa đêm.
    /// </summary>
    public class NightFlowController : MonoBehaviour
    {
        [Header("Dữ liệu dự phòng khi bấm Play trực tiếp tại GameplayScene")]
        [SerializeField] private GameDatabaseSO fallbackDatabase;

        [Header("Liên kết Gameplay & UI")]
        [SerializeField] private EncounterController encounterController;
        [SerializeField] private HUDController hudController;
        [SerializeField] private DialogueUI dialogueUI;
        [SerializeField] private CustomerStageUI customerStageUI;
        [SerializeField] private NightSummaryUI nightSummaryUI;
        [SerializeField] private InterNightShopUI interNightShopUI;

        [Header("Ảnh minh họa Popup chế tạo Đò Siêu Thoát (Đêm 5)")]
        [SerializeField] private Sprite liberationRecipeIllustration;

        [Header("Hiệu ứng chuyển cảnh mở màn đầu Đêm")]
        [SerializeField] private Image sceneFadeOverlay;

        private NightConfigSO _currentNightConfig;
        private int _currentCustomerIndex;
        private int _correctCountThisNight;
        private int _huongHoaEarnedThisNight;
        private Coroutine _sceneFadeCoroutine;

        private void Start()
        {
            EnsureCoreManagersForDirectPlay();
            StartNight(GameManager.Instance.CurrentNight);
        }

        /// <summary>
        /// Hỗ trợ chạy thử trực tiếp từ GameplayScene mà không cần đi qua MainMenuScene.
        /// </summary>
        private void EnsureCoreManagersForDirectPlay()
        {
            if (AudioManager.Instance == null)
            {
                GameObject audioObj = new GameObject("AudioManager");
                audioObj.AddComponent<AudioManager>();
            }

            if (GameManager.Instance == null)
            {
                GameObject gmObj = new GameObject("GameManager");
                gmObj.AddComponent<StoryFlagManager>();
                GameManager gm = gmObj.AddComponent<GameManager>();

                // Gán database dự phòng bằng reflection nhẹ nếu chạy trực tiếp GameplayScene khi dev
                if (fallbackDatabase != null)
                {
                    var field = typeof(GameManager).GetField("database",
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    field?.SetValue(gm, fallbackDatabase);
                }
            }

            // Nếu bấm Play trực tiếp trong GameplayScene (trạng thái vẫn là MainMenu) -> nạp trạng thái Đêm 1 mẫu
            if (GameManager.Instance.CurrentState == GameState.MainMenu)
            {
                InitializeDirectNight1State(GameManager.Instance);
            }
        }

        private void InitializeDirectNight1State(GameManager gm)
        {
            StoryFlagManager.Instance.ResetAllFlags(4);
            if (gm.Database != null)
            {
                foreach (var entry in gm.Database.ledgerEntries)
                {
                    if (entry != null && entry.unlockedByDefault)
                    {
                        StoryFlagManager.Instance.UnlockLedgerEntry(entry.entryId);
                    }
                }
            }

            if (gm.GetTalismanCount(TalismanType.KinhChieu) == 0 &&
                gm.GetTalismanCount(TalismanType.SoiBong) == 0 &&
                gm.GetTalismanCount(TalismanType.EpKhai) == 0)
            {
                gm.ModifyHuongHoa(15);
                gm.AddTalisman(TalismanType.KinhChieu, 2);
                gm.AddTalisman(TalismanType.SoiBong, 2);
                gm.AddTalisman(TalismanType.EpKhai, 1);
            }
        }

        /// <summary>
        /// Bắt đầu một đêm mới (Đêm 1 -> Đêm 5).
        /// </summary>
        public void StartNight(int nightNumber)
        {
            if (GameManager.Instance == null || GameManager.Instance.Database == null)
            {
                Debug.LogError("[NightFlowController] Thiếu GameManager hoặc GameDatabaseSO!");
                return;
            }

            _currentNightConfig = GameManager.Instance.Database.GetNightConfig(nightNumber);
            if (_currentNightConfig == null)
            {
                GameEvents.RaiseNotificationToast($"Chưa có dữ liệu cho Đêm {nightNumber}. Quay lại Đêm 1 để kiểm thử.");
                _currentNightConfig = GameManager.Instance.Database.GetNightConfig(1);
                if (_currentNightConfig == null) return;
            }

            _currentCustomerIndex = 0;
            _correctCountThisNight = 0;
            _huongHoaEarnedThisNight = 0;

            GameManager.Instance.SetGameState(GameState.NightIntro);
            GameEvents.RaiseNightStarted(_currentNightConfig.nightNumber);
            PlayNightStartFadeIn(0.45f);

            // Mở khóa các ghi chép Sổ Hóa Vàng mặc định của đêm này trước khi lưu Checkpoint
            if (StoryFlagManager.Instance != null && _currentNightConfig.autoUnlockLedgerEntries != null)
            {
                foreach (var entry in _currentNightConfig.autoUnlockLedgerEntries)
                {
                    if (entry != null)
                    {
                        StoryFlagManager.Instance.UnlockLedgerEntry(entry.entryId);
                    }
                }
            }

            // Đồng bộ tổng số Oán linh Bến Cũ ở Đêm 5 (chưa bật HasCraftedOffering cho tới khi chạy xong thoại đầu đêm)
            bool shouldCraftBoatAfterIntro = false;
            if (_currentNightConfig.nightNumber == 5 && StoryFlagManager.Instance != null)
            {
                int ferrySpiritCount = 0;
                if (_currentNightConfig.customers != null)
                {
                    foreach (var c in _currentNightConfig.customers)
                    {
                        if (c != null && c.isNight5FerrySpirit) ferrySpiritCount++;
                    }
                }

                if (ferrySpiritCount > 0)
                {
                    StoryFlagManager.Instance.SetTotalFerrySpirits(ferrySpiritCount);
                }

                // R2-H1: Đảm bảo đầu Đêm 5 luôn bắt đầu ở trạng thái trước khi biến hình Đò
                // để mỗi lần Tiếp Tục / Chọn Đêm Đ5 đều khớp trọn nhịp thoại mở đầu + biến hình Đò + popup
                if (StoryFlagManager.Instance.CanCraftLiberationBoat() &&
                    StoryFlagManager.Instance.HasCraftedOffering &&
                    StoryFlagManager.Instance.LiberatedFerrySpiritsCount == 0)
                {
                    StoryFlagManager.Instance.SetHasCraftedOffering(false);
                }

                shouldCraftBoatAfterIntro =
                    StoryFlagManager.Instance.CanCraftLiberationBoat() &&
                    !StoryFlagManager.Instance.HasCraftedOffering;
            }

            // R2-H1: Luôn lưu Checkpoint đầu đêm cho MỌI đêm kể cả Đêm 5 (bảo toàn bùa mua ở Cửa hàng 4->5 nếu thoát giữa thoại đầu Đ5)
            GameManager.Instance.SaveCurrentNightCheckpoint();

            // Cập nhật âm thanh, HUD và hình ảnh Chiếc Đò Giấy trên bàn
            if (_currentNightConfig.bgmClip != null) AudioManager.Instance?.PlayBgm(_currentNightConfig.bgmClip);
            if (_currentNightConfig.ambienceClip != null) AudioManager.Instance?.PlayAmbience(_currentNightConfig.ambienceClip, _currentNightConfig.rainIntensity);

            hudController?.RefreshAll();
            hudController?.SetNightHeader(_currentNightConfig.nightNumber, _currentNightConfig.lunarDateLabel, _currentNightConfig.nightTitle);

            if (StoryFlagManager.Instance != null)
            {
                customerStageUI?.SetDelayHideBoatForScapegoat(false);
                customerStageUI?.UpdateFerryBoatDisplay(
                    StoryFlagManager.Instance.HasCraftedOffering,
                    StoryFlagManager.Instance.LiberatedFerrySpiritsCount,
                    StoryFlagManager.Instance.TotalFerrySpirits,
                    StoryFlagManager.Instance.DidScapegoatRitual);
            }

            // Chạy đoạn thoại mở đầu đêm (kèm biến thể dẫn chuyện theo cờ nếu có) rồi chuyển sang chế tạo Đò (Đêm 5) hoặc gọi Khách #1
            List<DialogueLineData> introLines = BuildNightIntroDialogues(_currentNightConfig);
            dialogueUI.ShowDialogues(introLines, () => OnNightIntroFinished(shouldCraftBoatAfterIntro));
        }

        private void OnNightIntroFinished(bool shouldCraftBoatAfterIntro)
        {
            if (shouldCraftBoatAfterIntro &&
                StoryFlagManager.Instance != null &&
                StoryFlagManager.Instance.CanCraftLiberationBoat() &&
                !StoryFlagManager.Instance.HasCraftedOffering)
            {
                StoryFlagManager.Instance.SetHasCraftedOffering(true);
                AudioManager.Instance?.PlaySfx("boat_craft");

                if (customerStageUI != null)
                {
                    customerStageUI.ShowInspectPopup(
                        "CHẾ TẠO THÀNH CÔNG: CHIẾC ĐÒ SIÊU THOÁT",
                        "Tôi đã gắn thêm Đèn Hoa Đăng, Thẻ Đò và điểm nét mực son lên mạn Chiếc Đò Giấy Không Người để hoàn thành Chiếc Đò Siêu Thoát đặt trang trọng trên góc bàn.\n\n" +
                        "<b>Lưu ý Đêm Rằm:</b> Hãy dùng <b>Bùa Kính Chiếu</b>, <b>Bùa Ép Khai</b> hoặc <b>Bùa Tro Gạo</b> để vạch trần các Oán linh Bến Cũ, sau đó chọn <b>Mời Lên Đò Siêu Thoát</b> đưa họ qua sông.",
                        StartNextCustomer,
                        liberationRecipeIllustration);
                    return;
                }
            }

            StartNextCustomer();
        }

        private void PlayNightStartFadeIn(float duration)
        {
            if (sceneFadeOverlay == null || !gameObject.activeInHierarchy) return;

            if (_sceneFadeCoroutine != null) StopCoroutine(_sceneFadeCoroutine);
            _sceneFadeCoroutine = StartCoroutine(SceneFadeInRoutine(Mathf.Max(0.05f, duration)));
        }

        private IEnumerator SceneFadeInRoutine(float duration)
        {
            sceneFadeOverlay.raycastTarget = false;
            sceneFadeOverlay.gameObject.SetActive(true);
            sceneFadeOverlay.color = new Color(0f, 0f, 0f, 1f);

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float a = 1f - Mathf.Clamp01(elapsed / duration);
                sceneFadeOverlay.color = new Color(0f, 0f, 0f, a);
                yield return null;
            }

            sceneFadeOverlay.color = new Color(0f, 0f, 0f, 0f);
            sceneFadeOverlay.gameObject.SetActive(false);
            _sceneFadeCoroutine = null;
        }

        /// <summary>
        /// Ghép hội thoại mở đầu đêm với các đoạn dẫn chuyện điều kiện theo cờ cốt truyện (vd: Đêm 5).
        /// </summary>
        private static List<DialogueLineData> BuildNightIntroDialogues(NightConfigSO config)
        {
            var lines = new List<DialogueLineData>();
            if (config == null) return lines;

            if (config.nightIntroDialogues != null)
            {
                lines.AddRange(config.nightIntroDialogues);
            }

            if (StoryFlagManager.Instance != null)
            {
                if (StoryFlagManager.Instance.CanCraftLiberationBoat() &&
                    config.craftedBoatIntroDialogues != null &&
                    config.craftedBoatIntroDialogues.Count > 0)
                {
                    bool hasDiary = StoryFlagManager.Instance.HasDiaryPage;
                    foreach (DialogueLineData line in config.craftedBoatIntroDialogues)
                    {
                        if (line == null) continue;
                        if (!hasDiary && !string.IsNullOrEmpty(line.text))
                        {
                            // Chốt 1A: Nếu bỏ lỡ Trang Nhật Ký ở Đêm 3, lược bỏ cụm nhắc trang nhật ký để không mâu thuẫn lời kể
                            string adjustedText = line.text.Replace("trang nhật ký ông nội, ", string.Empty);
                            lines.Add(new DialogueLineData
                            {
                                dialogueId = line.dialogueId,
                                speakerName = line.speakerName,
                                text = adjustedText,
                                useRevealedPortrait = line.useRevealedPortrait
                            });
                        }
                        else
                        {
                            lines.Add(line);
                        }
                    }
                }
                else if (StoryFlagManager.Instance.DidScapegoatRitual &&
                         config.scapegoatRitualIntroDialogues != null &&
                         config.scapegoatRitualIntroDialogues.Count > 0)
                {
                    lines.AddRange(config.scapegoatRitualIntroDialogues);
                }
            }

            return lines;
        }

        private void StartNextCustomer()
        {
            if (_currentNightConfig == null) return;

            if (_currentCustomerIndex >= _currentNightConfig.customers.Count)
            {
                FinishCurrentNight();
                return;
            }

            GameManager.Instance.SetGameState(GameState.Encounter);

            CustomerDataSO nextCustomer = _currentNightConfig.customers[_currentCustomerIndex];
            encounterController.StartEncounter(nextCustomer, OnCustomerEncounterFinished);
        }

        private void OnCustomerEncounterFinished(bool wasCorrect, int huongHoaGained)
        {
            if (wasCorrect) _correctCountThisNight++;
            _huongHoaEarnedThisNight += huongHoaGained;

            _currentCustomerIndex++;
            StartNextCustomer();
        }

        private void FinishCurrentNight()
        {
            GameManager.Instance.SetGameState(GameState.InterNightShop);

            nightSummaryUI?.Show(
                _currentNightConfig,
                _correctCountThisNight,
                _currentNightConfig.customers.Count,
                _huongHoaEarnedThisNight,
                ProceedAfterNightSummary);
        }

        private void ProceedAfterNightSummary()
        {
            if (_currentNightConfig.nightNumber >= 5)
            {
                GameManager.Instance.AdvanceToNextNight();
                return;
            }

            if (_currentNightConfig.hasInterNightShop && interNightShopUI != null)
            {
                interNightShopUI.Show(_currentNightConfig, ProceedToNextNightAfterShop);
                return;
            }

            ProceedToNextNightAfterShop();
        }

        private void ProceedToNextNightAfterShop()
        {
            // Kiểm tra xem đã có cấu hình cho đêm kế tiếp chưa (phục vụ kiểm thử bản Prototype Đêm 1)
            NightConfigSO nextConfig = GameManager.Instance.Database.GetNightConfig(_currentNightConfig.nightNumber + 1);
            if (nextConfig == null)
            {
                GameEvents.RaiseNotificationToast("Đã hoàn tất Đêm 1 & chế tạo bùa! Quay lại Đêm 1 (giữ nguyên bùa vừa chế tạo) để thử tiếp.");
                StartNight(1);
                return;
            }

            GameManager.Instance.AdvanceToNextNight();
            StartNight(GameManager.Instance.CurrentNight);
        }
    }
}
