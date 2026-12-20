using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NgaBaHoaVang.Core;
using NgaBaHoaVang.Data;

namespace NgaBaHoaVang.UI
{
    /// <summary>
    /// Bảng chốt quyết định với khách hàng: Giao món lễ, Từ chối/Tiễn khách, Trấn yểm,
    /// Siêu thoát (Đêm 5) và lựa chọn giao Chiếc Đò Không Người (chỉ xuất hiện Đêm 4 với thủ phạm khi chưa vạch trần).
    /// </summary>
    public class DecisionPanelUI : MonoBehaviour
    {
        [Header("Khung hành động chính")]
        [SerializeField] private GameObject rootPanel;
        [SerializeField] private TMP_Text observationNoteText;
        [SerializeField] private Button serveOfferingButton;
        [SerializeField] private Button refuseButton;
        [SerializeField] private Button exorciseButton;
        [SerializeField] private Button liberateButton;
        [SerializeField] private Button scapegoatRitualButton;

        [Header("Bảng chọn món lễ vàng mã (khi bấm Giao lễ)")]
        [SerializeField] private GameObject offeringPickerPanel;
        [SerializeField] private Transform offeringListContainer;
        [SerializeField] private Button offeringButtonPrefab;
        [SerializeField] private Button closeOfferingPickerButton;

        private CustomerDataSO _currentCustomer;
        private bool _currentIsExposed;
        private Action<DecisionAction, OfferingDataSO> _onDecisionSelected;
        private readonly List<GameObject> _spawnedOfferingButtons = new List<GameObject>();

        private void Awake()
        {
            if (serveOfferingButton != null) serveOfferingButton.onClick.AddListener(OpenOfferingPicker);
            if (refuseButton != null) refuseButton.onClick.AddListener(() => SelectDecision(DecisionAction.Refuse, null));
            if (exorciseButton != null) exorciseButton.onClick.AddListener(() => SelectDecision(DecisionAction.Exorcise, null));
            if (liberateButton != null) liberateButton.onClick.AddListener(() => SelectDecision(DecisionAction.Liberate, null));
            if (scapegoatRitualButton != null) scapegoatRitualButton.onClick.AddListener(() => SelectDecision(DecisionAction.AcceptScapegoatRitual, null));
            if (closeOfferingPickerButton != null) closeOfferingPickerButton.onClick.AddListener(CloseOfferingPicker);

            Hide();
        }

        public void ShowForCustomer(
            CustomerDataSO customer,
            bool isExposed,
            bool canLiberate,
            Action<DecisionAction, OfferingDataSO> onDecisionSelected)
        {
            _onDecisionSelected = onDecisionSelected;
            if (rootPanel != null) rootPanel.SetActive(true);
            CloseOfferingPicker();
            RefreshOptions(customer, isExposed, canLiberate);
        }

        /// <summary>
        /// Cập nhật động các nút quyết định.
        /// Riêng Thủ phạm Đêm 4 khi chưa vạch trần: có thể chọn Giao Chiếc Đò Không Người (trong Giao Món Lễ hoặc nút làm lễ);
        /// khi đã vạch trần bằng Bùa Ép Khai sẽ loại bỏ hoàn toàn lựa chọn giao đò làm lễ thế mạng.
        /// </summary>
        public void RefreshOptions(CustomerDataSO customer, bool isExposed, bool canLiberate)
        {
            _currentCustomer = customer;
            _currentIsExposed = isExposed;

            if (customer == null) return;

            if (observationNoteText != null)
            {
                observationNoteText.text = string.IsNullOrEmpty(customer.appearanceNote)
                    ? "Quan sát kỹ lời nói, vật phẩm và tra cứu Sổ Hóa Vàng trước khi quyết định."
                    : $"Quan sát: {customer.appearanceNote}";
            }

            // Đêm 4 Thủ phạm: chỉ hiện lựa chọn Đồng ý làm lễ nếu CHƯA bị vạch trần bằng Bùa Ép Khai
            bool showScapegoat = customer.isNight4Culprit && !isExposed;
            if (scapegoatRitualButton != null) scapegoatRitualButton.gameObject.SetActive(showScapegoat);

            // Đêm 5 Oán linh Bến Cũ: hiện nút Siêu thoát khi đã vạch trần và có Đò Siêu Thoát
            bool showLiberate = customer.isNight5FerrySpirit && canLiberate;
            if (liberateButton != null) liberateButton.gameObject.SetActive(showLiberate);

            // Ngay khi vạch trần Thủ phạm Đêm 4 bằng Bùa Ép Khai -> đóng bảng chọn lễ và ẩn hoàn toàn lựa chọn giao đò / giao lễ
            bool hideStandardServe = customer.isNight4Culprit && isExposed;
            if (hideStandardServe)
            {
                CloseOfferingPicker();
            }

            if (serveOfferingButton != null) serveOfferingButton.gameObject.SetActive(!hideStandardServe);
            if (exorciseButton != null) exorciseButton.gameObject.SetActive(!showScapegoat);
        }

