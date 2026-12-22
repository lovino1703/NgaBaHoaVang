#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using NgaBaHoaVang.Core;
using NgaBaHoaVang.Data;
using NgaBaHoaVang.UI;

namespace NgaBaHoaVang.Editor
{
    /// <summary>
    /// Công cụ Editor tự động cấu hình AudioImporter và gắn toàn bộ âm thanh trong Assets/_Game/Audio/
    /// (BGM/, Ambience/, SFX/) vào NightConfigSO, EndingDataSO, AudioManager.sfxLibrary và MainMenuController.
    /// Chạy lặp lại an toàn (idempotent) theo đúng bảng Audio_Cue_Sheet.md.
    /// </summary>
    public static class AudioAutoBindTool
    {
        private const string BgmDir = "Assets/_Game/Audio/BGM";
        private const string AmbienceDir = "Assets/_Game/Audio/Ambience";
        private const string SfxDir = "Assets/_Game/Audio/SFX";

        private const string NightsSoDir = "Assets/_Game/ScriptableObjects/Nights";
        private const string EndingsSoDir = "Assets/_Game/ScriptableObjects/Endings";
        private const string PrefabsDir = "Assets/_Game/Prefabs";
        private const string MainMenuScenePath = "Assets/_Game/Scenes/MainMenuScene.unity";
        private const string GameplayScenePath = "Assets/_Game/Scenes/GameplayScene.unity";

        private struct NightAudioSpec
        {
            public string BgmFile;
            public string AmbienceFile;
        }

        private static readonly Dictionary<int, NightAudioSpec> NightAudioMap = new Dictionary<int, NightAudioSpec>
        {
            { 1, new NightAudioSpec { BgmFile = "BGM_01_NightCalm",     AmbienceFile = "AMB_01_LightRainNight" } },
            { 2, new NightAudioSpec { BgmFile = "BGM_01_NightCalm",     AmbienceFile = "AMB_02_HeavyRainRiver" } },
            { 3, new NightAudioSpec { BgmFile = "BGM_02_NightTense",    AmbienceFile = "AMB_02_HeavyRainRiver" } },
            { 4, new NightAudioSpec { BgmFile = "BGM_03_NightApRam",    AmbienceFile = "AMB_03_StormApRam" } },
            { 5, new NightAudioSpec { BgmFile = "BGM_04_NightFullMoon", AmbienceFile = "AMB_04_FullMoonMist" } }
        };

        private static readonly Dictionary<EndingType, (string primary, string fallback)> EndingBgmMap =
            new Dictionary<EndingType, (string, string)>
            {
                { EndingType.DoKhongNguoi,    ("BGM_End01_DarkMist",      null) },
                { EndingType.KeTheMang,       ("BGM_End02_CursedDrum",    "BGM_End01_DarkMist") },
                { EndingType.VongLapChuaTron, ("BGM_End03_Bittersweet",   null) },
                { EndingType.CongLyChuaDu,    ("BGM_End03_Bittersweet",   null) },
                { EndingType.ChuyenDoBinhYen, ("BGM_End05_PeacefulFerry", null) }
            };

        // 7 key P0 đã gọi sẵn trong code + 9 key P1 mở rộng Bước 8 (khớp 100% Audio_Cue_Sheet.md)
        private static readonly (string key, string fileName, bool isP0)[] SfxCueSpecs =
        {
            // Nhóm P0
            ("wood_knock",      "SFX_01_WoodKnock",      true),
            ("ui_click",        "SFX_02_UiClick",        true),
            ("page_flip",       "SFX_03_PageFlip",       true),
            ("talisman_use",    "SFX_04_TalismanUse",    true),
            ("talisman_burn",   "SFX_05_TalismanBurn",   true),
            ("rice_scatter",    "SFX_06_RiceScatter",    true),
            ("liberate_chime",  "SFX_07_LiberateChime",  true),
            // Nhóm P1
            ("offer_serve",     "SFX_08_OfferServe",     false),
            ("exorcise_banish", "SFX_09_ExorciseBanish", false),
            ("duongkhi_loss",   "SFX_10_DuongKhiLoss",   false),
            ("lamp_flare",      "SFX_11_LampFlare",      false),
            ("clue_unlock",     "SFX_12_ClueUnlock",     false),
            ("shop_craft",      "SFX_13_ShopCraft",      false),
            ("boat_craft",      "SFX_14_BoatCraft",      false),
            ("evidence_drop",   "SFX_15_EvidenceDrop",   false),
            ("scapegoat_curse", "SFX_16_ScapegoatCurse", false)
        };

