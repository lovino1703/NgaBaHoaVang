using System;
using UnityEngine;

namespace NgaBaHoaVang.Data
{
    /// <summary>
    /// Vùng chi tiết bị che mờ trên người hoặc vật phẩm của khách, có thể soi bằng Bùa Kính Chiếu.
    /// </summary>
    [Serializable]
    public class HiddenClueData
    {
        public string clueId;
        public string clueTitle;

        [TextArea(2, 4)]
        public string clueDescription;

        [Tooltip("True nếu dấu vết nằm trên vật phẩm đặt trên bàn; False nếu nằm trên chân dung khách.")]
        public bool isOnCounterItem;

        [Tooltip("Vị trí tương đối (0..1) của điểm ẩn trên ảnh khách hoặc vật phẩm.")]
        public Vector2 normalizedPosition = new Vector2(0.5f, 0.5f);

        [Tooltip("Bán kính vùng phát hiện khi đưa kính chiếu tới gần.")]
        [Range(0.05f, 0.4f)]
        public float normalizedRadius = 0.16f;
    }
}
