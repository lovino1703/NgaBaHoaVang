using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NgaBaHoaVang.Core;
using NgaBaHoaVang.Data;

namespace NgaBaHoaVang.UI
{
    /// <summary>
    /// Bảng tổng kết cuối đêm (sau khi tiếp hết khách trong đêm).
    /// Bước 3 sẽ tích hợp thêm Cửa hàng Hương hỏa mua bùa ngay tại giao đoạn giữa hai đêm.
    /// </summary>
    public class NightSummaryUI : MonoBehaviour
    {
        [Header("Thành phần UI")]
        [SerializeField] private GameObject rootPanel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text statsBodyText;
        [SerializeField] private Button nextNightButton;
        [SerializeField] private TMP_Text nextNightButtonLabel;

        private Action _onProceed;

        private void Awake()
        {
            if (nextNightButton != null)
            {
                nextNightButton.onClick.AddListener(OnProceedClicked);
            }

            Hide();
        }

        public void Show(NightConfigSO night, int correctCount, int totalCustomers, int earnedHuongHoa, Action onProceed)
        {
            _onProceed = onProceed;
            if (rootPanel != null) rootPanel.SetActive(true);

            if (titleText != null)
            {
                titleText.text = $"KẾT THÚC ĐÊM {night.nightNumber} ({night.lunarDateLabel})";
            }

            if (statsBodyText != null && GameManager.Instance != null)
            {
                statsBodyText.text =
                    $"• Khách xử lý chính xác: <b>{correctCount}/{totalCustomers}</b>\n" +
                    $"• Hương Hỏa thu được trong đêm: <b>+{earnedHuongHoa}</b>\n" +
                    $"• Tổng Hương Hỏa hiện có: <b>{GameManager.Instance.HuongHoa}</b>\n" +
                    $"• Dương Khí còn lại: <b>{GameManager.Instance.DuongKhi}/{GameManager.MaxDuongKhi}</b>";
            }

            if (nextNightButtonLabel != null)
            {
                if (night.nightNumber >= 5)
                {
                    nextNightButtonLabel.text = "Đón Bình Minh 16/7 >>";
                }
                else if (night.hasInterNightShop)
                {
                    nextNightButtonLabel.text = "Chế Tạo Bùa Cho Đêm Sau >>";
                }
                else
                {
                    nextNightButtonLabel.text = $"Sang Đêm {night.nightNumber + 1} >>";
                }
            }
        }

        public void Hide()
        {
            if (rootPanel != null) rootPanel.SetActive(false);
        }

        private void OnProceedClicked()
        {
            AudioManager.Instance?.PlaySfx("ui_click");
            Action callback = _onProceed;
            _onProceed = null;
            Hide();
            callback?.Invoke();
        }
    }
}
