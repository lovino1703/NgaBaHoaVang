using System;
using System.Collections.Generic;
using UnityEngine;
using NgaBaHoaVang.Core;
using NgaBaHoaVang.Data;
using NgaBaHoaVang.UI;

namespace NgaBaHoaVang.Gameplay
{
    /// <summary>
    /// Điều khiển vòng lặp trọn vẹn của 1 lượt khách (Encounter Loop theo GDD Mục 4.1):
    /// Đón khách -> Hội thoại mở đầu -> Quan sát / Tra Sổ / Dùng Bùa / Xem lại lời thoại -> Chốt quyết định -> Kết quả.
    /// </summary>
    public class EncounterController : MonoBehaviour
    {
        public enum EncounterPhase
        {
            Idle,
            IntroDialogue,
            InspectAndDecide,
            TalismanReactionDialogue,
            OutcomeDialogue,
            Finished
        }

        [Header("Liên kết UI")]
        [SerializeField] private CustomerStageUI customerStageUI;
        [SerializeField] private DialogueUI dialogueUI;
        [SerializeField] private DecisionPanelUI decisionPanelUI;

        public CustomerDataSO CurrentCustomer { get; private set; }
        public EncounterPhase CurrentPhase { get; private set; } = EncounterPhase.Idle;
        public bool UsedAnyTalisman { get; private set; }
        public bool IsExposed { get; private set; }
        public bool HasUsedSoiBong { get; private set; }

        /// <summary>
        /// Sự kiện phát ra mỗi khi lượt khách đổi pha (giúp TalismanController & TalismanTrayUI đồng bộ không cần polling).
        /// </summary>
        public event Action<EncounterPhase, CustomerDataSO> OnPhaseChanged;

        private Action<bool, int> _onEncounterCompleted;
        private readonly List<DialogueLineData> _heardLinesForCurrentCustomer = new List<DialogueLineData>();

        private void OnEnable()
        {
            if (customerStageUI != null)
            {
                customerStageUI.OnCustomerPortraitClicked += HandleCustomerPortraitClicked;
            }
        }

        private void OnDisable()
        {
            if (customerStageUI != null)
            {
                customerStageUI.OnCustomerPortraitClicked -= HandleCustomerPortraitClicked;
            }
        }

        /// <summary>
        /// Bắt đầu tiếp một vị khách mới bước vào ô cửa tiệm.
        /// </summary>
        public void StartEncounter(CustomerDataSO customer, Action<bool, int> onEncounterCompleted)
        {
            CurrentCustomer = customer;
            _onEncounterCompleted = onEncounterCompleted;
            UsedAnyTalisman = false;
            IsExposed = false;
            HasUsedSoiBong = false;
            _heardLinesForCurrentCustomer.Clear();

            if (customer == null)
            {
                SetPhase(EncounterPhase.Finished);
                onEncounterCompleted?.Invoke(true, 0);
                return;
            }

            AudioManager.Instance?.PlaySfx("wood_knock");
            customerStageUI?.ShowCustomer(customer);
            decisionPanelUI?.Hide();

            SetPhase(EncounterPhase.IntroDialogue);
            dialogueUI.ShowDialogues(
                customer.introDialogues,
                EnterInspectAndDecidePhase,
                HandleDialogueLineShown);
        }

        private void HandleDialogueLineShown(DialogueLineData line)
        {
            if (line == null) return;

            if (!_heardLinesForCurrentCustomer.Contains(line))
            {
                _heardLinesForCurrentCustomer.Add(line);
            }

            if (line.useRevealedPortrait)
            {
                customerStageUI?.SetRevealedVisuals(true);
            }
        }

        /// <summary>
        /// Khi đang ở giai đoạn quyết định, người chơi bấm vào chân dung khách sẽ mở lại toàn bộ lời thoại vừa nghe.
        /// </summary>
        private void HandleCustomerPortraitClicked()
        {
            if (CurrentPhase != EncounterPhase.InspectAndDecide || CurrentCustomer == null) return;

            AudioManager.Instance?.PlaySfx("ui_click", 0.7f);
            customerStageUI?.ShowDialogueReviewPopup(CurrentCustomer.displayName, _heardLinesForCurrentCustomer);
        }

