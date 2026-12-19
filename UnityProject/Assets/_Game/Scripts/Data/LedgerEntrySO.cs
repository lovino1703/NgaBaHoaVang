using UnityEngine;

namespace NgaBaHoaVang.Data
{
    /// <summary>
    /// Một mục ghi chép / quy tắc hiển thị bên trong cuốn Sổ Hóa Vàng.
    /// </summary>
    [CreateAssetMenu(fileName = "Ledger_", menuName = "NgaBaHoaVang/Ledger Entry")]
    public class LedgerEntrySO : ScriptableObject
    {
        public string entryId;
        public LedgerTabType tabType;
        public string title;

        [TextArea(4, 10)]
        public string content;

        [TextArea(2, 6)]
        [Tooltip("Nội dung bổ sung chỉ hiển thị trong Sổ Hóa Vàng khi người chơi đã dùng Bùa Ép Khai lên vị khách mở khóa mục này.")]
        public string epKhaiBonusContent;

        [Tooltip("Đêm tự động mở khóa ghi chép này (nếu không phải ghi chép thưởng từ khách).")]
        [Range(1, 5)]
        public int unlockNight = 1;

        [Tooltip("True nếu có sẵn từ đầu Đêm 1; False nếu mở khóa qua cốt truyện/đêm sau.")]
        public bool unlockedByDefault = true;

        public Sprite illustration;
    }
}
