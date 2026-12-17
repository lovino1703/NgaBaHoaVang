using System.Collections.Generic;
using UnityEngine;

namespace NgaBaHoaVang.Data
{
    /// <summary>
    /// Dữ liệu đầy đủ của 1 trong 5 kết thúc (Ending Gallery + CG Slideshow).
    /// </summary>
    [CreateAssetMenu(fileName = "Ending_", menuName = "NgaBaHoaVang/Ending Data")]
    public class EndingDataSO : ScriptableObject
    {
        public EndingType endingType;
        public string endingTitle;
        public string categoryLabel; // Vd: "Bad Ending 1", "True Ending"

        [TextArea(2, 4)]
        [Tooltip("Gợi ý mơ hồ hiển thị trong Ending Gallery khi người chơi chưa mở khóa.")]
        public string lockedGalleryHint;

        [TextArea(2, 4)]
        [Tooltip("Tóm tắt ngắn hiển thị trong Ending Gallery sau khi đã mở khóa.")]
        public string unlockedSummary;

        public Sprite galleryThumbnail;
        public AudioClip endingBgm;
        public List<EndingSlideData> slides = new List<EndingSlideData>();
    }
}
