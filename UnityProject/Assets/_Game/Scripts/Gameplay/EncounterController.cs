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
        public bool HasUsedEpKhai { get; private set; }

        /// <summary>
        /// Sự kiện phát ra mỗi khi lượt khách đổi pha (giúp TalismanController & TalismanTrayUI đồng bộ không cần polling).
        /// </summary>
        public event Action<EncounterPhase, CustomerDataSO> OnPhaseChanged;

        private Action<bool, int> _onEncounterCompleted;
        private readonly List<DialogueLineData> _heardLinesForCurrentCustomer = new List<DialogueLineData>();
        private bool _waitingToHideBoatOnScapegoatLine;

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
            HasUsedEpKhai = false;
            _waitingToHideBoatOnScapegoatLine = false;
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

            // Tiếng dao bấm & mặt dây chuyền rơi cạch xuống bàn gỗ ở cao trào Ép Khai Ông Ba Hào (Đêm 4)
            if (string.Equals(line.dialogueId, "n4_c10_ep_04", StringComparison.OrdinalIgnoreCase))
            {
                AudioManager.Instance?.PlaySfx("evidence_drop");
            }

            // Ẩn Chiếc Đò trên góc bàn và phát âm thanh lời nguyền đúng nhịp câu dẫn n4_c10_scape_03
            if (_waitingToHideBoatOnScapegoatLine &&
                string.Equals(line.dialogueId, "n4_c10_scape_03", StringComparison.OrdinalIgnoreCase))
            {
                _waitingToHideBoatOnScapegoatLine = false;
                customerStageUI?.RevealBoatTakenByCulprit();
                AudioManager.Instance?.PlaySfx("scapegoat_curse");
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
            customerStageUI?.MarkKinhChieuInspected();

            // Chốt 2A: Với Khách Đặc Biệt Đêm 3 & Thủ phạm Đêm 4, Kính Chiếu chỉ soi vật giấu — không đổi sprite nguyên hình gây nhầm đã vạch trần
            bool keepDisguisedOnKinhChieu = CurrentCustomer.isNight3SpecialGuest || CurrentCustomer.isNight4Culprit;
            if (!keepDisguisedOnKinhChieu)
            {
                customerStageUI?.SetRevealedVisuals(true, "ĐÃ SOI KÍNH CHIẾU");
            }

            HiddenClueData clueToShow = discoveredClue;
            if (clueToShow == null && CurrentCustomer.hiddenClues != null && CurrentCustomer.hiddenClues.Count > 0)
            {
                clueToShow = CurrentCustomer.hiddenClues[0];
            }

            if (clueToShow != null)
            {
                string popupBody = clueToShow.clueDescription ?? string.Empty;
                if (CurrentCustomer.isNight3SpecialGuest && !IsExposed)
                {
                    popupBody += "\n\n<color=#E8C56E>Gợi ý: Kẻ giả dạng vẫn khoác chặt áo ông nội — hãy dùng Bùa Ép Khai hoặc Bùa Tro Gạo phá lớp ngụy trang mới thu lại được vật trong áo!</color>";
                }
                else if (CurrentCustomer.isNight4Culprit && !IsExposed)
                {
                    popupBody += "\n\n<color=#E8C56E>Gợi ý: Hắn vẫn giữ khư khư bọc vải — hãy dùng Bùa Ép Khai ép hắn hoảng loạn thú tội mới thu giữ được vật chứng!</color>";
                }

                customerStageUI?.ShowInspectPopup($"Kính Chiếu: {clueToShow.clueTitle}", popupBody);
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
            HasUsedEpKhai = true;
            IsExposed = true;
            customerStageUI?.SetRevealedVisuals(true, "ĐÃ ÉP KHAI");
            customerStageUI?.SetReviewHintVisible(false);
            decisionPanelUI?.Hide();

            if (CurrentCustomer.isNight4Culprit && StoryFlagManager.Instance != null)
            {
                StoryFlagManager.Instance.SetHasEvidence(true);
                // Mở khóa ngay trang Sổ chứng cứ & ghi chép khi vạch trần (tránh bị thiếu nếu người chơi lỡ bấm Trấn yểm)
                UnlockCustomerLedgerEntry(CurrentCustomer, showToast: false);
                decisionPanelUI?.RefreshOptions(CurrentCustomer, IsExposed, CanOfferLiberationOption());
                GameEvents.RaiseNotificationToast("Đã vạch trần thủ phạm! Thu được vật chứng tội ác và tờ ghi chép dở của ông nội.");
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
                if (CurrentCustomer.isNight5FerrySpirit)
                {
                    customerStageUI?.SetRevealedVisuals(true, "HIỆN NGUYÊN HÌNH");
                    GameEvents.RaiseNotificationToast($"Lớp sương lạnh quanh {CurrentCustomer.displayName} tan đi trước vạch tro gạo!");
                }
                else
                {
                    customerStageUI?.SetRevealedVisuals(true, "LỘ SƠ HỞ (TRO GẠO)");
                    GameEvents.RaiseNotificationToast($"{CurrentCustomer.displayName} giật mình lùi lại trước vạch tro gạo!");
                }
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
                // Trì hoãn việc ẩn hình chiếc đò trên góc bàn tới đúng câu dẫn n4_c10_scape_03
                _waitingToHideBoatOnScapegoatLine = true;
                customerStageUI?.SetDelayHideBoatForScapegoat(true);
                StoryFlagManager.Instance?.SetDidScapegoatRitual(true);
                outcomeLines = CurrentCustomer.outcomeScapegoatAcceptDialogues;
                GameEvents.RaiseNotificationToast("Bạn đã trao Chiếc Đò Không Người để làm lễ...");
            }
            // Đêm 4 từ chối thủ phạm khi chưa vạch trần (không bị trừ Dương Khí, nhưng không có chứng cứ)
            else if (action == DecisionAction.Refuse && CurrentCustomer.isNight4Culprit && !IsExposed)
            {
                isCorrect = true;
                outcomeLines = HasLines(CurrentCustomer.outcomeUnexposedSpecialDialogues)
                    ? CurrentCustomer.outcomeUnexposedSpecialDialogues
                    : PickOutcomeDialoguesForAction(action, true);
            }
            // Đêm 5 siêu thoát Oán linh Bến Cũ
            else if (action == DecisionAction.Liberate && CurrentCustomer.isNight5FerrySpirit)
            {
                isCorrect = true;
                StoryFlagManager.Instance?.IncrementLiberatedFerrySpirits();
                AudioManager.Instance?.PlaySfx("liberate_chime");

                huongHoaGained = CurrentCustomer.huongHoaReward;
                GameManager.Instance?.ModifyHuongHoa(huongHoaGained);
                GrantSpecialStoryRewardsIfApplicable();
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
                    if (action == DecisionAction.ServeOffering)
                    {
                        AudioManager.Instance?.PlaySfx("offer_serve");
                    }
                    else if (action == DecisionAction.Exorcise)
                    {
                        AudioManager.Instance?.PlaySfx("exorcise_banish");
                    }

                    huongHoaGained = CurrentCustomer.huongHoaReward;
                    int exorciseBonus = action == DecisionAction.Exorcise ? 10 : 0;
                    int noTalismanBonus = (!UsedAnyTalisman && CurrentCustomer.noTalismanBonus > 0)
                        ? CurrentCustomer.noTalismanBonus
                        : 0;

                    huongHoaGained += exorciseBonus + noTalismanBonus;

                    if (exorciseBonus > 0 && noTalismanBonus > 0)
                    {
                        GameEvents.RaiseNotificationToast(
                            $"Trấn yểm chính xác không tốn bùa! (+{CurrentCustomer.huongHoaReward} + {exorciseBonus} trấn yểm + {noTalismanBonus} thưởng Hương Hỏa)");
                    }
                    else if (exorciseBonus > 0)
                    {
                        GameEvents.RaiseNotificationToast(
                            $"Trấn yểm chính xác! (+{CurrentCustomer.huongHoaReward} + {exorciseBonus} thưởng trấn yểm Hương Hỏa)");
                    }
                    else if (noTalismanBonus > 0)
                    {
                        GameEvents.RaiseNotificationToast(
                            $"Phán đoán chuẩn không tốn bùa! (+{CurrentCustomer.huongHoaReward} + {noTalismanBonus} thưởng Hương Hỏa)");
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
                    // Chốt 4A: Miễn -1 Dương Khí khi Từ chối Oán linh Đêm 5 nếu chưa có Đò Siêu Thoát HOẶC chưa vạch trần (cạn bùa)
                    bool gentleDeparture = CurrentCustomer.isNight5FerrySpirit &&
                                           action == DecisionAction.Refuse &&
                                           StoryFlagManager.Instance != null &&
                                           (!StoryFlagManager.Instance.HasCraftedOffering || !IsExposed);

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
                if (_waitingToHideBoatOnScapegoatLine)
                {
                    _waitingToHideBoatOnScapegoatLine = false;
                    customerStageUI?.RevealBoatTakenByCulprit();
                    AudioManager.Instance?.PlaySfx("scapegoat_curse");
                }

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

            // Với Khách Đặc Biệt Đêm 3: CHỈ mở Trang Nhật Ký và thưởng Bùa Hộ Thân khi đã vạch trần (IsExposed == true)
            bool allowLedgerUnlock = !CurrentCustomer.isNight3SpecialGuest || IsExposed;
            if (allowLedgerUnlock)
            {
                UnlockCustomerLedgerEntry(CurrentCustomer, showToast: true);
            }

            if (CurrentCustomer.isNight3SpecialGuest && IsExposed)
            {
                StoryFlagManager.Instance?.SetHasDiaryPage(true);
                GameManager.Instance?.AddTalisman(TalismanType.HoThan, 1);
                GameEvents.RaiseNotificationToast("Thu được Trang Nhật Ký của ông nội và 1 Bùa Hộ Thân!");
            }
        }

        /// <summary>
        /// Mở khóa mục Sổ Hóa Vàng đi kèm khách (nếu chưa mở); tự gắn thêm chi tiết phụ khi đã dùng Bùa Ép Khai.
        /// </summary>
        private void UnlockCustomerLedgerEntry(CustomerDataSO customer, bool showToast)
        {
            if (customer == null || customer.unlockedLedgerEntryOnSuccess == null || StoryFlagManager.Instance == null)
            {
                return;
            }

            LedgerEntrySO ledger = customer.unlockedLedgerEntryOnSuccess;
            bool newlyUnlocked = StoryFlagManager.Instance.UnlockLedgerEntry(ledger.entryId);

            // Nếu ghi chép có chi tiết phụ từ Bùa Ép Khai và người chơi đã dùng Ép Khai -> mở thêm chi tiết này
            if (HasUsedEpKhai && !string.IsNullOrEmpty(ledger.epKhaiBonusContent))
            {
                StoryFlagManager.Instance.UnlockLedgerEntry($"{ledger.entryId}_epkhai");
            }

            if (showToast && newlyUnlocked)
            {
                GameEvents.RaiseNotificationToast($"Đã ghi thêm vào Sổ Hóa Vàng: {ledger.title}");
            }
        }

        private List<DialogueLineData> PickOutcomeDialoguesForAction(DecisionAction action, bool isCorrect)
        {
            if (isCorrect &&
                CurrentCustomer.isNight3SpecialGuest &&
                !IsExposed &&
                HasLines(CurrentCustomer.outcomeUnexposedSpecialDialogues))
            {
                return CurrentCustomer.outcomeUnexposedSpecialDialogues;
            }

            // Ưu tiên khớp đúng nhánh thoại của hành động (Refuse / Exorcise / Liberate) cho cả Đúng lẫn Sai
            switch (action)
            {
                case DecisionAction.Refuse:
                    if (HasLines(CurrentCustomer.outcomeRefuseDialogues)) return CurrentCustomer.outcomeRefuseDialogues;
                    break;

                case DecisionAction.Exorcise:
                    if (HasLines(CurrentCustomer.outcomeExorciseDialogues)) return CurrentCustomer.outcomeExorciseDialogues;
                    break;

                case DecisionAction.Liberate:
                    if (HasLines(CurrentCustomer.outcomeLiberateDialogues)) return CurrentCustomer.outcomeLiberateDialogues;
                    break;

                case DecisionAction.ServeOffering:
                    if (isCorrect && HasLines(CurrentCustomer.outcomeCorrectDialogues)) return CurrentCustomer.outcomeCorrectDialogues;
                    if (!isCorrect && HasLines(CurrentCustomer.outcomeWrongDialogues)) return CurrentCustomer.outcomeWrongDialogues;
                    break;
            }

            if (!isCorrect && HasLines(CurrentCustomer.outcomeWrongDialogues))
            {
                return CurrentCustomer.outcomeWrongDialogues;
            }

            return CurrentCustomer.outcomeCorrectDialogues;
        }

        private static bool HasLines(List<DialogueLineData> lines)
        {
            return lines != null && lines.Count > 0;
        }
    }
}
