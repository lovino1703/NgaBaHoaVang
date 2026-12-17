using System;
using UnityEngine;

namespace NgaBaHoaVang.Data
{
    /// <summary>
    /// Một trang (slide) trình chiếu trong EndingScene.
    /// </summary>
    [Serializable]
    public class EndingSlideData
    {
        public Sprite cgSprite;

        [TextArea(3, 6)]
        public string narrationText;
    }
}
