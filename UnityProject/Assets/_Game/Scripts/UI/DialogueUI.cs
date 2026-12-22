using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using NgaBaHoaVang.Core;
using NgaBaHoaVang.Data;

namespace NgaBaHoaVang.UI
{
    /// <summary>
    /// Quản lý hộp thoại cạnh dưới màn hình: hiệu ứng gõ chữ, highlight từ khóa Rich Text
    /// và nút Tua nhanh thoại đã đọc (dựa trên MetaSave.json).
    /// </summary>
    public class DialogueUI : MonoBehaviour
    {
        [Header("Thành phần UI")]
        [SerializeField] private GameObject rootPanel;
        [SerializeField] private TMP_Text speakerNameText;
        [SerializeField] private GameObject speakerBadgeObject;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private TMP_Text continuePromptText;
        [SerializeField] private Button advanceButton;
        [SerializeField] private Button skipSeenButton;
        [SerializeField] private TMP_Text skipSeenButtonLabel;

        [Header("Cấu hình gõ chữ")]
        [SerializeField] private float charsPerSecond = 45f;

        [Header("Chặn Space/Enter xuyên qua Popup đang mở (R2-M2)")]
        [SerializeField] private LedgerUI ledgerUI;
        [SerializeField] private ConfirmDialogUI confirmDialogUI;
        [SerializeField] private CustomerStageUI customerStageUI;
        [SerializeField] private SettingsUI settingsUI;

        private List<DialogueLineData> _currentLines;
        private int _currentIndex;
        private Action _onComplete;
        private Action<DialogueLineData> _onLineShown;
        private Coroutine _typingCoroutine;
        private bool _isTyping;
        private bool _isActive;

        public bool IsPlaying => _isActive;

        private void Awake()
        {
            DisableButtonNavigation(advanceButton);
            DisableButtonNavigation(skipSeenButton);

            if (advanceButton != null)
            {
                advanceButton.onClick.AddListener(OnAdvanceClicked);
            }

            if (skipSeenButton != null)
            {
                skipSeenButton.onClick.AddListener(OnSkipSeenClicked);
            }

            Hide();
        }

        private void Update()
        {
            if (!_isActive) return;
            if (IsBlockedByModalOverlay()) return;

            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
            {
                OnAdvanceClicked();
            }
        }

        private bool IsBlockedByModalOverlay()
        {
            if (ledgerUI == null) ledgerUI = FindObjectOfType<LedgerUI>(true);
            if (confirmDialogUI == null) confirmDialogUI = FindObjectOfType<ConfirmDialogUI>(true);
            if (customerStageUI == null) customerStageUI = FindObjectOfType<CustomerStageUI>(true);
            if (settingsUI == null) settingsUI = FindObjectOfType<SettingsUI>(true);

            return (ledgerUI != null && ledgerUI.IsOpen) ||
                   (confirmDialogUI != null && confirmDialogUI.IsOpen) ||
                   (customerStageUI != null && customerStageUI.IsInspectPopupOpen) ||
                   (settingsUI != null && settingsUI.IsOpen);
        }

        /// <summary>
        /// Bắt đầu trình chiếu một danh sách lời thoại.
        /// </summary>
        public void ShowDialogues(
            List<DialogueLineData> lines,
            Action onComplete,
            Action<DialogueLineData> onLineShown = null)
        {
            if (lines == null || lines.Count == 0)
            {
                onComplete?.Invoke();
                return;
            }

            _currentLines = lines;
            _currentIndex = 0;
            _onComplete = onComplete;
            _onLineShown = onLineShown;
            _isActive = true;

            if (rootPanel != null) rootPanel.SetActive(true);
            DisplayCurrentLine();
        }

        public void Hide()
        {
            if (_typingCoroutine != null)
            {
                StopCoroutine(_typingCoroutine);
                _typingCoroutine = null;
            }

            _isTyping = false;
            _isActive = false;
            if (rootPanel != null) rootPanel.SetActive(false);
        }

