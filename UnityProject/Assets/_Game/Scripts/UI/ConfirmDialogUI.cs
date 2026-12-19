using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using NgaBaHoaVang.Core;

namespace NgaBaHoaVang.UI
{
    /// <summary>
    /// Hộp thoại xác nhận dùng chung cho GameplayScene (nút Menu giữa đêm) và MainMenuScene (Chơi Mới / Chọn Đêm).
    /// </summary>
    public class ConfirmDialogUI : MonoBehaviour
    {
        [Header("Thành phần UI")]
        [SerializeField] private GameObject rootPanel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private Button confirmButton;
        [SerializeField] private TMP_Text confirmButtonLabel;
        [SerializeField] private Button cancelButton;
        [SerializeField] private TMP_Text cancelButtonLabel;

        private Action _onConfirm;
        private bool _isShowing;

        public bool IsOpen => rootPanel != null && rootPanel.activeSelf;

        private void Awake()
        {
            DisableButtonNavigation(confirmButton);
            DisableButtonNavigation(cancelButton);

            if (confirmButton != null) confirmButton.onClick.AddListener(OnConfirmClicked);
            if (cancelButton != null) cancelButton.onClick.AddListener(OnCancelClicked);

            if (!_isShowing)
            {
                Hide();
            }
        }

        /// <summary>
        /// Mở hộp thoại xác nhận với tiêu đề, nội dung và hành động khi người chơi đồng ý.
        /// </summary>
        public void Show(
            string title,
            string message,
            Action onConfirm,
            string confirmLabel = "Xác Nhận",
            string cancelLabel = "Hủy")
        {
            _onConfirm = onConfirm;
            _isShowing = true;

            if (titleText != null) titleText.text = title;
            if (messageText != null) messageText.text = message;
            if (confirmButtonLabel != null) confirmButtonLabel.text = confirmLabel;
            if (cancelButtonLabel != null) cancelButtonLabel.text = cancelLabel;

            if (rootPanel != null) rootPanel.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(null);
        }

        public void Hide()
        {
            _isShowing = false;
            _onConfirm = null;
            if (rootPanel != null) rootPanel.SetActive(false);
        }

        private void OnConfirmClicked()
        {
            EventSystem.current?.SetSelectedGameObject(null);
            AudioManager.Instance?.PlaySfx("ui_click");
            Action callback = _onConfirm;
            Hide();
            callback?.Invoke();
        }

        private void OnCancelClicked()
        {
            EventSystem.current?.SetSelectedGameObject(null);
            AudioManager.Instance?.PlaySfx("ui_click", 0.75f);
            Hide();
        }

        private static void DisableButtonNavigation(Button button)
        {
            if (button == null) return;
            Navigation nav = button.navigation;
            nav.mode = Navigation.Mode.None;
            button.navigation = nav;
        }
    }
}