        [MenuItem("NgaBaHoaVang/8. Auto-Bind Audio Assets")]
        [MenuItem("Tools/Ngã Ba Hóa Vàng/Auto-Bind Audio Assets")]
        public static void AutoBindAllAudioAssets()
        {
            var boundLog = new List<string>();
            var missingLog = new List<string>();

            // 1. Cấu hình AudioImporter theo chuẩn Audio_Cue_Sheet.md (Streaming / CompressedInMemory / DecompressOnLoad)
            int reimportedCount = 0;
            reimportedCount += ConfigureAudioFolder(BgmDir, AudioClipLoadType.Streaming, AudioCompressionFormat.Vorbis, 0.7f);
            reimportedCount += ConfigureAudioFolder(AmbienceDir, AudioClipLoadType.CompressedInMemory, AudioCompressionFormat.Vorbis, 0.7f);
            reimportedCount += ConfigureAudioFolder(SfxDir, AudioClipLoadType.DecompressOnLoad, AudioCompressionFormat.PCM, 1f);
            if (reimportedCount > 0)
            {
                AssetDatabase.Refresh();
            }

            // 2. Quét danh mục AudioClip theo 3 thư mục (case-insensitive)
            var bgmClips = IndexAudioClipsInFolder(BgmDir);
            var ambClips = IndexAudioClipsInFolder(AmbienceDir);
            var sfxClips = IndexAudioClipsInFolder(SfxDir);

            // 3. Auto-bind 5 NightConfigSO
            int nightsBound = BindAllNightConfigs(bgmClips, ambClips, boundLog, missingLog);

            // 4. Auto-bind 5 EndingDataSO
            int endingsBound = BindAllEndings(bgmClips, boundLog, missingLog);

            // 5. Chuẩn bị danh sách SFX hiện có & MainMenu BGM
            var resolvedSfx = ResolveSfxLibrary(sfxClips, boundLog, missingLog);
            TryGetClip(bgmClips, "BGM_00_MainMenu", out AudioClip mainMenuBgm);
            if (mainMenuBgm != null)
            {
                boundLog.Add($"MainMenu BGM: {mainMenuBgm.name}");
            }
            else
            {
                Debug.LogWarning($"[AudioAutoBindTool] Thiếu nhạc nền Menu 'BGM_00_MainMenu' trong {BgmDir}.");
                missingLog.Add("BGM/BGM_00_MainMenu.ogg");
            }

            // 6. Gắn vào AudioManager trong Prefabs (nếu có) và tự lưu cả MainMenuScene lẫn GameplayScene
            int audioManagersUpdated = BindAudioManagersAndMainMenu(resolvedSfx, mainMenuBgm, out int scenesSaved);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            string headline =
                $"AudioImporter cập nhật: {reimportedCount} clip | " +
                $"NightConfig gắn audio: {nightsBound}/5 | Ending BGM: {endingsBound}/5 | " +
                $"SFX có file: {resolvedSfx.Count}/{SfxCueSpecs.Length} | AudioManager cập nhật: {audioManagersUpdated} | Scene đã lưu: {scenesSaved}";

            PrintSummaryToConsole(headline, boundLog, missingLog);

            EditorUtility.DisplayDialog(
                "Hoàn tất Auto-Bind Audio Assets!",
                $"{headline}\n\n" +
                $"- Số mục đã gắn: {boundLog.Count}\n" +
                $"- Số mục P1 tùy chọn chưa có file: {missingLog.Count}\n\n" +
                "Xem chi tiết trong Console. Bạn có thể bấm Play từ MainMenuScene để nghe thử ngay!",
                "OK");
        }

        // ============================================================
        // CẤU HÌNH AUDIO IMPORTER THEO KÊNH (BGM / AMBIENCE / SFX)
        // ============================================================

        private static int ConfigureAudioFolder(
            string folderPath,
            AudioClipLoadType loadType,
            AudioCompressionFormat compressionFormat,
            float quality)
        {
            if (!AssetDatabase.IsValidFolder(folderPath)) return 0;

            int updated = 0;
            string[] guids = AssetDatabase.FindAssets("t:AudioClip", new[] { folderPath });

            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (string guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    AudioImporter importer = AssetImporter.GetAtPath(path) as AudioImporter;
                    if (importer == null) continue;

                    AudioImporterSampleSettings settings = importer.defaultSampleSettings;
                    bool dirty = false;

                    if (settings.loadType != loadType)
                    {
                        settings.loadType = loadType;
                        dirty = true;
                    }

                    if (settings.compressionFormat != compressionFormat)
                    {
                        settings.compressionFormat = compressionFormat;
                        dirty = true;
                    }

                    if (compressionFormat == AudioCompressionFormat.Vorbis && !Mathf.Approximately(settings.quality, quality))
                    {
                        settings.quality = quality;
                        dirty = true;
                    }

                    if (dirty)
                    {
                        importer.defaultSampleSettings = settings;
                        importer.SaveAndReimport();
                        updated++;
                    }
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }

            return updated;
        }

