using System;
using UnityEngine;
using NgaBaHoaVang.Core;
using NgaBaHoaVang.Data;
using NgaBaHoaVang.VFX;

namespace NgaBaHoaVang.Gameplay
{
    /// <summary>
    /// Điều phối logic sử dụng 6 lá bùa (KinhChieu, SoiBong, EpKhai, TroGao, HoThan, TinhQuan),
    /// kiểm tra điều kiện mở khóa/tồn kho/pha lượt khách và gọi đúng hook trên EncounterController.
    /// </summary>
    public class TalismanController : MonoBehaviour
    {
        [Header("Liên kết Gameplay & VFX")]
        [SerializeField] private EncounterController encounterController;
        [SerializeField] private OilLampFlicker2D oilLampFlicker;

        public event Action<TalismanType> OnTalismanUsed;
        public event Action OnTalismanStateChanged;

        private CustomerDataSO _trackedCustomer;
        private int _kinhChieuUsedCount;
        private bool _epKhaiUsedOnCustomer;
        private bool _troGaoUsedOnCustomer;

        public EncounterController EncounterController => encounterController;

        private void OnEnable()
        {
            if (encounterController != null)
            {
                encounterController.OnPhaseChanged += HandleEncounterPhaseChanged;
            }

            GameEvents.OnTalismanCountChanged += HandleTalismanCountChanged;
            GameEvents.OnHoThanArmedChanged += HandleHoThanArmedChanged;
            GameEvents.OnStoryFlagsChanged += HandleStoryFlagsChanged;
            GameEvents.OnNightStarted += HandleNightStarted;
        }

        private void OnDisable()
        {
            if (encounterController != null)
            {
                encounterController.OnPhaseChanged -= HandleEncounterPhaseChanged;
            }

            GameEvents.OnTalismanCountChanged -= HandleTalismanCountChanged;
            GameEvents.OnHoThanArmedChanged -= HandleHoThanArmedChanged;
            GameEvents.OnStoryFlagsChanged -= HandleStoryFlagsChanged;
            GameEvents.OnNightStarted -= HandleNightStarted;
        }

        /// <summary>
        /// Kiểm tra một lá bùa đã mở khóa hay chưa.
        /// Riêng Bùa Hộ Thân CHỈ mở khóa sau khi vạch trần & xử lý đúng Khách Đặc Biệt Đêm 3 (HasDiaryPage == true).
        /// </summary>
        public bool IsTalismanUnlocked(TalismanDataSO data)
        {
            if (data == null || GameManager.Instance == null) return false;

            if (data.talismanType == TalismanType.HoThan)
            {
                bool unlockedByNight3Special = StoryFlagManager.Instance != null && StoryFlagManager.Instance.HasDiaryPage;
                return unlockedByNight3Special || GameManager.Instance.GetTalismanCount(TalismanType.HoThan) > 0;
            }

            return GameManager.Instance.CurrentNight >= data.unlockNight ||
                   GameManager.Instance.GetTalismanCount(data.talismanType) > 0;
        }

        /// <summary>
        /// Kiểm tra lá bùa đã được dùng hết tác dụng lên vị khách hiện tại hay chưa.
        /// </summary>
        public bool HasUsedOnCurrentCustomer(TalismanType type)
        {
            SyncTrackedCustomer();
            if (_trackedCustomer == null) return false;

            switch (type)
            {
                case TalismanType.KinhChieu:
                    int clueCount = _trackedCustomer.hiddenClues != null ? _trackedCustomer.hiddenClues.Count : 0;
                    int maxUses = Mathf.Max(1, clueCount);
                    return _kinhChieuUsedCount >= maxUses;

                case TalismanType.SoiBong:
                    return encounterController != null && encounterController.HasUsedSoiBong;

                case TalismanType.EpKhai:
                    return _epKhaiUsedOnCustomer;

                case TalismanType.TroGao:
                    return _troGaoUsedOnCustomer;

                default:
                    return false;
            }
        }