        private void EnterInspectAndDecidePhase()
        {
            SetPhase(EncounterPhase.InspectAndDecide);
            customerStageUI?.SetReviewHintVisible(true);
            bool canLiberate = CanOfferLiberationOption();
            decisionPanelUI?.ShowForCustomer(CurrentCustomer, IsExposed, canLiberate, HandleDecisionSubmitted);
        }

        private void SetPhase(EncounterPhase newPhase)
        {
            CurrentPhase = newPhase;
            OnPhaseChanged?.Invoke(CurrentPhase, CurrentCustomer);
        }

        private bool CanOfferLiberationOption()
        {
            if (CurrentCustomer == null || !CurrentCustomer.isNight5FerrySpirit) return false;
            if (StoryFlagManager.Instance == null || !StoryFlagManager.Instance.HasCraftedOffering) return false;
            return !CurrentCustomer.requiresExposeToLiberate || IsExposed;
        }

        public void RefreshDecisionOptions()
        {
            if (CurrentPhase == EncounterPhase.InspectAndDecide && CurrentCustomer != null)
            {
                decisionPanelUI?.RefreshOptions(CurrentCustomer, IsExposed, CanOfferLiberationOption());
            }
        }

        // ============================================================
        // CÁC HOOK CHO HỆ THỐNG LÁ BÙA (TalismanController ở Bước 3)
        // ============================================================

        public void NotifyKinhChieuUsed(HiddenClueData discoveredClue)
        {
            if (CurrentPhase != EncounterPhase.InspectAndDecide || CurrentCustomer == null) return;

            UsedAnyTalisman = true;
            customerStageUI?.SetRevealedVisuals(true, "ĐÃ SOI KÍNH CHIẾU");

            if (discoveredClue != null)
            {
                customerStageUI?.ShowInspectPopup($"Kính Chiếu: {discoveredClue.clueTitle}", discoveredClue.clueDescription);
            }
            else if (CurrentCustomer.hiddenClues != null && CurrentCustomer.hiddenClues.Count > 0)
            {
                HiddenClueData clue = CurrentCustomer.hiddenClues[0];
                customerStageUI?.ShowInspectPopup($"Kính Chiếu: {clue.clueTitle}", clue.clueDescription);
            }
            else
            {
                GameEvents.RaiseNotificationToast("Ánh kính quét qua nhưng không thấy dấu vết ẩn nào bất thường.");
            }

            if (CurrentCustomer.isNight5FerrySpirit)
            {
                IsExposed = true;
                RefreshDecisionOptions();
            }
        }

        public void NotifySoiBongUsed()
        {
            if (CurrentPhase != EncounterPhase.InspectAndDecide || CurrentCustomer == null) return;

            UsedAnyTalisman = true;
            HasUsedSoiBong = true;
            customerStageUI?.RevealShadow();
        }

        public void NotifyEpKhaiUsed()
        {
            if (CurrentPhase != EncounterPhase.InspectAndDecide || CurrentCustomer == null) return;

            UsedAnyTalisman = true;
            IsExposed = true;
            customerStageUI?.SetRevealedVisuals(true, "ĐÃ ÉP KHAI");
            customerStageUI?.SetReviewHintVisible(false);
            decisionPanelUI?.Hide();

            if (CurrentCustomer.isNight4Culprit && StoryFlagManager.Instance != null)
            {
                StoryFlagManager.Instance.SetHasEvidence(true);
                GameEvents.RaiseNotificationToast("Đã vạch trần thủ phạm! Thu được Chứng cứ tội phạm & Công thức Đò Siêu Thoát.");
            }

            SetPhase(EncounterPhase.TalismanReactionDialogue);
            List<DialogueLineData> lines = CurrentCustomer.epKhaiDialogues;
            if (lines == null || lines.Count == 0)
            {
                EnterInspectAndDecidePhase();
                return;
            }

            dialogueUI.ShowDialogues(lines, EnterInspectAndDecidePhase, HandleDialogueLineShown);
        }

