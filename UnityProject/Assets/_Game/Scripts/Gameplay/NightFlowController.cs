using System.Collections.Generic;
using UnityEngine;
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

        private NightConfigSO _currentNightConfig;
        private int _currentCustomerIndex;
        private int _correctCountThisNight;
        private int _huongHoaEarnedThisNight;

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
            StoryFlagManager.Instance.ResetAllFlags(3);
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
            GameManager.Instance.SaveCurrentNightCheckpoint();
            GameEvents.RaiseNightStarted(_currentNightConfig.nightNumber);

            // Mở khóa các ghi chép Sổ Hóa Vàng mặc định của đêm này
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

            // Chuẩn bị đầu Đêm 5: Chế tạo Chiếc Đò Siêu Thoát nếu đủ manh mối & công thức Đêm 4
            if (_currentNightConfig.nightNumber == 5 && StoryFlagManager.Instance != null)
            {
                if (StoryFlagManager.Instance.CanCraftLiberationBoat())
                {
                    StoryFlagManager.Instance.SetHasCraftedOffering(true);
                    GameEvents.RaiseNotificationToast("An đã hoàn thành Chiếc Đò Siêu Thoát đặt trang trọng trên góc bàn!");
                }
            }

            // Cập nhật âm thanh, HUD và hình ảnh Chiếc Đò Giấy trên bàn
            if (_currentNightConfig.bgmClip != null) AudioManager.Instance?.PlayBgm(_currentNightConfig.bgmClip);
            if (_currentNightConfig.ambienceClip != null) AudioManager.Instance?.PlayAmbience(_currentNightConfig.ambienceClip, _currentNightConfig.rainIntensity);

            hudController?.RefreshAll();
            hudController?.SetNightHeader(_currentNightConfig.nightNumber, _currentNightConfig.lunarDateLabel, _currentNightConfig.nightTitle);

            if (StoryFlagManager.Instance != null)
            {
                customerStageUI?.UpdateFerryBoatDisplay(
                    StoryFlagManager.Instance.HasCraftedOffering,
                    StoryFlagManager.Instance.LiberatedFerrySpiritsCount,
                    StoryFlagManager.Instance.TotalFerrySpirits);
            }

            // Chạy đoạn thoại mở đầu đêm rồi gọi vị khách đầu tiên
            dialogueUI.ShowDialogues(_currentNightConfig.nightIntroDialogues, StartNextCustomer);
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
