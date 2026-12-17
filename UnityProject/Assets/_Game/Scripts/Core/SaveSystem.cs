using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using NgaBaHoaVang.Data;

namespace NgaBaHoaVang.Core
{
    /// <summary>
    /// Hệ thống lưu trữ JSON cho RunSave.json (lượt chơi + Checkpoint từng đêm) và MetaSave.json (Ending + Thoại đã đọc).
    /// </summary>
    public static class SaveSystem
    {
        private const string RunSaveFileName = "RunSave.json";
        private const string MetaSaveFileName = "MetaSave.json";

        private static MetaSaveData _cachedMeta;
        private static HashSet<string> _seenDialogueLookup;

        private static string RunSavePath => Path.Combine(Application.persistentDataPath, RunSaveFileName);
        private static string MetaSavePath => Path.Combine(Application.persistentDataPath, MetaSaveFileName);

        // ============================================================
        // PHẦN 1: RUN SAVE & NIGHT CHECKPOINTS
        // ============================================================

        /// <summary>
        /// Lưu toàn bộ dữ liệu lượt chơi hiện tại (bao gồm danh sách checkpoint đầu mỗi đêm).
        /// </summary>
        public static void SaveRun(RunSaveData data)
        {
            if (data == null) return;

            try
            {
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(RunSavePath, json);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveSystem] Lỗi khi lưu RunSave.json: {ex.Message}");
            }
        }

        /// <summary>
        /// Đọc dữ liệu lượt chơi từ RunSave.json; trả về dữ liệu mới nếu chưa tồn tại.
        /// </summary>
        public static RunSaveData LoadRun()
        {
            if (!File.Exists(RunSavePath))
            {
                return new RunSaveData();
            }

            try
            {
                string json = File.ReadAllText(RunSavePath);
                RunSaveData data = JsonUtility.FromJson<RunSaveData>(json);
                return data ?? new RunSaveData();
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveSystem] Lỗi khi đọc RunSave.json: {ex.Message}");
                return new RunSaveData();
            }
        }

        /// <summary>
        /// Kiểm tra xem có lượt chơi đang dở để hiển thị nút Tiếp tục ở Main Menu hay không.
        /// </summary>
        public static bool HasActiveRun()
        {
            RunSaveData data = LoadRun();
            return data != null && data.hasActiveRun;
        }

        /// <summary>
        /// Lưu hoặc cập nhật Checkpoint vào đầu một đêm (giữ nguyên các checkpoint đêm khác).
        /// </summary>
        public static void SaveNightCheckpoint(RunSaveData currentRun, RunSaveData.NightCheckpointSnapshot checkpoint)
        {
            if (currentRun == null || checkpoint == null) return;

            int existingIndex = currentRun.nightCheckpoints.FindIndex(c => c.nightNumber == checkpoint.nightNumber);
            if (existingIndex >= 0)
            {
                currentRun.nightCheckpoints[existingIndex] = checkpoint;
            }
            else
            {
                currentRun.nightCheckpoints.Add(checkpoint);
            }

            SaveRun(currentRun);
        }

        /// <summary>
        /// Lấy Checkpoint của một đêm cụ thể phục vụ tính năng Chọn Đêm.
        /// </summary>
        public static RunSaveData.NightCheckpointSnapshot GetNightCheckpoint(int nightNumber)
        {
            RunSaveData run = LoadRun();
            if (run == null || run.nightCheckpoints == null) return null;

            return run.nightCheckpoints.Find(c => c.nightNumber == nightNumber);
        }

        // ============================================================
        // PHẦN 2: META SAVE (ENDING GALLERY, CHỌN ĐÊM, SKIP THOẠI)
        // ============================================================

        /// <summary>
        /// Đọc hoặc lấy bộ nhớ đệm MetaSaveData.
        /// </summary>
        public static MetaSaveData LoadMeta()
        {
            if (_cachedMeta != null) return _cachedMeta;

            if (File.Exists(MetaSavePath))
            {
                try
                {
                    string json = File.ReadAllText(MetaSavePath);
                    _cachedMeta = JsonUtility.FromJson<MetaSaveData>(json) ?? new MetaSaveData();
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[SaveSystem] Lỗi khi đọc MetaSave.json: {ex.Message}");
                    _cachedMeta = new MetaSaveData();
                }
            }
            else
            {
                _cachedMeta = new MetaSaveData();
            }

            _seenDialogueLookup = new HashSet<string>(_cachedMeta.seenDialogueIds);
            return _cachedMeta;
        }

        /// <summary>
        /// Ghi MetaSaveData ra ổ đĩa.
        /// </summary>
        public static void SaveMeta()
        {
            MetaSaveData meta = LoadMeta();
            try
            {
                string json = JsonUtility.ToJson(meta, true);
                File.WriteAllText(MetaSavePath, json);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveSystem] Lỗi khi lưu MetaSave.json: {ex.Message}");
            }
        }

        /// <summary>
        /// Kiểm tra đoạn thoại đã từng xem trước đây chưa (để bật nút Tua nhanh).
        /// </summary>
        public static bool HasSeenDialogue(string dialogueId)
        {
            if (string.IsNullOrEmpty(dialogueId)) return false;
            LoadMeta();
            return _seenDialogueLookup.Contains(dialogueId);
        }

        /// <summary>
        /// Đánh dấu một đoạn thoại là đã đọc và lưu vào MetaSave.json.
        /// </summary>
        public static void MarkDialogueSeen(string dialogueId)
        {
            if (string.IsNullOrEmpty(dialogueId)) return;

            MetaSaveData meta = LoadMeta();
            if (_seenDialogueLookup.Add(dialogueId))
            {
                meta.seenDialogueIds.Add(dialogueId);
                SaveMeta();
            }
        }

        /// <summary>
        /// Mở khóa 1 trong 5 kết thúc và tự động mở khóa tính năng Chọn Đêm theo GDD.
        /// </summary>
        public static void UnlockEnding(EndingType endingType)
        {
            if (endingType == EndingType.None) return;

            MetaSaveData meta = LoadMeta();
            bool changed = false;

            if (!meta.unlockedEndings.Contains(endingType))
            {
                meta.unlockedEndings.Add(endingType);
                changed = true;
            }

            if (!meta.nightSelectUnlocked)
            {
                meta.nightSelectUnlocked = true;
                changed = true;
            }

            if (changed)
            {
                SaveMeta();
            }
        }

        public static bool IsEndingUnlocked(EndingType endingType)
        {
            MetaSaveData meta = LoadMeta();
            return meta.unlockedEndings.Contains(endingType);
        }

        public static int GetUnlockedEndingCount()
        {
            return LoadMeta().unlockedEndings.Count;
        }

        public static bool IsNightSelectUnlocked()
        {
            return LoadMeta().nightSelectUnlocked;
        }
    }
}
