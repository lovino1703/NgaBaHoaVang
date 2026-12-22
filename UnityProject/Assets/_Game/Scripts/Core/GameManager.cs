using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using NgaBaHoaVang.Data;

namespace NgaBaHoaVang.Core
{
    /// <summary>
    /// Bộ điều phối trung tâm của game (Singleton tồn tại xuyên suốt 3 Scene).
    /// Quản lý tài nguyên người chơi (Dương khí, Hương hỏa, Túi bùa), lưu Checkpoint và chuyển Scene.
    /// </summary>
    [RequireComponent(typeof(StoryFlagManager))]
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public const string MainMenuSceneName = "MainMenuScene";
        public const string GameplaySceneName = "GameplayScene";
        public const string EndingSceneName = "EndingScene";
        public const int MaxDuongKhi = 4;

        [Header("Cơ sở dữ liệu tổng hợp")]
        [SerializeField] private GameDatabaseSO database;

        [Header("Trạng thái lượt chơi hiện tại (Read-Only khi chạy)")]
        [SerializeField] private GameState currentState = GameState.MainMenu;
        [SerializeField] private int currentNight = 1;
        [SerializeField] private int duongKhi = MaxDuongKhi;
        [SerializeField] private int huongHoa = 0;
        [SerializeField] private bool isHoThanArmed = false;
        [SerializeField] private EndingType pendingEnding = EndingType.None;

        private readonly Dictionary<TalismanType, int> _talismanInventory = new Dictionary<TalismanType, int>();
        private RunSaveData _activeRunData;

        public GameDatabaseSO Database => database;
        public GameState CurrentState => currentState;
        public int CurrentNight => currentNight;
        public int DuongKhi => duongKhi;
        public int HuongHoa => huongHoa;
        public bool IsHoThanArmed => isHoThanArmed;
        public EndingType PendingEnding => pendingEnding;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeEmptyInventory();
            _activeRunData = SaveSystem.LoadRun();

