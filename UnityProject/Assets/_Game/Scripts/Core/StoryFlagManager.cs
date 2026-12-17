using System.Collections.Generic;
using UnityEngine;
using NgaBaHoaVang.Data;

namespace NgaBaHoaVang.Core
{
    /// <summary>
    /// Quản lý tập trung toàn bộ cờ cốt truyện (Story Flags) và ma trận đánh giá 5 Kết thúc theo GDD.
    /// </summary>
    public class StoryFlagManager : MonoBehaviour
    {
        public static StoryFlagManager Instance { get; private set; }

        [Header("Cờ cốt truyện chính (GDD Mục 3 & 6.2)")]
        [SerializeField] private bool hasDiaryPage;
        [SerializeField] private bool didScapegoatRitual;
        [SerializeField] private bool hasEvidence;
        [SerializeField] private bool hasCraftedOffering;
        [SerializeField] private int liberatedFerrySpiritsCount;
        [SerializeField] private int totalFerrySpirits = 3;

        private readonly HashSet<string> _unlockedLedgerIds = new HashSet<string>();

        public bool HasDiaryPage => hasDiaryPage;
        public bool DidScapegoatRitual => didScapegoatRitual;
        public bool HasEvidence => hasEvidence;
        public bool HasCraftedOffering => hasCraftedOffering;
        public int LiberatedFerrySpiritsCount => liberatedFerrySpiritsCount;
        public int TotalFerrySpirits => totalFerrySpirits;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        /// <summary>
        /// Đặt lại toàn bộ cờ khi bắt đầu lượt chơi mới (New Game).
        /// </summary>
        public void ResetAllFlags(int totalNight5FerrySpirits = 3)
        {
            hasDiaryPage = false;
            didScapegoatRitual = false;
            hasEvidence = false;
            hasCraftedOffering = false;
            liberatedFerrySpiritsCount = 0;
            totalFerrySpirits = Mathf.Max(1, totalNight5FerrySpirits);
            _unlockedLedgerIds.Clear();
            GameEvents.RaiseStoryFlagsChanged();
        }

        public void SetHasDiaryPage(bool value)
        {
            if (hasDiaryPage == value) return;
            hasDiaryPage = value;
            GameEvents.RaiseStoryFlagsChanged();
        }

        public void SetDidScapegoatRitual(bool value)
        {
            if (didScapegoatRitual == value) return;
            didScapegoatRitual = value;
            GameEvents.RaiseStoryFlagsChanged();
        }

        public void SetHasEvidence(bool value)
        {
            if (hasEvidence == value) return;
            hasEvidence = value;
            GameEvents.RaiseStoryFlagsChanged();
        }

        public void SetHasCraftedOffering(bool value)
        {
            if (hasCraftedOffering == value) return;
            hasCraftedOffering = value;
            GameEvents.RaiseStoryFlagsChanged();
        }

        public void SetTotalFerrySpirits(int total)
        {
            totalFerrySpirits = Mathf.Max(1, total);
        }

        /// <summary>
        /// Tăng số Oán linh Bến Cũ đã được siêu thoát thành công ở Đêm 5.
        /// </summary>
        public void IncrementLiberatedFerrySpirits()
        {
            liberatedFerrySpiritsCount = Mathf.Min(liberatedFerrySpiritsCount + 1, totalFerrySpirits);
            GameEvents.RaiseStoryFlagsChanged();
        }

        /// <summary>
        /// Mở khóa một mục ghi chép trong Sổ Hóa Vàng.
        /// </summary>
        public bool UnlockLedgerEntry(string entryId)
        {
            if (string.IsNullOrEmpty(entryId)) return false;
            if (_unlockedLedgerIds.Add(entryId))
            {
                GameEvents.RaiseLedgerEntryUnlocked(entryId);
                return true;
            }
            return false;
        }

        public bool IsLedgerEntryUnlocked(string entryId)
        {
            return !string.IsNullOrEmpty(entryId) && _unlockedLedgerIds.Contains(entryId);
        }

        /// <summary>
        /// Kiểm tra điều kiện chế tạo Chiếc Đò Siêu Thoát vào đầu Đêm 5.
        /// </summary>
        public bool CanCraftLiberationBoat()
        {
            return hasEvidence && !didScapegoatRitual;
        }

        /// <summary>
        /// Đánh giá kết thúc theo đúng Ending Matrix trong GDD Mục 3.
        /// </summary>
        public EndingType EvaluateEnding(int currentDuongKhi, bool finishedNight5)
        {
            // Bad Ending 1: Dương khí về 0 tại bất kỳ đêm nào
            if (currentDuongKhi <= 0)
            {
                return EndingType.DoKhongNguoi;
            }

            if (!finishedNight5)
            {
                return EndingType.None;
            }

            // Bad Ending 2: Đồng ý làm lễ thế mạng Đêm 4 và sống sót tới hết Đêm 5
            if (didScapegoatRitual)
            {
                return EndingType.KeTheMang;
            }

            // True Ending: Đủ chứng cứ, đã chế tạo Đò Siêu Thoát và siêu thoát 100% Oán linh Đêm 5
            if (hasEvidence && hasCraftedOffering && liberatedFerrySpiritsCount >= totalFerrySpirits)
            {
                return EndingType.ChuyenDoBinhYen;
            }

            // Normal Ending 2: Có chứng cứ & Đò Siêu Thoát nhưng bỏ sót ít nhất 1 Oán linh Đêm 5
            if (hasEvidence && hasCraftedOffering && liberatedFerrySpiritsCount < totalFerrySpirits)
            {
                return EndingType.CongLyChuaDu;
            }

            // Normal Ending 1: Sống sót Đêm 5, không làm lễ thế mạng, không có Đò Siêu Thoát
            return EndingType.VongLapChuaTron;
        }

        /// <summary>
        /// Xuất trạng thái cờ thành đối tượng tuần tự hóa để lưu vào RunSave.json / Checkpoint.
        /// </summary>
        public RunSaveData.StoryFlagSnapshot ExportSnapshot()
        {
            return new RunSaveData.StoryFlagSnapshot
            {
                hasDiaryPage = hasDiaryPage,
                didScapegoatRitual = didScapegoatRitual,
                hasEvidence = hasEvidence,
                hasCraftedOffering = hasCraftedOffering,
                liberatedFerrySpiritsCount = liberatedFerrySpiritsCount,
                totalFerrySpirits = totalFerrySpirits,
                unlockedLedgerIds = new List<string>(_unlockedLedgerIds)
            };
        }

        /// <summary>
        /// Nạp lại toàn bộ cờ từ file Save hoặc Night Checkpoint.
        /// </summary>
        public void ImportSnapshot(RunSaveData.StoryFlagSnapshot snapshot)
        {
            if (snapshot == null)
            {
                ResetAllFlags();
                return;
            }

            hasDiaryPage = snapshot.hasDiaryPage;
            didScapegoatRitual = snapshot.didScapegoatRitual;
            hasEvidence = snapshot.hasEvidence;
            hasCraftedOffering = snapshot.hasCraftedOffering;
            liberatedFerrySpiritsCount = snapshot.liberatedFerrySpiritsCount;
            totalFerrySpirits = Mathf.Max(1, snapshot.totalFerrySpirits);

            _unlockedLedgerIds.Clear();
            if (snapshot.unlockedLedgerIds != null)
            {
                foreach (string id in snapshot.unlockedLedgerIds)
                {
                    if (!string.IsNullOrEmpty(id))
                    {
                        _unlockedLedgerIds.Add(id);
                    }
                }
            }

            GameEvents.RaiseStoryFlagsChanged();
        }
    }
}