        public void NotifyTroGaoUsed()
        {
            if (CurrentPhase != EncounterPhase.InspectAndDecide || CurrentCustomer == null) return;

            UsedAnyTalisman = true;
            customerStageUI?.SetReviewHintVisible(false);
            decisionPanelUI?.Hide();

            if (CurrentCustomer.troGaoExposesCustomer)
            {
                IsExposed = true;
                customerStageUI?.SetRevealedVisuals(true, "LỘ SƠ HỞ (TRO GẠO)");
                GameEvents.RaiseNotificationToast($"{CurrentCustomer.displayName} giật mình lùi lại trước vạch tro gạo!");
            }
            else if (CurrentCustomer.troGaoScaresCustomer)
            {
                GameManager.Instance?.ModifyHuongHoa(-CurrentCustomer.troGaoPenaltyHuongHoa);
                GameEvents.RaiseNotificationToast($"Rắc nhầm tro gạo lên khách thiện! (-{CurrentCustomer.troGaoPenaltyHuongHoa} Hương Hỏa)");
            }

            SetPhase(EncounterPhase.TalismanReactionDialogue);
            List<DialogueLineData> lines = CurrentCustomer.troGaoReactionDialogues;
            if (lines == null || lines.Count == 0)
            {
                EnterInspectAndDecidePhase();
                return;
            }

            dialogueUI.ShowDialogues(lines, EnterInspectAndDecidePhase, HandleDialogueLineShown);
        }

        // ============================================================
        // XỬ LÝ CHỐT QUYẾT ĐỊNH & THƯỞNG/PHẠT
        // ============================================================

        private void HandleDecisionSubmitted(DecisionAction action, OfferingDataSO selectedOffering)
        {
            if (CurrentCustomer == null) return;

            customerStageUI?.SetReviewHintVisible(false);
            customerStageUI?.HideInspectPopup();

            bool isCorrect = false;
            int huongHoaGained = 0;
            bool triggeredBadEnding = false;
            List<DialogueLineData> outcomeLines;

            // Đêm 4 đồng ý giao Chiếc Đò Không Người làm lễ thế mạng
            if (action == DecisionAction.AcceptScapegoatRitual && CurrentCustomer.isNight4Culprit)
            {
                isCorrect = false;
                StoryFlagManager.Instance?.SetDidScapegoatRitual(true);
                outcomeLines = CurrentCustomer.outcomeScapegoatAcceptDialogues;
                GameEvents.RaiseNotificationToast("Bạn đã trao Chiếc Đò Không Người để làm lễ...");
            }
            // Đêm 5 siêu thoát Oán linh Bến Cũ
            else if (action == DecisionAction.Liberate && CurrentCustomer.isNight5FerrySpirit)
            {
                isCorrect = true;
                StoryFlagManager.Instance?.IncrementLiberatedFerrySpirits();
                AudioManager.Instance?.PlaySfx("liberate_chime");

                huongHoaGained = CurrentCustomer.huongHoaReward;
                GameManager.Instance?.ModifyHuongHoa(huongHoaGained);
                outcomeLines = CurrentCustomer.outcomeLiberateDialogues;

                if (StoryFlagManager.Instance != null)
                {
                    customerStageUI?.UpdateFerryBoatDisplay(
                        StoryFlagManager.Instance.HasCraftedOffering,
                        StoryFlagManager.Instance.LiberatedFerrySpiritsCount,
                        StoryFlagManager.Instance.TotalFerrySpirits);
                }

                GameEvents.RaiseNotificationToast($"Đã siêu thoát thành công cho {CurrentCustomer.displayName}!");
            }
            else
            {
                isCorrect = CurrentCustomer.IsActionCorrect(action, selectedOffering);
                if (isCorrect)
                {
                    huongHoaGained = CurrentCustomer.huongHoaReward;
                    if (!UsedAnyTalisman && CurrentCustomer.noTalismanBonus > 0)
                    {
                        huongHoaGained += CurrentCustomer.noTalismanBonus;
                        GameEvents.RaiseNotificationToast(
                            $"Phán đoán chuẩn không tốn bùa! (+{CurrentCustomer.huongHoaReward} + {CurrentCustomer.noTalismanBonus} thưởng Hương Hỏa)");
                    }
                    else if (huongHoaGained > 0)
                    {
                        GameEvents.RaiseNotificationToast($"Xử lý chính xác! (+{huongHoaGained} Hương Hỏa)");
                    }

                    GameManager.Instance?.ModifyHuongHoa(huongHoaGained);
                    GrantSpecialStoryRewardsIfApplicable();
                    outcomeLines = PickOutcomeDialoguesForAction(action, true);
                }
                else
                {
                    bool gentleDeparture = CurrentCustomer.isNight5FerrySpirit &&
                                           action == DecisionAction.Refuse &&
                                           StoryFlagManager.Instance != null &&
                                           !StoryFlagManager.Instance.HasCraftedOffering;

                    if (!gentleDeparture && CurrentCustomer.wrongDecisionDuongKhiPenalty > 0)
                    {
                        GameEvents.RaiseNotificationToast("Phán đoán sai lệch! Luồng âm khí lạnh buốt tràn vào tiệm...");
                        triggeredBadEnding = GameManager.Instance != null &&
                                             GameManager.Instance.ModifyDuongKhi(-CurrentCustomer.wrongDecisionDuongKhiPenalty);
                    }

                    outcomeLines = PickOutcomeDialoguesForAction(action, false);
                }
            }

            if (triggeredBadEnding)
            {
                SetPhase(EncounterPhase.Finished);
                return;
            }

            SetPhase(EncounterPhase.OutcomeDialogue);
            bool capturedCorrect = isCorrect;
            int capturedHuongHoa = huongHoaGained;

            dialogueUI.ShowDialogues(outcomeLines, () =>
            {
                customerStageUI?.HideCustomer();
                SetPhase(EncounterPhase.Finished);
                Action<bool, int> callback = _onEncounterCompleted;
                _onEncounterCompleted = null;
                callback?.Invoke(capturedCorrect, capturedHuongHoa);
            }, HandleDialogueLineShown);
        }