        /// <summary>
        /// Kiểm tra lá bùa có thể kích hoạt ngay lúc này hay không, kèm lý do rõ ràng nếu bị chặn.
        /// </summary>
        public bool CanUseTalisman(TalismanType type, out string blockReason)
        {
            blockReason = string.Empty;

            if (GameManager.Instance == null || GameManager.Instance.Database == null)
            {
                blockReason = "Hệ thống trò chơi chưa sẵn sàng.";
                return false;
            }

            TalismanDataSO data = GameManager.Instance.Database.GetTalisman(type);
            if (data == null)
            {
                blockReason = "Không tìm thấy dữ liệu lá bùa.";
                return false;
            }

            if (data.isInterNightOnly || type == TalismanType.TinhQuan)
            {
                blockReason = "Bùa Tịnh Quán chỉ dùng giữa hai đêm để thanh tẩy và hồi Dương Khí.";
                return false;
            }

            if (!IsTalismanUnlocked(data))
            {
                blockReason = type == TalismanType.HoThan
                    ? $"{data.displayName} chưa được mở khóa."
                    : $"{data.displayName} sẽ mở khóa từ Đêm {data.unlockNight}.";
                return false;
            }

            bool inInspectPhase =
                encounterController != null &&
                encounterController.CurrentCustomer != null &&
                encounterController.CurrentPhase == EncounterController.EncounterPhase.InspectAndDecide;

            if (!inInspectPhase)
            {
                blockReason = "Chỉ dùng lá bùa khi đang quan sát và chốt quyết định với khách.";
                return false;
            }

            if (type == TalismanType.HoThan)
            {
                if (GameManager.Instance.IsHoThanArmed)
                {
                    blockReason = "Bùa Hộ Thân đã được dán sẵn dưới mặt quầy.";
                    return false;
                }

                if (GameManager.Instance.GetTalismanCount(TalismanType.HoThan) <= 0)
                {
                    blockReason = "Bạn chưa có Bùa Hộ Thân trong hộp bùa.";
                    return false;
                }

                return true;
            }

            if (GameManager.Instance.GetTalismanCount(type) <= 0)
            {
                blockReason = $"Đã hết {data.displayName}.";
                return false;
            }

            if (HasUsedOnCurrentCustomer(type))
            {
                blockReason = $"Đã dùng {data.displayName} lên vị khách này rồi.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Kích hoạt một lá bùa từ khay bùa bên trái và nối trực tiếp vào EncounterController / GameManager.
        /// </summary>
        public bool TryUseTalisman(TalismanType type)
        {
            SyncTrackedCustomer();

            if (!CanUseTalisman(type, out string reason))
            {
                if (!string.IsNullOrEmpty(reason))
                {
                    GameEvents.RaiseNotificationToast(reason);
                }
                return false;
            }

            switch (type)
            {
                case TalismanType.HoThan:
                    if (!GameManager.Instance.ArmHoThanShield())
                    {
                        return false;
                    }
                    AudioManager.Instance?.PlaySfx("talisman_use");
                    break;

                case TalismanType.KinhChieu:
                    if (!GameManager.Instance.ConsumeTalisman(TalismanType.KinhChieu))
                    {
                        return false;
                    }
                    AudioManager.Instance?.PlaySfx("talisman_use");
                    HiddenClueData discoveredClue = PickNextHiddenClue(_trackedCustomer, _kinhChieuUsedCount);
                    _kinhChieuUsedCount++;
                    encounterController.NotifyKinhChieuUsed(discoveredClue);
                    break;

                case TalismanType.SoiBong:
                    if (!GameManager.Instance.ConsumeTalisman(TalismanType.SoiBong))
                    {
                        return false;
                    }
                    AudioManager.Instance?.PlaySfx("talisman_use");
                    TriggerOilLampFlare();
                    encounterController.NotifySoiBongUsed();
                    break;

                case TalismanType.EpKhai:
                    if (!GameManager.Instance.ConsumeTalisman(TalismanType.EpKhai))
                    {
                        return false;
                    }
                    AudioManager.Instance?.PlaySfx("talisman_burn");
                    _epKhaiUsedOnCustomer = true;
                    encounterController.NotifyEpKhaiUsed();
                    break;

                case TalismanType.TroGao:
                    if (!GameManager.Instance.ConsumeTalisman(TalismanType.TroGao))
                    {
                        return false;
                    }
                    AudioManager.Instance?.PlaySfx("rice_scatter");
                    _troGaoUsedOnCustomer = true;
                    encounterController.NotifyTroGaoUsed();
                    break;

                default:
                    return false;
            }

            OnTalismanUsed?.Invoke(type);
            OnTalismanStateChanged?.Invoke();
            return true;
        }

        /// <summary>
        /// Đốt 1 Bùa Tịnh Quán tại Cửa hàng giữa đêm để hồi phục +1 Dương Khí.
        /// </summary>
        public bool TryUseTinhQuanInterNight(out string feedbackMessage)
        {
            feedbackMessage = string.Empty;

            if (GameManager.Instance == null)
            {
                feedbackMessage = "Hệ thống trò chơi chưa sẵn sàng.";
                return false;
            }

            if (GameManager.Instance.GetTalismanCount(TalismanType.TinhQuan) <= 0)
            {
                feedbackMessage = "Bạn chưa có Bùa Tịnh Quán để đốt thanh tẩy.";
                return false;
            }

            if (GameManager.Instance.DuongKhi >= GameManager.MaxDuongKhi)
            {
                feedbackMessage = $"Dương Khí đang đầy ({GameManager.MaxDuongKhi}/{GameManager.MaxDuongKhi}), chưa cần đốt Bùa Tịnh Quán.";
                return false;
            }

            if (!GameManager.Instance.ConsumeTalisman(TalismanType.TinhQuan))
            {
                return false;
            }

            GameManager.Instance.ModifyDuongKhi(1);
            AudioManager.Instance?.PlaySfx("talisman_burn");
            feedbackMessage = "Đốt Bùa Tịnh Quán thanh tẩy gian tiệm! (+1 Dương Khí)";
            GameEvents.RaiseNotificationToast(feedbackMessage);

            OnTalismanUsed?.Invoke(TalismanType.TinhQuan);
            OnTalismanStateChanged?.Invoke();
            return true;
        }

        private void TriggerOilLampFlare()
        {
            if (oilLampFlicker == null)
            {
                oilLampFlicker = FindObjectOfType<OilLampFlicker2D>();
            }
            oilLampFlicker?.TriggerFlare(1.55f, 1.0f);
        }

        private HiddenClueData PickNextHiddenClue(CustomerDataSO customer, int index)
        {
            if (customer == null || customer.hiddenClues == null || customer.hiddenClues.Count == 0)
            {
                return null;
            }

            int safeIndex = Mathf.Clamp(index, 0, customer.hiddenClues.Count - 1);
            return customer.hiddenClues[safeIndex];
        }

        private void SyncTrackedCustomer()
        {
            CustomerDataSO current = encounterController != null ? encounterController.CurrentCustomer : null;
            if (current != _trackedCustomer)
            {
                _trackedCustomer = current;
                _kinhChieuUsedCount = 0;
                _epKhaiUsedOnCustomer = false;
                _troGaoUsedOnCustomer = false;
            }
        }

        private void HandleEncounterPhaseChanged(EncounterController.EncounterPhase phase, CustomerDataSO customer)
        {
            SyncTrackedCustomer();
            OnTalismanStateChanged?.Invoke();
        }

        private void HandleTalismanCountChanged(TalismanType type, int newCount)
        {
            OnTalismanStateChanged?.Invoke();
        }

        private void HandleHoThanArmedChanged(bool isArmed)
        {
            OnTalismanStateChanged?.Invoke();
        }

        private void HandleStoryFlagsChanged()
        {
            OnTalismanStateChanged?.Invoke();
        }

        private void HandleNightStarted(int nightNumber)
        {
            _trackedCustomer = null;
            _kinhChieuUsedCount = 0;
            _epKhaiUsedOnCustomer = false;
            _troGaoUsedOnCustomer = false;
            OnTalismanStateChanged?.Invoke();
        }
    }
}
