using System.Collections.Generic;
using UnityEngine;

namespace NgaBaHoaVang.Data
{
    /// <summary>
    /// Cấu hình trọn vẹn cho 1 đêm (Đêm 1 -> Đêm 5, từ 11/7 đến 15/7 âm lịch).
    /// </summary>
    [CreateAssetMenu(fileName = "NightConfig_", menuName = "NgaBaHoaVang/Night Config")]
    public class NightConfigSO : ScriptableObject
    {
        [Header("Thông tin Đêm")]
        [Range(1, 5)]
        public int nightNumber = 1;
        public string lunarDateLabel = "11/7 Âm lịch";
        public string nightTitle = "Mở Cửa Tiệm";

        [TextArea(2, 4)]
        public string nightObjectiveHint;

        [Header("Mở đầu đêm & Danh sách khách")]
        public List<DialogueLineData> nightIntroDialogues = new List<DialogueLineData>();
        [Tooltip("Lời dẫn đầu đêm bổ sung khi HasCraftedOffering == true (vd: Đêm 5 sau khi cải biến Chiếc Đò Siêu Thoát).")]
        public List<DialogueLineData> craftedBoatIntroDialogues = new List<DialogueLineData>();
        [Tooltip("Lời dẫn đầu đêm bổ sung khi DidScapegoatRitual == true (vd: Đêm 5 mang dấu ấn lễ thế mạng Đêm 4).")]
        public List<DialogueLineData> scapegoatRitualIntroDialogues = new List<DialogueLineData>();
        public List<CustomerDataSO> customers = new List<CustomerDataSO>();

        [Header("Không khí, Ánh sáng URP 2D & Thời tiết")]
        public Color ambientLightColor = new Color(0.24f, 0.29f, 0.30f, 1f);
        [Range(0.1f, 1.5f)]
        public float ambientLightIntensity = 0.55f;
        [Range(0.5f, 2.5f)]
        public float oilLampIntensity = 1.25f;
        [Range(0f, 1f)]
        public float rainIntensity = 0.25f;

        [Header("Âm thanh của Đêm")]
        public AudioClip bgmClip;
        public AudioClip ambienceClip;

        [Header("Cửa hàng Hương Hỏa cuối đêm & Sổ Hóa Vàng")]
        [Tooltip("True nếu cuối đêm này có mở cửa hàng bổ sung bùa (Đêm 5 không cần mở cửa hàng).")]
        public bool hasInterNightShop = true;
        public List<TalismanDataSO> shopTalismans = new List<TalismanDataSO>();
        public List<LedgerEntrySO> autoUnlockLedgerEntries = new List<LedgerEntrySO>();
    }
}