        // ============================================================
        // BIND NIGHT CONFIGS & ENDINGS
        // ============================================================

        private static int BindAllNightConfigs(
            Dictionary<string, AudioClip> bgmClips,
            Dictionary<string, AudioClip> ambClips,
            List<string> boundLog,
            List<string> missingLog)
        {
            if (!AssetDatabase.IsValidFolder(NightsSoDir)) return 0;

            int nightsTouched = 0;
            string[] guids = AssetDatabase.FindAssets("t:NightConfigSO", new[] { NightsSoDir });

            foreach (string guid in guids)
            {
                NightConfigSO night = AssetDatabase.LoadAssetAtPath<NightConfigSO>(AssetDatabase.GUIDToAssetPath(guid));
                if (night == null || !NightAudioMap.TryGetValue(night.nightNumber, out NightAudioSpec spec)) continue;

                bool modified = false;
                bool hasAnyClip = false;

                if (TryGetClip(bgmClips, spec.BgmFile, out AudioClip bgm))
                {
                    if (night.bgmClip != bgm)
                    {
                        night.bgmClip = bgm;
                        modified = true;
                    }
                    hasAnyClip = true;
                    boundLog.Add($"NightConfig_0{night.nightNumber}.bgmClip ← {bgm.name}");
                }
                else
                {
                    Debug.LogWarning($"[AudioAutoBindTool] Thiếu BGM '{spec.BgmFile}' cho NightConfig_0{night.nightNumber}.");
                    missingLog.Add($"BGM/{spec.BgmFile}.ogg (Đêm {night.nightNumber})");
                }

                if (TryGetClip(ambClips, spec.AmbienceFile, out AudioClip amb))
                {
                    if (night.ambienceClip != amb)
                    {
                        night.ambienceClip = amb;
                        modified = true;
                    }
                    hasAnyClip = true;
                    boundLog.Add($"NightConfig_0{night.nightNumber}.ambienceClip ← {amb.name}");
                }
                else
                {
                    Debug.LogWarning($"[AudioAutoBindTool] Thiếu Ambience '{spec.AmbienceFile}' cho NightConfig_0{night.nightNumber}.");
                    missingLog.Add($"Ambience/{spec.AmbienceFile}.ogg (Đêm {night.nightNumber})");
                }

                if (modified)
                {
                    EditorUtility.SetDirty(night);
                }

                if (hasAnyClip)
                {
                    nightsTouched++;
                }
            }

            return nightsTouched;
        }

        private static int BindAllEndings(
            Dictionary<string, AudioClip> bgmClips,
            List<string> boundLog,
            List<string> missingLog)
        {
            if (!AssetDatabase.IsValidFolder(EndingsSoDir)) return 0;

            int endingsBound = 0;
            string[] guids = AssetDatabase.FindAssets("t:EndingDataSO", new[] { EndingsSoDir });

            foreach (string guid in guids)
            {
                EndingDataSO ending = AssetDatabase.LoadAssetAtPath<EndingDataSO>(AssetDatabase.GUIDToAssetPath(guid));
                if (ending == null || !EndingBgmMap.TryGetValue(ending.endingType, out var spec)) continue;

                AudioClip clip = null;
                if (!TryGetClip(bgmClips, spec.primary, out clip) && !string.IsNullOrEmpty(spec.fallback))
                {
                    TryGetClip(bgmClips, spec.fallback, out clip);
                }

                if (clip != null)
                {
                    if (ending.endingBgm != clip)
                    {
                        ending.endingBgm = clip;
                        EditorUtility.SetDirty(ending);
                    }
                    endingsBound++;
                    boundLog.Add($"Ending [{ending.endingType}].endingBgm ← {clip.name}");
                }
                else
                {
                    Debug.LogWarning($"[AudioAutoBindTool] Thiếu nhạc Ending '{spec.primary}' cho {ending.endingType}.");
                    missingLog.Add($"BGM/{spec.primary}.ogg ({ending.endingType})");
                }
            }

            return endingsBound;
        }

        // ============================================================
        // BIND SFX LIBRARY VÀO AUDIO MANAGER & MAIN MENU BGM
        // ============================================================

