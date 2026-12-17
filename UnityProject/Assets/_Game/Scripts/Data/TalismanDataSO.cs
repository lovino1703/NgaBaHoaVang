using UnityEngine;

namespace NgaBaHoaVang.Data
{
    /// <summary>
    /// Dữ liệu của 1 trong 6 lá bùa (Nhóm Soi, Nhóm Ép khai, Nhóm Phòng thủ).
    /// </summary>
    [CreateAssetMenu(fileName = "Talisman_", menuName = "NgaBaHoaVang/Talisman Data")]
    public class TalismanDataSO : ScriptableObject
    {
        [Header("Định danh")]
        public TalismanType talismanType;
        public TalismanCategory category;
        public string displayName;

        [TextArea(2, 4)]
        public string shortDescription;

        [TextArea(2, 4)]
        public string tacticalNote;

        [Header("Kinh tế & Mở khóa")]
        [Tooltip("Đêm mở khóa lá bùa (1-5).")]
        [Range(1, 5)]
        public int unlockNight = 1;

        [Tooltip("Giá Hương hỏa để chế tạo/mua tại cửa hàng cuối đêm.")]
        public int huongHoaCost = 20;

        [Tooltip("Số lượng tối đa có thể mua trong 1 lần mở cửa hàng giữa đêm (0 nếu không bán).")]
        public int maxStockPerNight = 2;

        [Tooltip("True nếu chỉ dùng ở Cửa hàng giữa đêm (ví dụ Bùa Tịnh Quán), không dùng trực tiếp lên khách.")]
        public bool isInterNightOnly;

        [Header("Hình ảnh & Hiệu ứng")]
        public Sprite icon;
        public Color burnGlowColor = new Color(0.85f, 0.22f, 0.14f, 1f);
    }
}