        private void GrantSpecialStoryRewardsIfApplicable()
        {
            if (CurrentCustomer == null) return;

            if (CurrentCustomer.unlockedLedgerEntryOnSuccess != null && StoryFlagManager.Instance != null)
            {
                bool newlyUnlocked = StoryFlagManager.Instance.UnlockLedgerEntry(CurrentCustomer.unlockedLedgerEntryOnSuccess.entryId);
                if (newlyUnlocked)
                {
                    GameEvents.RaiseNotificationToast($"Đã ghi thêm vào Sổ Hóa Vàng: {CurrentCustomer.unlockedLedgerEntryOnSuccess.title}");
                }
            }

            if (CurrentCustomer.isNight3SpecialGuest && IsExposed)
            {
                StoryFlagManager.Instance?.SetHasDiaryPage(true);
                GameManager.Instance?.AddTalisman(TalismanType.HoThan, 1);
                GameEvents.RaiseNotificationToast("Thu được Trang Nhật Ký của ông nội và 1 Bùa Hộ Thân!");
            }
        }

        private List<DialogueLineData> PickOutcomeDialoguesForAction(DecisionAction action, bool isCorrect)
        {
            if (!isCorrect && CurrentCustomer.outcomeWrongDialogues != null && CurrentCustomer.outcomeWrongDialogues.Count > 0)
            {
                return CurrentCustomer.outcomeWrongDialogues;
            }

            return action switch
            {
                DecisionAction.Refuse when CurrentCustomer.outcomeRefuseDialogues != null && CurrentCustomer.outcomeRefuseDialogues.Count > 0
                    => CurrentCustomer.outcomeRefuseDialogues,
                DecisionAction.Exorcise when CurrentCustomer.outcomeExorciseDialogues != null && CurrentCustomer.outcomeExorciseDialogues.Count > 0
                    => CurrentCustomer.outcomeExorciseDialogues,
                DecisionAction.Liberate when CurrentCustomer.outcomeLiberateDialogues != null && CurrentCustomer.outcomeLiberateDialogues.Count > 0
                    => CurrentCustomer.outcomeLiberateDialogues,
                _ => CurrentCustomer.outcomeCorrectDialogues
            };
        }
    }
}
