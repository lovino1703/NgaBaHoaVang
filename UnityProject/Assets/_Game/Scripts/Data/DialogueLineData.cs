using System;
using UnityEngine;

namespace NgaBaHoaVang.Data
{
    /// <summary>
    /// Một dòng hội thoại đơn lẻ, có mã dialogueId riêng để phục vụ tính năng Tua nhanh thoại đã đọc.
    /// Hỗ trợ Rich Text của TextMeshPro để tô màu đỏ son / vàng nhạt các từ khóa quan trọng.
    /// </summary>
    [Serializable]
    public class DialogueLineData
    {
        [Tooltip("ID duy nhất lưu vào MetaSave.json để đánh dấu đoạn thoại đã đọc.")]
        public string dialogueId;

        [Tooltip("Tên người nói hiển thị trên hộp thoại (để trống nếu là lời dẫn chuyện).")]
        public string speakerName;

        [TextArea(2, 5)]
        [Tooltip("Nội dung thoại. Có thể dùng thẻ <color=#B83227>từ khóa</color> để nhấn mạnh manh mối.")]
        public string text;

        [Tooltip("Bật nếu dòng thoại này yêu cầu chuyển sang chân dung lộ nguyên hình/biểu cảm thật.")]
        public bool useRevealedPortrait;

        [Tooltip("Tên SFX tùy chọn phát khi hiện dòng thoại (vd: knock, gasp, cry).")]
        public string sfxCueName;
    }
}