        private static List<(string key, AudioClip clip)> ResolveSfxLibrary(
            Dictionary<string, AudioClip> sfxClips,
            List<string> boundLog,
            List<string> missingLog)
        {
            var resolved = new List<(string key, AudioClip clip)>();

            foreach (var spec in SfxCueSpecs)
            {
                if (TryGetClip(sfxClips, spec.fileName, out AudioClip clip))
                {
                    resolved.Add((spec.key, clip));
                    boundLog.Add($"SFX [{spec.key}] ← {clip.name}");
                }
                else
                {
                    string tier = spec.isP0 ? "P0" : "P1";
                    if (spec.isP0)
                    {
                        Debug.LogWarning($"[AudioAutoBindTool] Thiếu SFX [{tier}] '{spec.fileName}.wav' (key: {spec.key}) trong {SfxDir}.");
                    }
                    missingLog.Add($"SFX/{spec.fileName}.wav [{tier} — key: {spec.key}]");
                }
            }

            return resolved;
        }

        private static int BindAudioManagersAndMainMenu(
            List<(string key, AudioClip clip)> resolvedSfx,
            AudioClip mainMenuBgm,
            out int scenesSaved)
        {
            int updatedCount = 0;
            scenesSaved = 0;

            // 1. Cập nhật mọi Prefab chứa AudioManager trong Assets/_Game/Prefabs/ (nếu có)
            if (AssetDatabase.IsValidFolder(PrefabsDir))
            {
                string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { PrefabsDir });
                foreach (string guid in prefabGuids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    if (prefab == null) continue;

                    AudioManager am = prefab.GetComponentInChildren<AudioManager>(true);
                    if (am != null && ApplySfxLibraryToAudioManager(am, resolvedSfx))
                    {
                        EditorUtility.SetDirty(am);
                        EditorUtility.SetDirty(prefab);
                        updatedCount++;
                    }
                }
            }

            // 2. Bảo vệ nếu người dùng đang sửa dở Scene hiện tại chưa lưu
            Scene initialScene = SceneManager.GetActiveScene();
            string originalScenePath = initialScene.IsValid() ? initialScene.path : string.Empty;
            if (initialScene.isDirty && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                Debug.LogWarning("[AudioAutoBindTool] Đã hủy cập nhật Audio vào Scene vì Scene hiện tại chưa lưu.");
                return updatedCount;
            }

            // 3. Tự cập nhật & tự lưu sạch cả MainMenuScene.unity lẫn GameplayScene.unity
            string[] targetScenes = { MainMenuScenePath, GameplayScenePath };
            bool switchedScene = false;

            foreach (string scenePath in targetScenes)
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null && !File.Exists(scenePath))
                {
                    Debug.LogWarning($"[AudioAutoBindTool] Không tìm thấy scene: {scenePath}");
                    continue;
                }

                // Luôn lấy lại activeScene hiện tại (tránh dùng handle scene cũ đã bị unload sau OpenSceneMode.Single)
                Scene currentActive = SceneManager.GetActiveScene();
                Scene target;
                if (currentActive.IsValid() &&
                    currentActive.isLoaded &&
                    string.Equals(scenePath, currentActive.path, StringComparison.OrdinalIgnoreCase))
                {
                    target = currentActive;
                }
                else
                {
                    target = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                    switchedScene = true;
                }