        public void Hide()
        {
            CloseOfferingPicker();
            if (rootPanel != null) rootPanel.SetActive(false);
        }

        private void OpenOfferingPicker()
        {
            if (offeringPickerPanel == null || GameManager.Instance == null || GameManager.Instance.Database == null)
            {
                return;
            }

            AudioManager.Instance?.PlaySfx("ui_click");
            foreach (var obj in _spawnedOfferingButtons)
            {
                if (obj != null) Destroy(obj);
            }
            _spawnedOfferingButtons.Clear();

            // Chiếc Đò Không Người CHỈ được phép xuất hiện trong danh sách giao khi gặp Thủ phạm Đêm 4 lúc CHƯA bị vạch trần
            bool allowUnmannedBoatOption =
                _currentCustomer != null &&
                _currentCustomer.isNight4Culprit &&
                !_currentIsExposed;

            foreach (var offering in GameManager.Instance.Database.offerings)
            {
                if (offering == null || offering.isLiberationBoat) continue;
                if (offering.isUnmannedBoat && !allowUnmannedBoatOption) continue;
                if (offeringButtonPrefab == null || offeringListContainer == null) continue;

                Button btn = Instantiate(offeringButtonPrefab, offeringListContainer);
                btn.gameObject.SetActive(true);

                TMP_Text label = btn.GetComponentInChildren<TMP_Text>();
                if (label != null)
                {
                    label.text = offering.displayName;
                }

                Transform iconTf = btn.transform.Find("IconImage");
                Image iconImg = iconTf != null ? iconTf.GetComponent<Image>() : null;
                if (iconImg != null)
                {
                    bool hasIcon = offering.icon != null;
                    iconImg.gameObject.SetActive(hasIcon);
                    if (hasIcon)
                    {
                        iconImg.sprite = offering.icon;
                        iconImg.color = Color.white;
                        iconImg.preserveAspect = true;
                    }
                }

                OfferingDataSO captured = offering;
                btn.onClick.AddListener(() =>
                {
                    if (captured.isUnmannedBoat && allowUnmannedBoatOption)
                    {
                        SelectDecision(DecisionAction.AcceptScapegoatRitual, captured);
                    }
                    else
                    {
                        SelectDecision(DecisionAction.ServeOffering, captured);
                    }
                });
                _spawnedOfferingButtons.Add(btn.gameObject);
            }

            offeringPickerPanel.SetActive(true);
        }

        private void CloseOfferingPicker()
        {
            if (offeringPickerPanel != null) offeringPickerPanel.SetActive(false);
        }

        private void SelectDecision(DecisionAction action, OfferingDataSO offering)
        {
            AudioManager.Instance?.PlaySfx("ui_click");
            CloseOfferingPicker();
            Action<DecisionAction, OfferingDataSO> callback = _onDecisionSelected;
            _onDecisionSelected = null;
            Hide();
            callback?.Invoke(action, offering);
        }
    }
}
