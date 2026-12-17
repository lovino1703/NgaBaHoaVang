using System;
using NgaBaHoaVang.Data;

namespace NgaBaHoaVang.Core
{
    /// <summary>
    /// Trung tâm sự kiện (Event Bus) giúp tách rời tầng Gameplay/Core khỏi tầng UI.
    /// </summary>
    public static class GameEvents
    {
        public static event Action<int, int> OnDuongKhiChanged;               // (current, max)
        public static event Action<int> OnHuongHoaChanged;                    // (current)
        public static event Action<TalismanType, int> OnTalismanCountChanged; // (type, newCount)
        public static event Action<bool> OnHoThanArmedChanged;                // (isArmed)
        public static event Action OnHoThanTriggered;                         // Khi Bùa Hộ Thân tự cháy chặn sát thương
        public static event Action OnStoryFlagsChanged;                       // Khi có thay đổi cờ cốt truyện
        public static event Action<string> OnLedgerEntryUnlocked;             // (entryId)
        public static event Action<int> OnNightStarted;                       // (nightNumber)
        public static event Action<EndingType> OnEndingTriggered;             // (endingType)
        public static event Action<string> OnNotificationToast;               // Thông báo ngắn trên màn hình

        public static void RaiseDuongKhiChanged(int current, int max) => OnDuongKhiChanged?.Invoke(current, max);
        public static void RaiseHuongHoaChanged(int current) => OnHuongHoaChanged?.Invoke(current);
        public static void RaiseTalismanCountChanged(TalismanType type, int newCount) => OnTalismanCountChanged?.Invoke(type, newCount);
        public static void RaiseHoThanArmedChanged(bool isArmed) => OnHoThanArmedChanged?.Invoke(isArmed);
        public static void RaiseHoThanTriggered() => OnHoThanTriggered?.Invoke();
        public static void RaiseStoryFlagsChanged() => OnStoryFlagsChanged?.Invoke();
        public static void RaiseLedgerEntryUnlocked(string entryId) => OnLedgerEntryUnlocked?.Invoke(entryId);
        public static void RaiseNightStarted(int nightNumber) => OnNightStarted?.Invoke(nightNumber);
        public static void RaiseEndingTriggered(EndingType endingType) => OnEndingTriggered?.Invoke(endingType);
        public static void RaiseNotificationToast(string message) => OnNotificationToast?.Invoke(message);
    }
}
