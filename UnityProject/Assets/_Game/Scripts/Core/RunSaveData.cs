using System;
using System.Collections.Generic;
using NgaBaHoaVang.Data;

namespace NgaBaHoaVang.Core
{
    /// <summary>
    /// Dữ liệu lượt chơi hiện tại và danh sách Checkpoint đầu mỗi đêm (lưu vào RunSave.json).
    /// </summary>
    [Serializable]
    public class RunSaveData
    {
        public bool hasActiveRun;
        public int currentNight = 1;
        public int duongKhi = 4;
        public int huongHoa = 0;
        public bool isHoThanArmed;
        public List<TalismanCountEntry> talismanCounts = new List<TalismanCountEntry>();
        public StoryFlagSnapshot storyFlags = new StoryFlagSnapshot();

        // Lưu tồn kho lượt chế tạo bùa đã roll giữa hai đêm để tránh thoát ra Menu vào lại roll mới
        public int shopRollNight = -1;
        public List<TalismanCountEntry> rolledInterNightStock = new List<TalismanCountEntry>();

        // Danh sách Checkpoint lưu tự động vào đầu mỗi đêm (1..5) để phục vụ tính năng Chọn Đêm
        public List<NightCheckpointSnapshot> nightCheckpoints = new List<NightCheckpointSnapshot>();

        [Serializable]
        public class TalismanCountEntry
        {
            public TalismanType talismanType;
            public int count;
        }

        [Serializable]
        public class StoryFlagSnapshot
        {
            public bool hasDiaryPage;
            public bool didScapegoatRitual;
            public bool hasEvidence;
            public bool hasCraftedOffering;
            public int liberatedFerrySpiritsCount;
            public int totalFerrySpirits = 4;
            public List<string> unlockedLedgerIds = new List<string>();

            public StoryFlagSnapshot Clone()
            {
                return new StoryFlagSnapshot
                {
                    hasDiaryPage = hasDiaryPage,
                    didScapegoatRitual = didScapegoatRitual,
                    hasEvidence = hasEvidence,
                    hasCraftedOffering = hasCraftedOffering,
                    liberatedFerrySpiritsCount = liberatedFerrySpiritsCount,
                    totalFerrySpirits = totalFerrySpirits,
                    unlockedLedgerIds = unlockedLedgerIds != null
                        ? new List<string>(unlockedLedgerIds)
                        : new List<string>()
                };
            }
        }

        [Serializable]
        public class NightCheckpointSnapshot
        {
            public int nightNumber;
            public int duongKhi;
            public int huongHoa;
            public bool isHoThanArmed;
            public List<TalismanCountEntry> talismanCounts = new List<TalismanCountEntry>();
            public StoryFlagSnapshot storyFlags = new StoryFlagSnapshot();
        }
    }
}
