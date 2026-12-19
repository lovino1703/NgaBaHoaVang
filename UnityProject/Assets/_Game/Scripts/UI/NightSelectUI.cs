using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NgaBaHoaVang.Core;
using NgaBaHoaVang.Data;

namespace NgaBaHoaVang.UI
{
    /// <summary>
    /// Popup Chọn Đêm (Đêm 1 -> Đêm 5) trong MainMenuScene, mở khóa sau khi người chơi đạt ít nhất 1 Ending.
    /// Nạp Checkpoint đầu mỗi đêm từ RunSave.json để chơi lại nhánh khác mà không cần đi từ Đêm 1.
    /// </summary>
    public class NightSelectUI : MonoBehaviour
    {
        [Header("Khung chính")]
        [SerializeField] private GameObject rootPanel;
        [SerializeField] private Transform nightListContainer;
        [SerializeField] private GameObject nightRowTemplate;
        [SerializeField] private TMP_Text hintText;
        [SerializeField] private Button closeButton;
        [SerializeField] private ConfirmDialogUI confirmDialogUI;

        private readonly List<GameObject> _spawnedRows = new List<GameObject>();
        private bool _isShowing;

        private void Awake()
        {
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(Hide);
            }

            if (!_isShowing)
            {
                Hide();
            }
        }

        /// <summary>
        /// Hiển thị danh sách 5 đêm kèm trạng thái Checkpoint đã lưu.
        /// </summary>
        public void Show()
        {
            _isShowing = true;
            if (rootPanel != null) rootPanel.SetActive(true);
            RebuildNightList();
        }

        public void Hide()
        {
            _isShowing = false;
            if (rootPanel != null) rootPanel.SetActive(false);
        }

        private void RebuildNightList()
        {
            ClearRows();
            if (nightListContainer == null || nightRowTemplate == null) return;

            nightRowTemplate.SetActive(false);
            GameDatabaseSO db = GameManager.Instance != null ? GameManager.Instance.Database : null;

            for (int nightNumber = 1; nightNumber <= 5; nightNumber++)
            {
                NightConfigSO config = db != null ? db.GetNightConfig(nightNumber) : null;
                RunSaveData.NightCheckpointSnapshot checkpoint = SaveSystem.GetNightCheckpoint(nightNumber);

                GameObject rowObj = Instantiate(nightRowTemplate, nightListContainer);
                rowObj.name = $"NightRow_{nightNumber}";
                rowObj.SetActive(true);
                _spawnedRows.Add(rowObj);

                TMP_Text titleText = FindChildText(rowObj.transform, "NightTitleText");
                TMP_Text statusText = FindChildText(rowObj.transform, "CheckpointStatusText");
                Button playBtn = FindChildButton(rowObj.transform, "PlayNightButton");
                TMP_Text playLabel = playBtn != null ? playBtn.GetComponentInChildren<TMP_Text>(true) : null;

                if (titleText != null)
                {
                    titleText.text = config != null
                        ? $"ĐÊM {nightNumber} ({config.lunarDateLabel}) • {config.nightTitle}"
                        : $"ĐÊM {nightNumber} ({GetDefaultLunarLabel(nightNumber)})";
                }

                bool hasConfig = config != null;
                bool hasCheckpoint = checkpoint != null;
                bool canPlay = hasConfig && hasCheckpoint;

                if (statusText != null)
                {
                    if (!hasConfig)
                    {
                        statusText.text = "<color=#A89984>Dữ liệu đêm này chưa được nạp.</color>";
                    }
                    else if (!hasCheckpoint)
                    {
                        statusText.text = "<color=#A89984>Chưa có Checkpoint (cần chơi tới đầu đêm này).</color>";
                    }
                    else
                    {
                        statusText.text = $"Checkpoint sẵn sàng • Dương Khí: <b>{checkpoint.duongKhi}/{GameManager.MaxDuongKhi}</b> • Hương Hỏa: <b>{checkpoint.huongHoa}</b>";
                    }
                }

                if (playBtn != null)
                {
                    playBtn.interactable = canPlay;
                    int capturedNight = nightNumber;
                    playBtn.onClick.AddListener(() => OnSelectNightClicked(capturedNight));
                }

                if (playLabel != null)
                {
                    if (!hasConfig)
                    {
                        playLabel.text = "Chưa Có";
                    }
                    else if (!hasCheckpoint)
                    {
                        playLabel.text = "Chưa Mở";
                    }
                    else
                    {
                        playLabel.text = "Chơi";
                    }
                }
            }

            if (hintText != null)
            {
                hintText.text = "Checkpoint được tự động lưu vào đầu mỗi đêm khi bạn bước sang đêm mới.";
            }
        }

        private void OnSelectNightClicked(int nightNumber)
        {
            AudioManager.Instance?.PlaySfx("ui_click");
            if (SaveSystem.HasActiveRun() && confirmDialogUI != null)
            {
                confirmDialogUI.Show(
                    $"Chơi Lại Từ Đêm {nightNumber}?",
                    $"Bạn đang có một lượt chơi dang dở. Nạp Checkpoint đầu Đêm {nightNumber} sẽ thay thế lượt Tiếp Tục hiện tại. Bạn muốn tiếp tục?",
                    () =>
                    {
                        if (GameManager.Instance != null && GameManager.Instance.StartFromNightCheckpoint(nightNumber))
                        {
                            Hide();
                        }
                    },
                    "Bắt Đầu",
                    "Hủy");
                return;
            }

            if (GameManager.Instance != null && GameManager.Instance.StartFromNightCheckpoint(nightNumber))
            {
                Hide();
            }
        }

        private void ClearRows()
        {
            foreach (GameObject obj in _spawnedRows)
            {
                if (obj != null) Destroy(obj);
            }
            _spawnedRows.Clear();
        }

        private static string GetDefaultLunarLabel(int nightNumber)
        {
            return nightNumber switch
            {
                1 => "11/7 Âm lịch",
                2 => "12/7 Âm lịch",
                3 => "13/7 Âm lịch",
                4 => "14/7 Âm lịch",
                5 => "15/7 Âm lịch",
                _ => string.Empty
            };
        }

        private static TMP_Text FindChildText(Transform root, string childName)
        {
            Transform child = root.Find(childName);
            return child != null ? child.GetComponent<TMP_Text>() : null;
        }

        private static Button FindChildButton(Transform root, string childName)
        {
            Transform child = root.Find(childName);
            return child != null ? child.GetComponent<Button>() : null;
        }
    }
}
