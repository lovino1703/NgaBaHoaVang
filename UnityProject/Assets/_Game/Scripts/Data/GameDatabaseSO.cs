using System.Collections.Generic;
using UnityEngine;

namespace NgaBaHoaVang.Data
{
    /// <summary>
    /// Kho dữ liệu tổng hợp toàn bộ ScriptableObject của game để GameManager tra cứu không cần hardcode path.
    /// </summary>
    [CreateAssetMenu(fileName = "GameDatabase", menuName = "NgaBaHoaVang/Game Database")]
    public class GameDatabaseSO : ScriptableObject
    {
        public List<NightConfigSO> nights = new List<NightConfigSO>();
        public List<TalismanDataSO> talismans = new List<TalismanDataSO>();
        public List<OfferingDataSO> offerings = new List<OfferingDataSO>();
        public List<LedgerEntrySO> ledgerEntries = new List<LedgerEntrySO>();
        public List<EndingDataSO> endings = new List<EndingDataSO>();

        /// <summary>
        /// Tìm cấu hình của đêm theo số đêm (1-5).
        /// </summary>
        public NightConfigSO GetNightConfig(int nightNumber)
        {
            foreach (var night in nights)
            {
                if (night != null && night.nightNumber == nightNumber)
                {
                    return night;
                }
            }
            return null;
        }

        /// <summary>
        /// Tìm dữ liệu lá bùa theo enum TalismanType.
        /// </summary>
        public TalismanDataSO GetTalisman(TalismanType type)
        {
            foreach (var t in talismans)
            {
                if (t != null && t.talismanType == type)
                {
                    return t;
                }
            }
            return null;
        }

        /// <summary>
        /// Tìm dữ liệu món lễ theo ID.
        /// </summary>
        public OfferingDataSO GetOffering(string offeringId)
        {
            foreach (var o in offerings)
            {
                if (o != null && o.offeringId == offeringId)
                {
                    return o;
                }
            }
            return null;
        }

        /// <summary>
        /// Tìm ghi chép Sổ Hóa Vàng theo ID.
        /// </summary>
        public LedgerEntrySO GetLedgerEntry(string entryId)
        {
            foreach (var entry in ledgerEntries)
            {
                if (entry != null && entry.entryId == entryId)
                {
                    return entry;
                }
            }
            return null;
        }

        /// <summary>
        /// Tìm dữ liệu kết thúc theo EndingType.
        /// </summary>
        public EndingDataSO GetEnding(EndingType endingType)
        {
            foreach (var ending in endings)
            {
                if (ending != null && ending.endingType == endingType)
                {
                    return ending;
                }
            }
            return null;
        }
    }
}
