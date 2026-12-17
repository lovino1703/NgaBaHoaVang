using System;
using System.Collections.Generic;
using NgaBaHoaVang.Data;

namespace NgaBaHoaVang.Core
{
    /// <summary>
    /// Dữ liệu lưu trữ vĩnh viễn xuyên suốt các lượt chơi (lưu vào MetaSave.json).
    /// Phục vụ Ending Gallery 5/5, mở khóa Chọn Đêm và Tua nhanh thoại đã đọc.
    /// </summary>
    [Serializable]
    public class MetaSaveData
    {
        public bool nightSelectUnlocked;
        public List<EndingType> unlockedEndings = new List<EndingType>();
        public List<string> seenDialogueIds = new List<string>();

        // Cài đặt âm thanh & hiển thị
        public float bgmVolume = 0.7f;
        public float ambienceVolume = 0.65f;
        public float sfxVolume = 0.85f;
        public bool isFullscreen = true;
    }
}