            // Áp dụng cấu hình toàn màn hình từ MetaSave trên bản Build
            if (!Application.isEditor)
            {
                Screen.fullScreen = SaveSystem.LoadMeta().isFullscreen;
            }
        }

        private void InitializeEmptyInventory()
        {
            _talismanInventory.Clear();
            foreach (TalismanType type in System.Enum.GetValues(typeof(TalismanType)))
            {
                _talismanInventory[type] = 0;
            }
        }

        public void SetGameState(GameState newState)
        {
            currentState = newState;
        }

        // ============================================================
        // KHỞI TẠO LƯỢT CHƠI / TIẾP TỤC / CHỌN ĐÊM
        // ============================================================

        /// <summary>
        /// Bắt đầu lượt chơi mới từ Đêm 1 với 4/4 Dương khí và bộ bùa khởi đầu của ông nội để lại.
        /// </summary>
        public void StartNewGame()
        {
            currentNight = 1;
            duongKhi = MaxDuongKhi;
            huongHoa = 15;
            isHoThanArmed = false;
            pendingEnding = EndingType.None;

            InitializeEmptyInventory();
            // Bộ bùa khởi đầu Đêm 1 theo GDD: mở khóa ngay nhóm Soi và nhóm Ép khai
            _talismanInventory[TalismanType.KinhChieu] = 2;
            _talismanInventory[TalismanType.SoiBong] = 2;
            _talismanInventory[TalismanType.EpKhai] = 1;

            int totalFerrySpirits = CountNight5FerrySpirits();
            StoryFlagManager.Instance.ResetAllFlags(totalFerrySpirits);
            UnlockDefaultLedgerEntries();

            // Giữ lại các Night Checkpoints cũ nếu người chơi đã mở khóa Chọn Đêm trước đó
            RunSaveData existingRun = SaveSystem.LoadRun();
            _activeRunData = BuildCurrentRunSaveData(existingRun?.nightCheckpoints);
            _activeRunData.hasActiveRun = true;
            SaveSystem.SaveRun(_activeRunData);

            currentState = GameState.NightIntro;
            SceneManager.LoadScene(GameplaySceneName);
        }

        /// <summary>
        /// Tiếp tục lượt chơi đang dang dở trong RunSave.json.
        /// </summary>
        public void ContinueGame()
        {
            RunSaveData run = SaveSystem.LoadRun();
            if (run == null || !run.hasActiveRun)
            {
                StartNewGame();
                return;
            }

            ApplyRunSaveData(run);
            currentState = GameState.NightIntro;
            SceneManager.LoadScene(GameplaySceneName);
        }

        /// <summary>
        /// Chơi lại từ một đêm bất kỳ (Đêm 1-5) sử dụng Checkpoint đã lưu vào đầu đêm đó.
        /// </summary>
        public bool StartFromNightCheckpoint(int nightNumber)
        {
            RunSaveData.NightCheckpointSnapshot checkpoint = SaveSystem.GetNightCheckpoint(nightNumber);
            if (checkpoint == null)
            {
                Debug.LogWarning($"[GameManager] Chưa có Checkpoint cho Đêm {nightNumber}.");
                return false;
            }

            currentNight = checkpoint.nightNumber;
            duongKhi = Mathf.Clamp(checkpoint.duongKhi, 1, MaxDuongKhi);
            huongHoa = Mathf.Max(0, checkpoint.huongHoa);
            isHoThanArmed = checkpoint.isHoThanArmed;
            pendingEnding = EndingType.None;

            InitializeEmptyInventory();
            foreach (var entry in checkpoint.talismanCounts)
            {
                _talismanInventory[entry.talismanType] = Mathf.Max(0, entry.count);
            }

            StoryFlagManager.Instance.ImportSnapshot(checkpoint.storyFlags);

            RunSaveData existingRun = SaveSystem.LoadRun();
            _activeRunData = BuildCurrentRunSaveData(existingRun?.nightCheckpoints);
            _activeRunData.hasActiveRun = true;
            SaveSystem.SaveRun(_activeRunData);

            currentState = GameState.NightIntro;
            SceneManager.LoadScene(GameplaySceneName);
            return true;
        }

        /// <summary>
        /// Tự động lưu Checkpoint vào đầu mỗi đêm (gọi bởi NightFlowController khi đêm bắt đầu).
        /// </summary>
        public void SaveCurrentNightCheckpoint()
        {
            RunSaveData existingRun = SaveSystem.LoadRun();
            _activeRunData = BuildCurrentRunSaveData(existingRun?.nightCheckpoints);
            _activeRunData.hasActiveRun = true;

            // Giữ lại kết quả roll Shop của chính đêm này nếu người chơi thoát ra rồi Tiếp Tục lại cùng đêm (chống save-scum Shop)
            if (existingRun != null && existingRun.shopRollNight == currentNight && existingRun.rolledInterNightStock != null)
            {
                _activeRunData.shopRollNight = existingRun.shopRollNight;
                _activeRunData.rolledInterNightStock = new List<RunSaveData.TalismanCountEntry>(existingRun.rolledInterNightStock);
            }

            var checkpoint = new RunSaveData.NightCheckpointSnapshot
            {
                nightNumber = currentNight,
                duongKhi = duongKhi,
                huongHoa = huongHoa,
                isHoThanArmed = isHoThanArmed,
                talismanCounts = ExportInventoryList(),
                storyFlags = StoryFlagManager.Instance.ExportSnapshot()
            };

            SaveSystem.SaveNightCheckpoint(_activeRunData, checkpoint);
        }

        // ============================================================
        // QUẢN LÝ TÀI NGUYÊN (DƯƠNG KHÍ, HƯƠNG HỎA, BÙA)
        // ============================================================

        /// <summary>
        /// Thay đổi Dương khí. Nếu giảm Dương khí khi đang đặt Bùa Hộ Thân dưới quầy, bùa sẽ tự cháy chặn sát thương.
        /// Nếu Dương khí về 0, lập tức kích hoạt Bad Ending 1 (Đò Không Người).
        /// </summary>
        public bool ModifyDuongKhi(int delta)
        {
            if (delta < 0 && isHoThanArmed)
            {
                isHoThanArmed = false;
                GameEvents.RaiseHoThanArmedChanged(false);
                GameEvents.RaiseHoThanTriggered();
                GameEvents.RaiseNotificationToast("Bùa Hộ Thân dưới quầy tự bốc cháy, chặn đứng luồng âm khí!");
                AudioManager.Instance?.PlaySfx("talisman_burn");
                return false;
            }

            int previous = duongKhi;
            duongKhi = Mathf.Clamp(duongKhi + delta, 0, MaxDuongKhi);

            if (duongKhi != previous)
            {
                if (delta < 0 && duongKhi < previous)
                {
                    AudioManager.Instance?.PlaySfx("duongkhi_loss");
                }
                GameEvents.RaiseDuongKhiChanged(duongKhi, MaxDuongKhi);
            }

            if (duongKhi <= 0)
            {
                TriggerEnding(EndingType.DoKhongNguoi);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Cộng hoặc trừ Hương hỏa (tiền tệ chế tạo bùa).
        /// </summary>
        public void ModifyHuongHoa(int delta)
        {
            huongHoa = Mathf.Max(0, huongHoa + delta);
            GameEvents.RaiseHuongHoaChanged(huongHoa);
        }

        public int GetTalismanCount(TalismanType type)
        {
            return _talismanInventory.TryGetValue(type, out int count) ? count : 0;
        }

        public void AddTalisman(TalismanType type, int amount = 1)
        {
            if (amount <= 0) return;
            _talismanInventory[type] = GetTalismanCount(type) + amount;
            GameEvents.RaiseTalismanCountChanged(type, _talismanInventory[type]);
        }

        /// <summary>
        /// Tiêu hao 1 lá bùa từ khay bùa; trả về false nếu đã hết.
        /// </summary>
        public bool ConsumeTalisman(TalismanType type)
        {
            int current = GetTalismanCount(type);
            if (current <= 0) return false;

            _talismanInventory[type] = current - 1;
            GameEvents.RaiseTalismanCountChanged(type, _talismanInventory[type]);
            return true;
        }

        /// <summary>
        /// Đặt Bùa Hộ Thân xuống dưới quầy để phòng thủ tự động.
        /// </summary>
        public bool ArmHoThanShield()
        {
            if (isHoThanArmed) return false;
            if (!ConsumeTalisman(TalismanType.HoThan)) return false;

            isHoThanArmed = true;
            GameEvents.RaiseHoThanArmedChanged(true);
            GameEvents.RaiseNotificationToast("Đã dán Bùa Hộ Thân dưới mặt quầy.");
            return true;
        }

        /// <summary>
        /// Chuyển sang đêm tiếp theo (1->2->3->4->5).
        /// </summary>
        public void AdvanceToNextNight()
        {
            SaveSystem.FlushMetaIfDirty();

            if (currentNight >= 5)
            {
                EndingType ending = StoryFlagManager.Instance.EvaluateEnding(duongKhi, true);
                TriggerEnding(ending);
                return;
            }

            currentNight++;
        }

        /// <summary>
        /// Kích hoạt một trong 5 kết thúc, mở khóa trong MetaSave và chuyển sang EndingScene.
        /// </summary>
        public void TriggerEnding(EndingType endingType)
        {
            pendingEnding = endingType;
            currentState = GameState.Ending;

            // Lưu mở khóa kết thúc & mở Chọn Đêm
            SaveSystem.UnlockEnding(endingType);
            SaveSystem.FlushMetaIfDirty();

            // Kết thúc lượt chơi hiện tại (vẫn giữ lại Night Checkpoints trong RunSave.json)
            RunSaveData run = SaveSystem.LoadRun();
            run.hasActiveRun = false;
            SaveSystem.SaveRun(run);

            GameEvents.RaiseEndingTriggered(endingType);
            LoadSceneSafely(EndingSceneName, $"Đã kích hoạt kết thúc: {endingType} (EndingScene sẽ dựng ở Bước 5).");
        }

        /// <summary>
        /// Xem lại một kết thúc đã mở khóa từ Bộ Sưu Tập Kết Thúc mà không làm mất lượt chơi đang dở (Continue).
        /// </summary>
        public void PreviewEndingFromGallery(EndingType endingType)
        {
            if (endingType == EndingType.None) return;

            pendingEnding = endingType;
            currentState = GameState.Ending;
            LoadSceneSafely(EndingSceneName, $"Chưa tìm thấy {EndingSceneName} trong Build Settings.");
        }

        public void ReturnToMainMenu()
        {
            SaveSystem.FlushMetaIfDirty();
            currentState = GameState.MainMenu;
            LoadSceneSafely(MainMenuSceneName, "MainMenuScene sẽ được dựng ở Bước 5.");
        }

        private void LoadSceneSafely(string sceneName, string fallbackToast)
        {
            if (Application.CanStreamedLevelBeLoaded(sceneName))
            {
                SceneManager.LoadScene(sceneName);
            }
            else
            {
                Debug.Log($"[GameManager] Scene '{sceneName}' chưa có trong Build Settings. {fallbackToast}");
                GameEvents.RaiseNotificationToast(fallbackToast);
            }
        }

        // ============================================================
        // HÀM HỖ TRỢ NỘI BỘ
        // ============================================================

        private void UnlockDefaultLedgerEntries()
        {
            if (database == null) return;
            foreach (var entry in database.ledgerEntries)
            {
                if (entry != null && entry.unlockedByDefault)
                {
                    StoryFlagManager.Instance.UnlockLedgerEntry(entry.entryId);
                }
            }
        }

        private int CountNight5FerrySpirits()
        {
            if (database == null) return 4;
            NightConfigSO night5 = database.GetNightConfig(5);
            if (night5 == null) return 4;

            int count = 0;
            foreach (var c in night5.customers)
            {
                if (c != null && c.isNight5FerrySpirit) count++;
            }
            return count > 0 ? count : 4;
        }

        private void ApplyRunSaveData(RunSaveData data)
        {
            currentNight = Mathf.Clamp(data.currentNight, 1, 5);
            duongKhi = Mathf.Clamp(data.duongKhi, 1, MaxDuongKhi);
            huongHoa = Mathf.Max(0, data.huongHoa);
            isHoThanArmed = data.isHoThanArmed;
            pendingEnding = EndingType.None;

            InitializeEmptyInventory();
            if (data.talismanCounts != null)
            {
                foreach (var entry in data.talismanCounts)
                {
                    _talismanInventory[entry.talismanType] = Mathf.Max(0, entry.count);
                }
            }

            StoryFlagManager.Instance.ImportSnapshot(data.storyFlags);
            _activeRunData = data;
        }

        private RunSaveData BuildCurrentRunSaveData(List<RunSaveData.NightCheckpointSnapshot> preservedCheckpoints)
        {
            return new RunSaveData
            {
                hasActiveRun = true,
                currentNight = currentNight,
                duongKhi = duongKhi,
                huongHoa = huongHoa,
                isHoThanArmed = isHoThanArmed,
                talismanCounts = ExportInventoryList(),
                storyFlags = StoryFlagManager.Instance.ExportSnapshot(),
                nightCheckpoints = preservedCheckpoints != null
                    ? new List<RunSaveData.NightCheckpointSnapshot>(preservedCheckpoints)
                    : new List<RunSaveData.NightCheckpointSnapshot>()
            };
        }

        private List<RunSaveData.TalismanCountEntry> ExportInventoryList()
        {
            var list = new List<RunSaveData.TalismanCountEntry>();
            foreach (var kv in _talismanInventory)
            {
                list.Add(new RunSaveData.TalismanCountEntry
                {
                    talismanType = kv.Key,
                    count = kv.Value
                });
            }
            return list;
        }
    }
}
