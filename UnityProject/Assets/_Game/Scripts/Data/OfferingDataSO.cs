using UnityEngine;

namespace NgaBaHoaVang.Data
{
    /// <summary>
    /// Dữ liệu một món lễ vàng mã trong tiệm để giao cho khách (Tiền vàng, Quần áo giấy, Đò Giấy...).
    /// </summary>
    [CreateAssetMenu(fileName = "Offering_", menuName = "NgaBaHoaVang/Offering Data")]
    public class OfferingDataSO : ScriptableObject
    {
        [Header("Thông tin cơ bản")]
        public string offeringId;
        public string displayName;

        [TextArea(2, 4)]
        public string description;

        public Sprite icon;

        [Header("Cờ vật phẩm đặc biệt")]
        [Tooltip("Đánh dấu đây là Chiếc Đò Giấy Không Người - vật cấm giao sau nửa đêm.")]
        public bool isUnmannedBoat;

        [Tooltip("Đánh dấu đây là Chiếc Đò Siêu Thoát được chế tạo ở đầu Đêm 5.")]
        public bool isLiberationBoat;
    }
}