        private void DisplayCurrentLine()
        {
            if (_currentLines == null || _currentIndex >= _currentLines.Count)
            {
                FinishAllDialogues();
                return;
            }

            DialogueLineData line = _currentLines[_currentIndex];
            _onLineShown?.Invoke(line);

            if (!string.IsNullOrEmpty(line.sfxCueName))
            {
                AudioManager.Instance?.PlaySfx(line.sfxCueName);
            }

            bool hasSpeaker = !string.IsNullOrEmpty(line.speakerName);
            if (speakerBadgeObject != null) speakerBadgeObject.SetActive(hasSpeaker);
            if (speakerNameText != null) speakerNameText.text = hasSpeaker ? line.speakerName : string.Empty;

            // Kiểm tra đoạn thoại đã đọc trước đây chưa để bật nút Tua nhanh
            bool alreadySeen = SaveSystem.HasSeenDialogue(line.dialogueId);
            if (skipSeenButton != null)
            {
                skipSeenButton.gameObject.SetActive(alreadySeen);
                if (skipSeenButtonLabel != null)
                {
                    skipSeenButtonLabel.text = "Tua nhanh (Đã đọc) >>";
                }
            }

            if (_typingCoroutine != null) StopCoroutine(_typingCoroutine);
            _typingCoroutine = StartCoroutine(TypeLineRoutine(line));
        }

        private IEnumerator TypeLineRoutine(DialogueLineData line)
        {
            _isTyping = true;
            if (continuePromptText != null) continuePromptText.gameObject.SetActive(false);

            bodyText.text = line.text;
            bodyText.ForceMeshUpdate();
            int totalVisibleCharacters = bodyText.textInfo.characterCount;
            bodyText.maxVisibleCharacters = 0;

            float elapsed = 0f;
            while (bodyText.maxVisibleCharacters < totalVisibleCharacters)
            {
                elapsed += Time.deltaTime * charsPerSecond;
                bodyText.maxVisibleCharacters = Mathf.Clamp(Mathf.FloorToInt(elapsed), 0, totalVisibleCharacters);
                yield return null;
            }

            bodyText.maxVisibleCharacters = totalVisibleCharacters;
            _isTyping = false;
            _typingCoroutine = null;

            SaveSystem.MarkDialogueSeen(line.dialogueId);
            if (continuePromptText != null) continuePromptText.gameObject.SetActive(true);
        }

        private void OnAdvanceClicked()
        {
            EventSystem.current?.SetSelectedGameObject(null);
            if (!_isActive || _currentLines == null) return;

            if (_isTyping)
            {
                // Hoàn tất gõ ngay dòng hiện tại
                if (_typingCoroutine != null)
                {
                    StopCoroutine(_typingCoroutine);
                    _typingCoroutine = null;
                }

                bodyText.ForceMeshUpdate();
                bodyText.maxVisibleCharacters = bodyText.textInfo.characterCount;
                _isTyping = false;

                if (_currentIndex < _currentLines.Count)
                {
                    SaveSystem.MarkDialogueSeen(_currentLines[_currentIndex].dialogueId);
                }

                if (continuePromptText != null) continuePromptText.gameObject.SetActive(true);
                return;
            }

            AudioManager.Instance?.PlaySfx("ui_click", 0.6f);
            _currentIndex++;
            DisplayCurrentLine();
        }

        /// <summary>
        /// Tua nhanh qua toàn bộ các dòng thoại đã từng đọc liên tiếp cho tới dòng mới hoặc hết hội thoại.
        /// </summary>
        private void OnSkipSeenClicked()
        {
            EventSystem.current?.SetSelectedGameObject(null);
            if (!_isActive || _currentLines == null) return;

            if (_typingCoroutine != null)
            {
                StopCoroutine(_typingCoroutine);
                _typingCoroutine = null;
                _isTyping = false;
            }

            while (_currentIndex < _currentLines.Count && SaveSystem.HasSeenDialogue(_currentLines[_currentIndex].dialogueId))
            {
                _onLineShown?.Invoke(_currentLines[_currentIndex]);
                _currentIndex++;
            }

            if (_currentIndex >= _currentLines.Count)
            {
                FinishAllDialogues();
            }
            else
            {
                DisplayCurrentLine();
            }
        }

        private void FinishAllDialogues()
        {
            SaveSystem.FlushMetaIfDirty();
            Action callback = _onComplete;
            _onComplete = null;
            _onLineShown = null;
            Hide();
            callback?.Invoke();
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