                if (ApplyAudioToScene(target, resolvedSfx, mainMenuBgm, ref updatedCount))
                {
                    EditorSceneManager.MarkSceneDirty(target);
                    if (EditorSceneManager.SaveScene(target))
                    {
                        scenesSaved++;
                    }
                }
            }

            // 4. Mở lại đúng Scene người dùng đang mở ban đầu
            if (switchedScene && !string.IsNullOrEmpty(originalScenePath))
            {
                Scene nowActive = SceneManager.GetActiveScene();
                if (!string.Equals(nowActive.path, originalScenePath, StringComparison.OrdinalIgnoreCase) &&
                    (AssetDatabase.LoadAssetAtPath<SceneAsset>(originalScenePath) != null || File.Exists(originalScenePath)))
                {
                    EditorSceneManager.OpenScene(originalScenePath, OpenSceneMode.Single);
                }
            }

            return updatedCount;
        }

        private static bool ApplyAudioToScene(
            Scene scene,
            List<(string key, AudioClip clip)> resolvedSfx,
            AudioClip mainMenuBgm,
            ref int audioManagersUpdated)
        {
            if (!scene.IsValid() || !scene.isLoaded) return false;

            bool modified = false;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (AudioManager am in root.GetComponentsInChildren<AudioManager>(true))
                {
                    if (ApplySfxLibraryToAudioManager(am, resolvedSfx))
                    {
                        EditorUtility.SetDirty(am);
                        audioManagersUpdated++;
                        modified = true;
                    }
                }

                if (mainMenuBgm != null)
                {
                    foreach (MainMenuController menu in root.GetComponentsInChildren<MainMenuController>(true))
                    {
                        SerializedObject so = new SerializedObject(menu);
                        SerializedProperty bgmProp = so.FindProperty("mainMenuBgm");
                        if (bgmProp != null && bgmProp.objectReferenceValue != mainMenuBgm)
                        {
                            bgmProp.objectReferenceValue = mainMenuBgm;
                            so.ApplyModifiedPropertiesWithoutUndo();
                            EditorUtility.SetDirty(menu);
                            modified = true;
                        }
                    }
                }
            }

            return modified;
        }

        private static bool ApplySfxLibraryToAudioManager(AudioManager am, List<(string key, AudioClip clip)> resolvedSfx)
        {
            if (am == null || resolvedSfx == null || resolvedSfx.Count == 0) return false;

            SerializedObject so = new SerializedObject(am);
            SerializedProperty listProp = so.FindProperty("sfxLibrary");
            if (listProp == null || !listProp.isArray) return false;

            bool changed = false;
            foreach (var item in resolvedSfx)
            {
                int existingIndex = -1;
                for (int i = 0; i < listProp.arraySize; i++)
                {
                    SerializedProperty elem = listProp.GetArrayElementAtIndex(i);
                    SerializedProperty keyProp = elem.FindPropertyRelative("key");
                    if (keyProp != null && string.Equals(keyProp.stringValue, item.key, StringComparison.OrdinalIgnoreCase))
                    {
                        existingIndex = i;
                        break;
                    }
                }

                if (existingIndex >= 0)
                {
                    SerializedProperty elem = listProp.GetArrayElementAtIndex(existingIndex);
                    SerializedProperty clipProp = elem.FindPropertyRelative("clip");
                    if (clipProp.objectReferenceValue != item.clip)
                    {
                        clipProp.objectReferenceValue = item.clip;
                        changed = true;
                    }
                }
                else
                {
                    int newIdx = listProp.arraySize;
                    listProp.InsertArrayElementAtIndex(newIdx);
                    SerializedProperty elem = listProp.GetArrayElementAtIndex(newIdx);
                    elem.FindPropertyRelative("key").stringValue = item.key;
                    elem.FindPropertyRelative("clip").objectReferenceValue = item.clip;
                    changed = true;
                }
            }

            if (changed)
            {
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            return changed;
        }

        // ============================================================
        // HÀM HỖ TRỢ QUÉT CLIP & IN TỔNG KẾT
        // ============================================================

        private static Dictionary<string, AudioClip> IndexAudioClipsInFolder(string folderPath)
        {
            var map = new Dictionary<string, AudioClip>(StringComparer.OrdinalIgnoreCase);
            if (!AssetDatabase.IsValidFolder(folderPath)) return map;

            string[] guids = AssetDatabase.FindAssets("t:AudioClip", new[] { folderPath });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                if (clip == null) continue;

                string fileKey = Path.GetFileNameWithoutExtension(path);
                if (!string.IsNullOrEmpty(fileKey) && !map.ContainsKey(fileKey))
                {
                    map[fileKey] = clip;
                }
            }

            return map;
        }

        private static bool TryGetClip(Dictionary<string, AudioClip> index, string fileName, out AudioClip clip)
        {
            if (index != null && !string.IsNullOrEmpty(fileName) && index.TryGetValue(fileName, out clip) && clip != null)
            {
                return true;
            }
            clip = null;
            return false;
        }

        private static void PrintSummaryToConsole(string headline, List<string> boundLog, List<string> missingLog)
        {
            var sb = new StringBuilder();
            sb.AppendLine("========== [AudioAutoBindTool] AUTO-BIND AUDIO ASSETS ==========");
            sb.AppendLine(headline);
            sb.AppendLine($"• Đã gắn ({boundLog.Count}):");
            foreach (string item in boundLog)
            {
                sb.AppendLine($"   + {item}");
            }

            if (missingLog.Count > 0)
            {
                sb.AppendLine($"• Còn thiếu ({missingLog.Count}) — đã giữ nguyên clip hiện tại:");
                foreach (string miss in missingLog)
                {
                    sb.AppendLine($"   - {miss}");
                }
            }
            else
            {
                sb.AppendLine("• Đã đủ 100% file Audio theo Audio_Cue_Sheet.md!");
            }

            Debug.Log(sb.ToString());
        }
    }
}
#endif
