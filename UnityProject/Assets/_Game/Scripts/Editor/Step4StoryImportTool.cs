#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using NgaBaHoaVang.Data;

namespace NgaBaHoaVang.Editor
{
    /// <summary>
    /// Công cụ Editor cho Bước 4: Đọc & phân tích trực tiếp toàn bộ kịch bản đã duyệt trong docs/story/
    /// (Night1_Customers.md → Night5_Customers.md và Endings.md) để sinh trọn bộ ScriptableObject chuẩn
    /// (CustomerDataSO, LedgerEntrySO, NightConfigSO, EndingDataSO) và gắn vào GameDatabase.asset.
    /// Không hardcode lời thoại vào C#; tự bỏ qua kèm cảnh báo nếu file nào chưa tạo.
    /// Chạy từ menu: NgaBaHoaVang -> 4. Nap Kich Ban Dem 1-5 & 5 Ending (SO tu docs/story).
    /// </summary>
    public static class Step4StoryImportTool
    {
        private const string SoRoot = "Assets/_Game/ScriptableObjects";
        private const string DatabasePath = "Assets/_Game/ScriptableObjects/GameDatabase.asset";
        private const string PlaceholderArtDir = "Assets/_Game/Art/UI/GeneratedPlaceholders";
        private const string EndingsStoryFile = "Endings.md";

        private static readonly string[] ApprovedStoryFiles =
        {
            "Night1_Customers.md",
            "Night2_Customers.md",
            "Night3_Customers.md",
            "Night4_Customers.md",
            "Night5_Customers.md"
        };

        private enum DialogueSection
        {
            None,
            Intro,
            EpKhai,
            TroGao,
            OutcomeCorrect,
            OutcomeWrong,
            OutcomeRefuse,
            OutcomeExorcise,
            OutcomeLiberate,
            OutcomeScapegoat,
            OutcomeUnexposedSpecial
        }

        [MenuItem("NgaBaHoaVang/4. Nap Kich Ban Dem 1-5 & 5 Ending (SO tu docs/story)")]
        public static void ImportApprovedNightsFromMarkdown()
        {
            string storyDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "docs", "story"));
            if (!Directory.Exists(storyDir))
            {
                EditorUtility.DisplayDialog(
                    "Không tìm thấy thư mục docs/story",
                    $"Không tìm thấy đường dẫn:\n{storyDir}",
                    "OK");
                return;
            }

            GameDatabaseSO db = AssetDatabase.LoadAssetAtPath<GameDatabaseSO>(DatabasePath);
            if (db == null)
            {
                EditorUtility.DisplayDialog(
                    "Chưa có GameDatabase.asset",
                    "Hãy chạy menu 'NgaBaHoaVang -> 3. Cap nhat Buoc 3 (Khay Bua & Cua Hang)' trước để tạo GameDatabase, 6 Lá Bùa và 5 Món Lễ.",
                    "OK");
                return;
            }

            // Nạp tra cứu Món Lễ, Lá Bùa, Sổ Hóa Vàng, Khách hàng hiện có và Sprite placeholder
            SyncTalismanBalance(db);
            var offeringById = BuildOfferingLookup(db);
            var ledgerByAssetFile = BuildLedgerLookup(db);
            var existingCustomerById = BuildCustomerLookupById(db);
            var sprites = LoadPlaceholderSprites();

            int totalCustomersImported = 0;
            int totalLedgersImported = 0;
            var importedNights = new List<NightConfigSO>();
            var skippedFiles = new List<string>();

            foreach (string fileName in ApprovedStoryFiles)
            {
                string fullPath = Path.Combine(storyDir, fileName);
                if (!File.Exists(fullPath))
                {
                    skippedFiles.Add(fileName);
                    Debug.LogWarning($"[Step4StoryImportTool] Bỏ qua vì chưa có file: {fullPath}");
                    continue;
                }

                string markdown = File.ReadAllText(fullPath);
                NightConfigSO nightConfig = ParseAndImportNightMarkdown(
                    markdown,
                    db,
                    offeringById,
                    ledgerByAssetFile,
                    existingCustomerById,
                    sprites,
                    out int customerCount,
                    out int ledgerCount);

                if (nightConfig != null)
                {
                    importedNights.Add(nightConfig);
                    totalCustomersImported += customerCount;
                    totalLedgersImported += ledgerCount;
                }
            }

            // Nạp kịch bản 5 Ending từ Endings.md (bảo toàn Sprite CG & BGM hiện có)
            int totalEndingSlides = 0;
            List<EndingDataSO> importedEndings = ImportEndingsFromMarkdown(storyDir, out totalEndingSlides);
            if (importedEndings.Count > 0)
            {
                MergeEndingsIntoDatabase(db, importedEndings);
            }

            // Cập nhật GameDatabase.asset (giữ nguyên Talismans, Offerings và các đêm khác nếu có)
            MergeNightsIntoDatabase(db, importedNights);
            MergeLedgersIntoDatabase(db, ledgerByAssetFile.Values);

            EditorUtility.SetDirty(db);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            string nightRangeLabel = importedNights.Count > 0
                ? $"NightConfig_{importedNights[0].nightNumber:00} → NightConfig_{importedNights[importedNights.Count - 1].nightNumber:00}"
                : "Không có đêm nào";
            string skippedNote = skippedFiles.Count > 0
                ? $"- Đã bỏ qua (chưa có file): {string.Join(", ", skippedFiles)}\n"
                : string.Empty;
            string endingsNote = importedEndings.Count > 0
                ? $"- Đã cập nhật {importedEndings.Count} EndingDataSO ({totalEndingSlides} slide CG, giữ nguyên sprite/BGM hiện có).\n"
                : "- Giữ nguyên EndingDataSO hiện có trong GameDatabase.asset.\n";

            EditorUtility.DisplayDialog(
                "Hoàn tất nạp kịch bản từ docs/story!",
                $"Đã nạp trực tiếp từ docs/story/ vào ScriptableObjects:\n" +
                $"- Số đêm đã cập nhật: {importedNights.Count} ({nightRangeLabel})\n" +
                skippedNote +
                $"- Tổng số khách đã nạp: {totalCustomersImported} CustomerDataSO (đủ nhánh thoại + dẫn chuyện)\n" +
                $"- Tổng số trang Sổ Hóa Vàng: {ledgerByAssetFile.Count} LedgerEntrySO (mới/cập nhật: {totalLedgersImported})\n" +
                endingsNote +
                $"\nBạn có thể bấm Play từ MainMenuScene hoặc GameplayScene để chơi thử ngay!",
                "OK");
        }

        // ============================================================
        // PHÂN TÍCH 1 FILE KỊCH BẢN ĐÊM (MARKDOWN -> SCRIPTABLEOBJECTS)
        // ============================================================

        private static NightConfigSO ParseAndImportNightMarkdown(
            string markdown,
            GameDatabaseSO db,
            Dictionary<string, OfferingDataSO> offeringById,
            Dictionary<string, LedgerEntrySO> ledgerByAssetFile,
            Dictionary<string, CustomerDataSO> existingCustomerById,
            PlaceholderSpriteSet sprites,
            out int customerCount,
            out int ledgerCount)
        {
            customerCount = 0;
            ledgerCount = 0;

            string normalized = markdown.Replace("\r\n", "\n");
            string[] lines = normalized.Split('\n');

            // 1. Thông số NightConfig cơ bản từ mục 1.1
            int nightNumber = ExtractInt(normalized, @"\*\*Đêm số:\*\*\s*`(\d+)`", 1);
            string lunarDate = ExtractGroup(normalized, @"\*\*Ngày âm:\*\*\s*`([^`]+)`", $"1{nightNumber}/7 Âm lịch");
            string nightTitle = ExtractGroup(normalized, @"\*\*Tiêu đề:\*\*\s*`([^`]+)`", $"Đêm {nightNumber}");
            string objectiveHint = CleanInlineMarkdown(ExtractGroup(normalized, @"\*\*Mục tiêu đêm \(`nightObjectiveHint`\):\*\*\s*(.+)", ""));
            float rainIntensity = ExtractFloat(normalized, @"rainIntensity\s*=\s*([0-9]+(?:\.[0-9]+)?)", 0.25f);

            // 2. Nạp bảng tổng hợp nhanh (mục 2) để lấy tên hiển thị viết hoa chuẩn tiếng Việt
            var displayNameLookup = ParseSummaryTableDisplayNames(lines);

            // 3. Nạp các trang Sổ Hóa Vàng (LedgerEntrySO)
            List<LedgerEntrySO> autoUnlockLedgers = ParseLedgerEntriesSection(lines, nightNumber, ledgerByAssetFile, out ledgerCount);

            // 4. Nạp hội thoại mở đầu đêm (nightIntroDialogues) & biến thể dẫn chuyện theo cờ (nếu có, vd: Đêm 5)
            List<DialogueLineData> nightIntroDialogues = ParseNightIntroSection(
                lines,
                nightNumber,
                out List<DialogueLineData> craftedBoatIntroDialogues,
                out List<DialogueLineData> scapegoatRitualIntroDialogues);

            // 5. Tách & nạp từng hồ sơ khách hàng (mục 3: "### KHÁCH ...")
            List<CustomerDataSO> customers = ParseCustomersSection(
                lines,
                nightNumber,
                displayNameLookup,
                offeringById,
                ledgerByAssetFile,
                existingCustomerById,
                sprites);
            customerCount = customers.Count;

            // 6. Tạo/cập nhật NightConfigSO
            string nightAssetPath = $"{SoRoot}/Nights/NightConfig_{nightNumber:00}.asset";
            NightConfigSO nightConfig = CreateOrLoadAsset<NightConfigSO>(nightAssetPath);
            nightConfig.nightNumber = nightNumber;
            nightConfig.lunarDateLabel = lunarDate;
            nightConfig.nightTitle = nightTitle;
            nightConfig.nightObjectiveHint = objectiveHint;
            nightConfig.rainIntensity = Mathf.Clamp01(rainIntensity);
            nightConfig.ambientLightIntensity = Mathf.Lerp(0.55f, 0.38f, (nightNumber - 1) / 4f);
            nightConfig.oilLampIntensity = 1.25f;
            nightConfig.hasInterNightShop = nightNumber < 5;
            nightConfig.shopTalismans = db.talismans != null ? new List<TalismanDataSO>(db.talismans) : new List<TalismanDataSO>();
            nightConfig.nightIntroDialogues = nightIntroDialogues;
            nightConfig.craftedBoatIntroDialogues = craftedBoatIntroDialogues;
            nightConfig.scapegoatRitualIntroDialogues = scapegoatRitualIntroDialogues;
            nightConfig.customers = customers;
            nightConfig.autoUnlockLedgerEntries = autoUnlockLedgers;

            EditorUtility.SetDirty(nightConfig);
            Debug.Log($"[Step4StoryImportTool] Đêm {nightNumber} ({nightTitle}): nạp {customers.Count} khách, {nightIntroDialogues.Count} thoại mở đầu, {autoUnlockLedgers.Count} sổ tự mở.");
            return nightConfig;
        }

        private static Dictionary<string, string> ParseSummaryTableDisplayNames(string[] lines)
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            Regex rowRegex = new Regex(@"^\|\s*\d+\s*\|\s*`([^`]+)`\s*\|\s*([^|]+)\|");

            foreach (string rawLine in lines)
            {
                Match m = rowRegex.Match(rawLine);
                if (!m.Success) continue;

                string id = m.Groups[1].Value.Trim();
                string rawName = m.Groups[2].Value.Trim();

                // Loại bỏ chú thích spoiler/thiết kế và dấu ngoặc kép (tránh lộ twist ở "Chú Bảy" Đêm 2 & "Ông Nội" Đêm 3)
                rawName = Regex.Replace(rawName, @"\*?\(Khách Đặc Biệt\)\*?", "", RegexOptions.IgnoreCase);
                rawName = Regex.Replace(rawName, @"\*?\(Ác linh giả dạng\)\*?", "", RegexOptions.IgnoreCase);
                rawName = rawName.Replace("**", "").Replace("*", "").Replace("\"", "").Trim();
                rawName = Regex.Replace(rawName, @"\s{2,}", " ");

                if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(rawName))
                {
                    map[id] = rawName;
                }
            }

            return map;
        }

        private static List<DialogueLineData> ParseNightIntroSection(
            string[] lines,
            int nightNumber,
            out List<DialogueLineData> craftedBoatIntros,
            out List<DialogueLineData> scapegoatRitualIntros)
        {
            var result = new List<DialogueLineData>();
            craftedBoatIntros = new List<DialogueLineData>();
            scapegoatRitualIntros = new List<DialogueLineData>();

            bool inSection = false;
            Regex introLineRegex = new Regex(@"^\s*\d+\.\s*`([^`]+)`\s*—\s*\*\*(.+?):\*\*\s*(.+)$");
            Regex craftedNoteRegex = new Regex(@"^>\s*-\s*\*Nếu\s*`HasCraftedOffering\s*==\s*true`:\*\s*(.+)$", RegexOptions.IgnoreCase);
            Regex scapegoatNoteRegex = new Regex(@"^>\s*-\s*\*Nếu\s*`DidScapegoatRitual\s*==\s*true`:\*\s*(.+)$", RegexOptions.IgnoreCase);

            foreach (string rawLine in lines)
            {
                string trimmed = rawLine.Trim();
                if (trimmed.StartsWith("### ") && trimmed.IndexOf("nightIntroDialogues", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    inSection = true;
                    continue;
                }

                if (inSection && (trimmed.StartsWith("### ") || trimmed.StartsWith("## ") || trimmed == "---"))
                {
                    break;
                }

                if (!inSection) continue;

                Match m = introLineRegex.Match(trimmed);
                if (m.Success)
                {
                    string id = m.Groups[1].Value.Trim();
                    string speaker = m.Groups[2].Value.Trim();
                    string text = CleanDialogueText(m.Groups[3].Value.Trim(), false);
                    result.Add(new DialogueLineData
                    {
                        dialogueId = id,
                        speakerName = speaker,
                        text = text
                    });
                    continue;
                }

                Match cm = craftedNoteRegex.Match(trimmed);
                if (cm.Success)
                {
                    string narrText = CleanDialogueText(cm.Groups[1].Value.Trim(), false);
                    if (!narrText.StartsWith("<i>")) narrText = $"<i>{narrText}</i>";
                    craftedBoatIntros.Add(new DialogueLineData
                    {
                        dialogueId = $"n{nightNumber}_intro_crafted",
                        speakerName = string.Empty,
                        text = narrText
                    });
                    continue;
                }

                Match sm = scapegoatNoteRegex.Match(trimmed);
                if (sm.Success)
                {
                    string narrText = CleanDialogueText(sm.Groups[1].Value.Trim(), false);
                    if (!narrText.StartsWith("<i>")) narrText = $"<i>{narrText}</i>";
                    scapegoatRitualIntros.Add(new DialogueLineData
                    {
                        dialogueId = $"n{nightNumber}_intro_scapegoat",
                        speakerName = string.Empty,
                        text = narrText
                    });
                }
            }

            return result;
        }

        private static List<LedgerEntrySO> ParseLedgerEntriesSection(
            string[] lines,
            int nightNumber,
            Dictionary<string, LedgerEntrySO> ledgerByAssetFile,
            out int touchedCount)
        {
            touchedCount = 0;
            var autoUnlockList = new List<LedgerEntrySO>();
            bool inSection = false;

            // Định dạng bảng ở Đêm 2 & Đêm 3:
            // | `Ledger_06_BuaTroGao.asset` (`sign_n2_trogao`) | `YinYangSigns` | Tự mở đầu Đêm 2 (`autoUnlockLedgerEntries`) | **Tiêu đề:** Nội dung |
            Regex tableRowRegex = new Regex(
                @"^\|\s*`(Ledger_[^`]+\.asset)`\s*\(`([^`]+)`\)\s*\|\s*`([^`]+)`\s*\|\s*([^|]+)\|\s*(.+)\|$");

            // Định dạng danh sách gạch đầu dòng ở Đêm 1:
            // - `Ledger_05_LoiDonBenCu.asset` (`journal_bencu_rumor` — `JournalAndEvidence`, ...): Nội dung
            Regex bulletRegex = new Regex(
                @"^-\s*`(Ledger_[^`]+\.asset)`\s*\(`([^`]+)`\s*—\s*`([^`]+)`([^)]*)\):\s*(.+)$");

            foreach (string rawLine in lines)
            {
                string trimmed = rawLine.Trim();
                if (trimmed.StartsWith("### ") && trimmed.IndexOf("LedgerEntrySO", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    inSection = true;
                    continue;
                }

                if (inSection && (trimmed.StartsWith("### ") || trimmed.StartsWith("## ") || trimmed == "---"))
                {
                    break;
                }

                if (!inSection) continue;

                Match tm = tableRowRegex.Match(trimmed);
                if (tm.Success)
                {
                    string assetFile = tm.Groups[1].Value.Trim();
                    string entryId = tm.Groups[2].Value.Trim();
                    LedgerTabType tab = ParseEnum(tm.Groups[3].Value.Trim(), LedgerTabType.JournalAndEvidence);
                    string condition = tm.Groups[4].Value.Trim();
                    string rawBody = tm.Groups[5].Value.Trim();

                    ExtractLedgerTitleAndBody(rawBody, entryId, out string title, out string content, out string epKhaiBonus);

                    LedgerEntrySO entry = CreateOrLoadAsset<LedgerEntrySO>($"{SoRoot}/Ledger/{assetFile}");
                    entry.entryId = entryId;
                    entry.tabType = tab;
                    entry.title = title;
                    entry.content = content;
                    entry.epKhaiBonusContent = epKhaiBonus;
                    entry.unlockNight = nightNumber;
                    entry.unlockedByDefault = condition.IndexOf("mở sẵn", StringComparison.OrdinalIgnoreCase) >= 0;
                    EditorUtility.SetDirty(entry);

                    ledgerByAssetFile[assetFile] = entry;
                    touchedCount++;

                    if (condition.IndexOf("autoUnlockLedgerEntries", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        autoUnlockList.Add(entry);
                    }
                    continue;
                }

                Match bm = bulletRegex.Match(trimmed);
                if (bm.Success)
                {
                    string assetFile = bm.Groups[1].Value.Trim();
                    string entryId = bm.Groups[2].Value.Trim();
                    LedgerTabType tab = ParseEnum(bm.Groups[3].Value.Trim(), LedgerTabType.JournalAndEvidence);
                    string extra = bm.Groups[4].Value.Trim();
                    string summaryText = bm.Groups[5].Value.Trim();

                    // Đêm 1 giữ nguyên nội dung chi tiết đã có sẵn trong Ledger_01..05 nếu file đã tồn tại; chỉ tạo mới nếu thiếu
                    string fullAssetPath = $"{SoRoot}/Ledger/{assetFile}";
                    LedgerEntrySO existing = AssetDatabase.LoadAssetAtPath<LedgerEntrySO>(fullAssetPath);
                    if (existing != null)
                    {
                        ledgerByAssetFile[assetFile] = existing;
                    }
                    else
                    {
                        LedgerEntrySO created = CreateOrLoadAsset<LedgerEntrySO>(fullAssetPath);
                        created.entryId = entryId;
                        created.tabType = tab;
                        created.title = entryId;
                        created.content = CleanInlineMarkdown(summaryText);
                        created.unlockNight = nightNumber;
                        created.unlockedByDefault = extra.IndexOf("mở sẵn", StringComparison.OrdinalIgnoreCase) >= 0;
                        EditorUtility.SetDirty(created);
                        ledgerByAssetFile[assetFile] = created;
                        touchedCount++;
                    }
                }
            }

            return autoUnlockList;
        }

        private static List<CustomerDataSO> ParseCustomersSection(
            string[] lines,
            int nightNumber,
            Dictionary<string, string> displayNameLookup,
            Dictionary<string, OfferingDataSO> offeringById,
            Dictionary<string, LedgerEntrySO> ledgerByAssetFile,
            Dictionary<string, CustomerDataSO> existingCustomerById,
            PlaceholderSpriteSet sprites)
        {
            var customers = new List<CustomerDataSO>();
            Regex customerHeaderRegex = new Regex(@"^###\s+KHÁCH\s+(\d+)\s+\(`([^`]+)`\)\s+—\s+(.+)$");

            int currentStart = -1;
            string currentId = null;
            string currentRawHeaderName = null;

            for (int i = 0; i <= lines.Length; i++)
            {
                bool isEnd = i == lines.Length;
                Match headerMatch = !isEnd ? customerHeaderRegex.Match(lines[i].Trim()) : Match.Empty;
                bool isMajorSectionBreak = !isEnd && lines[i].Trim().StartsWith("## 4.");

                if (currentStart >= 0 && (isEnd || headerMatch.Success || isMajorSectionBreak))
                {
                    CustomerDataSO parsed = ParseSingleCustomerBlock(
                        lines,
                        currentStart,
                        i,
                        nightNumber,
                        currentId,
                        currentRawHeaderName,
                        displayNameLookup,
                        offeringById,
                        ledgerByAssetFile,
                        existingCustomerById,
                        sprites);

                    if (parsed != null)
                    {
                        customers.Add(parsed);
                    }

                    currentStart = -1;
                }

                if (headerMatch.Success)
                {
                    currentStart = i;
                    currentId = headerMatch.Groups[2].Value.Trim();
                    currentRawHeaderName = headerMatch.Groups[3].Value.Trim();
                }
            }

            return customers;
        }

        private static CustomerDataSO ParseSingleCustomerBlock(
            string[] lines,
            int startLine,
            int endLine,
            int nightNumber,
            string customerId,
            string rawHeaderName,
            Dictionary<string, string> displayNameLookup,
            Dictionary<string, OfferingDataSO> offeringById,
            Dictionary<string, LedgerEntrySO> ledgerByAssetFile,
            Dictionary<string, CustomerDataSO> existingCustomerById,
            PlaceholderSpriteSet sprites)
        {
            string blockText = string.Join("\n", lines, startLine, endLine - startLine);

            string assetFileName = ExtractGroup(blockText, @"\*\*File SO[^:]*:\*\*\s*`([^`]+\.asset)`", $"N{nightNumber}_{customerId}.asset");
            CustomerType customerType = ParseEnum(ExtractGroup(blockText, @"\*\*Loại khách:\*\*\s*`([^`]+)`", "LivingNormal"), CustomerType.LivingNormal);

            string displayName = displayNameLookup.TryGetValue(customerId, out string tableName) && !string.IsNullOrEmpty(tableName)
                ? tableName
                : Regex.Replace(rawHeaderName, @"\*?\([^)]*\)\*?", "").Replace("\"", "").Trim();

            string appearanceNote = CleanInlineMarkdown(ExtractGroup(blockText, @"\*\*Ngoại hình \(`appearanceNote`\):\*\*\s*(.+)", ""));

            // Vật phẩm trên quầy
            string counterItemName = "";
            string counterItemDesc = "";
            Match itemMatch = Regex.Match(blockText, @"\*\*Vật phẩm trên quầy:\*\*\s*\*\*(.+?)\*\*\s*—\s*(.+)");
            if (itemMatch.Success)
            {
                counterItemName = itemMatch.Groups[1].Value.Trim();
                counterItemDesc = CleanInlineMarkdown(itemMatch.Groups[2].Value.Trim());
            }

            // Manh mối ẩn (HiddenClueData)
            string clueId = ExtractGroup(blockText, @"`clueId`:\s*`([^`]+)`", $"{customerId}_clue");
            bool clueOnCounterItem = ExtractGroup(blockText, @"`isOnCounterItem`:\s*`(true|false)`", "false")
                .Equals("true", StringComparison.OrdinalIgnoreCase);
            string clueTitle = CleanInlineMarkdown(ExtractGroup(blockText, @"`clueTitle`:\s*\*\*(.+?)\*\*", ""));
            string clueDesc = CleanInlineMarkdown(ExtractGroup(blockText, @"`clueDescription`:\s*(.+)", ""));

            // Soi Bóng
            ShadowType shadowType = ShadowType.Normal;
            string shadowDesc = "";
            Match shadowMatch = Regex.Match(blockText, @"\|\s*\*\*Soi Bóng\*\*\s*\|\s*`([^`]+)`\s*—\s*""(.+?)""");
            if (shadowMatch.Success)
            {
                shadowType = ParseEnum(shadowMatch.Groups[1].Value.Trim(), ShadowType.Normal);
                shadowDesc = CleanInlineMarkdown(shadowMatch.Groups[2].Value.Trim());
            }

            // Cờ Ép Khai & Tro Gạo
            bool epKhaiRevealsPortrait = Regex.IsMatch(blockText, @"\|\s*\*\*Ép Khai\*\*[^\n]*`useRevealedPortrait\s*=\s*true`");
            bool troGaoExposes = Regex.IsMatch(blockText, @"`troGaoExposesCustomer\s*=\s*true`");
            bool troGaoScares = Regex.IsMatch(blockText, @"`troGaoScaresCustomer\s*=\s*true`");
            bool troGaoRevealsPortrait = troGaoExposes || Regex.IsMatch(blockText, @"\|\s*\*\*Tro Gạo\*\*[^\n]*`useRevealedPortrait\s*=\s*true`");

            // Cờ sự kiện đặc biệt
            bool isNight3Special = blockText.IndexOf("isNight3SpecialGuest", StringComparison.OrdinalIgnoreCase) >= 0;
            bool isNight4Culprit = blockText.IndexOf("isNight4Culprit", StringComparison.OrdinalIgnoreCase) >= 0;
            bool isNight5Ferry = customerType == CustomerType.FerrySpirit ||
                                 blockText.IndexOf("isNight5FerrySpirit", StringComparison.OrdinalIgnoreCase) >= 0;

            // Quyết định đúng, Thưởng, Phạt
            var correctActions = new List<DecisionAction>();
            OfferingDataSO requiredOffering = null;
            int huongHoaReward = 15;
            int noTalismanBonus = 5;
            int wrongPenalty = 1;

            Match decisionLineMatch = Regex.Match(blockText, @"-\s*\*\*Quyết định đúng:\*\*\s*(.+)");
            if (decisionLineMatch.Success)
            {
                string decisionLine = decisionLineMatch.Groups[1].Value;
                string[] parts = decisionLine.Split('|');
                if (parts.Length > 0)
                {
                    // Cắt trước phần ghi chú phủ định như "*(KHÔNG chấp nhận `Exorcise`)*" để tránh nhận nhầm action cấm
                    string actionSegment = parts[0];
                    int forbidIdx = actionSegment.IndexOf("KHÔNG", StringComparison.OrdinalIgnoreCase);
                    if (forbidIdx >= 0) actionSegment = actionSegment.Substring(0, forbidIdx);

                    if (actionSegment.Contains("ServeOffering"))
                    {
                        correctActions.Add(DecisionAction.ServeOffering);
                        Match offMatch = Regex.Match(actionSegment, @"`ServeOffering`\s*\(`([^`]+)`\)");
                        if (offMatch.Success && offeringById.TryGetValue(offMatch.Groups[1].Value.Trim(), out OfferingDataSO off))
                        {
                            requiredOffering = off;
                        }
                    }

                    if (actionSegment.Contains("Exorcise")) correctActions.Add(DecisionAction.Exorcise);
                    if (actionSegment.Contains("Refuse")) correctActions.Add(DecisionAction.Refuse);
                    if (actionSegment.Contains("Liberate")) correctActions.Add(DecisionAction.Liberate);
                }

                huongHoaReward = ExtractInt(decisionLine, @"\*\*Thưởng:\*\*\s*`(\d+)`", 15);
                noTalismanBonus = ExtractInt(decisionLine, @"\(\+`(\d+)`", 5);
                wrongPenalty = ExtractInt(decisionLine, @"\*\*Phạt sai:\*\*\s*`-?(\d+)`", 1);
            }

            if (correctActions.Count == 0)
            {
                correctActions.Add(DecisionAction.Refuse);
            }

            // Sổ Hóa Vàng mở khóa khi xử lý thành công
            LedgerEntrySO unlockedLedger = null;
            Match ledgerMatch = Regex.Match(blockText, @"Mở khóa[^`\n]*`(Ledger_[^`]+\.asset)`");
            if (ledgerMatch.Success)
            {
                string ledgerAssetFile = ledgerMatch.Groups[1].Value.Trim();
                ledgerByAssetFile.TryGetValue(ledgerAssetFile, out unlockedLedger);
            }

            // Phân tích toàn bộ các nhánh lời thoại
            var introDialogues = new List<DialogueLineData>();
            var epKhaiDialogues = new List<DialogueLineData>();
            var troGaoDialogues = new List<DialogueLineData>();
            var outcomeCorrect = new List<DialogueLineData>();
            var outcomeWrong = new List<DialogueLineData>();
            var outcomeRefuse = new List<DialogueLineData>();
            var outcomeExorcise = new List<DialogueLineData>();
            var outcomeLiberate = new List<DialogueLineData>();
            var outcomeScapegoat = new List<DialogueLineData>();
            var outcomeUnexposedSpecial = new List<DialogueLineData>();

            DialogueSection section = DialogueSection.None;
            bool inDialogueArea = false;

            Regex speechRegex = new Regex(@"^-\s*`([^`]+)`\s*—\s*\*\*(.+?):\*\*\s*(.+)$");
            Regex narrationRegex = new Regex(@"^-\s*`([^`]+)`\s*—\s*\*\(Lời dẫn chuyện\)\*:\s*(.+)$");

            for (int i = startLine; i < endLine; i++)
            {
                string trimmed = lines[i].Trim();
                if (trimmed.StartsWith("#### Lời thoại chuẩn hóa"))
                {
                    inDialogueArea = true;
                    section = DialogueSection.None;
                    continue;
                }

                if (!inDialogueArea) continue;

                if (trimmed.StartsWith("- **Quyết định đúng:**"))
                {
                    break;
                }

                if (trimmed.StartsWith("- **Intro")) { section = DialogueSection.Intro; continue; }
                if (trimmed.StartsWith("- **Ép Khai")) { section = DialogueSection.EpKhai; continue; }
                if (trimmed.StartsWith("- **Tro Gạo")) { section = DialogueSection.TroGao; continue; }
                if (trimmed.StartsWith("- **Các nhánh Kết quả")) { section = DialogueSection.None; continue; }
                if (trimmed.StartsWith("- **Giao đúng")) { section = DialogueSection.OutcomeCorrect; continue; }
                if (trimmed.StartsWith("- **Giao sai")) { section = DialogueSection.OutcomeWrong; continue; }
                if (trimmed.Contains("CHƯA VẠCH TRẦN")) { section = DialogueSection.OutcomeUnexposedSpecial; continue; }
                if (trimmed.StartsWith("- **Từ chối")) { section = DialogueSection.OutcomeRefuse; continue; }
                if (trimmed.StartsWith("- **Trấn yểm")) { section = DialogueSection.OutcomeExorcise; continue; }
                if (trimmed.StartsWith("- **Siêu thoát")) { section = DialogueSection.OutcomeLiberate; continue; }
                if (trimmed.StartsWith("- **Đồng ý")) { section = DialogueSection.OutcomeScapegoat; continue; }

                if (section == DialogueSection.None) continue;

                DialogueLineData parsedLine = null;
                Match nm = narrationRegex.Match(trimmed);
                if (nm.Success)
                {
                    string narrText = CleanDialogueText(nm.Groups[2].Value.Trim(), false);
                    if (!narrText.StartsWith("<i>"))
                    {
                        narrText = $"<i>{narrText}</i>";
                    }

                    parsedLine = new DialogueLineData
                    {
                        dialogueId = nm.Groups[1].Value.Trim(),
                        speakerName = string.Empty,
                        text = narrText
                    };
                }
                else
                {
                    Match sm = speechRegex.Match(trimmed);
                    if (sm.Success)
                    {
                        parsedLine = new DialogueLineData
                        {
                            dialogueId = sm.Groups[1].Value.Trim(),
                            speakerName = sm.Groups[2].Value.Trim().Trim('"'),
                            text = CleanDialogueText(sm.Groups[3].Value.Trim(), true, isNight4Culprit)
                        };
                    }
                }

                if (parsedLine == null) continue;

                switch (section)
                {
                    case DialogueSection.Intro:
                        introDialogues.Add(parsedLine);
                        break;
                    case DialogueSection.EpKhai:
                        parsedLine.useRevealedPortrait = epKhaiRevealsPortrait;
                        epKhaiDialogues.Add(parsedLine);
                        break;
                    case DialogueSection.TroGao:
                        parsedLine.useRevealedPortrait = troGaoRevealsPortrait;
                        troGaoDialogues.Add(parsedLine);
                        break;
                    case DialogueSection.OutcomeCorrect:
                        outcomeCorrect.Add(parsedLine);
                        break;
                    case DialogueSection.OutcomeWrong:
                        parsedLine.useRevealedPortrait = customerType == CustomerType.EvilSpirit;
                        outcomeWrong.Add(parsedLine);
                        break;
                    case DialogueSection.OutcomeRefuse:
                        outcomeRefuse.Add(parsedLine);
                        break;
                    case DialogueSection.OutcomeExorcise:
                        parsedLine.useRevealedPortrait = customerType == CustomerType.EvilSpirit;
                        outcomeExorcise.Add(parsedLine);
                        break;
                    case DialogueSection.OutcomeLiberate:
                        outcomeLiberate.Add(parsedLine);
                        break;
                    case DialogueSection.OutcomeScapegoat:
                        outcomeScapegoat.Add(parsedLine);
                        break;
                    case DialogueSection.OutcomeUnexposedSpecial:
                        outcomeUnexposedSpecial.Add(parsedLine);
                        break;
                }
            }

            // Cập nhật đè lên asset CustomerDataSO hiện có (ưu tiên khớp file hoặc khớp customerId để bảo toàn GUID/tham chiếu)
            CustomerDataSO customer = ResolveCustomerAssetInPlace(customerId, assetFileName, existingCustomerById);
            customer.customerId = customerId;
            customer.displayName = displayName;
            customer.customerType = customerType;
            customer.appearanceNote = appearanceNote;

            SyncPlaceholderSprites(customer, customerId, customerType, shadowType, shadowDesc, sprites);

            customer.shadowType = shadowType;
            customer.shadowDescription = shadowDesc;
            customer.counterItemName = counterItemName;
            customer.counterItemDescription = counterItemDesc;

            customer.hiddenClues = new List<HiddenClueData>();
            if (!string.IsNullOrEmpty(clueTitle) || !string.IsNullOrEmpty(clueDesc))
            {
                customer.hiddenClues.Add(new HiddenClueData
                {
                    clueId = clueId,
                    clueTitle = clueTitle,
                    clueDescription = clueDesc,
                    isOnCounterItem = clueOnCounterItem
                });
            }

            customer.introDialogues = introDialogues;
            customer.epKhaiDialogues = epKhaiDialogues;
            customer.troGaoReactionDialogues = troGaoDialogues;

            customer.correctActions = correctActions;
            customer.requiredOffering = requiredOffering;
            customer.troGaoExposesCustomer = troGaoExposes;
            customer.troGaoScaresCustomer = troGaoScares;
            customer.huongHoaReward = huongHoaReward;
            customer.noTalismanBonus = noTalismanBonus;
            customer.wrongDecisionDuongKhiPenalty = wrongPenalty;
            customer.troGaoPenaltyHuongHoa = 15;

            customer.outcomeCorrectDialogues = outcomeCorrect;
            customer.outcomeWrongDialogues = outcomeWrong;
            customer.outcomeRefuseDialogues = outcomeRefuse;
            customer.outcomeExorciseDialogues = outcomeExorcise;
            customer.outcomeLiberateDialogues = outcomeLiberate;
            customer.outcomeScapegoatAcceptDialogues = outcomeScapegoat;
            customer.outcomeUnexposedSpecialDialogues = outcomeUnexposedSpecial;

            customer.isNight3SpecialGuest = isNight3Special;
            customer.isNight4Culprit = isNight4Culprit;
            customer.isNight5FerrySpirit = isNight5Ferry;
            customer.requiresExposeToLiberate = isNight5Ferry;
            customer.unlockedLedgerEntryOnSuccess = unlockedLedger;

            EditorUtility.SetDirty(customer);
            return customer;
        }

        // ============================================================
        // HÀM HỖ TRỢ ĐỒNG BỘ DATABASE, SPRITE & CHUỖI MARKDOWN
        // ============================================================

        private class PlaceholderSpriteSet
        {
            public Sprite LivingWarm;
            public Sprite LivingCool;
            public Sprite Neighbor;
            public Sprite GoodSpirit;
            public Sprite Evil;
            public Sprite EvilRevealed;
            public Sprite ShadowNormal;
            public Sprite ShadowFaint;
            public Sprite ShadowDistorted;
            public Sprite CounterItem;
        }

        private static PlaceholderSpriteSet LoadPlaceholderSprites()
        {
            return new PlaceholderSpriteSet
            {
                LivingWarm = AssetDatabase.LoadAssetAtPath<Sprite>($"{PlaceholderArtDir}/PH_LivingWarm.png"),
                LivingCool = AssetDatabase.LoadAssetAtPath<Sprite>($"{PlaceholderArtDir}/PH_LivingCool.png"),
                Neighbor = AssetDatabase.LoadAssetAtPath<Sprite>($"{PlaceholderArtDir}/PH_ChuBay.png"),
                GoodSpirit = AssetDatabase.LoadAssetAtPath<Sprite>($"{PlaceholderArtDir}/PH_GoodSpirit.png"),
                Evil = AssetDatabase.LoadAssetAtPath<Sprite>($"{PlaceholderArtDir}/PH_EvilSpirit.png"),
                EvilRevealed = AssetDatabase.LoadAssetAtPath<Sprite>($"{PlaceholderArtDir}/PH_EvilSpirit_Revealed.png"),
                ShadowNormal = AssetDatabase.LoadAssetAtPath<Sprite>($"{PlaceholderArtDir}/PH_ShadowNormal.png"),
                ShadowFaint = AssetDatabase.LoadAssetAtPath<Sprite>($"{PlaceholderArtDir}/PH_ShadowFaint.png"),
                ShadowDistorted = AssetDatabase.LoadAssetAtPath<Sprite>($"{PlaceholderArtDir}/PH_ShadowDistorted.png"),
                CounterItem = AssetDatabase.LoadAssetAtPath<Sprite>($"{PlaceholderArtDir}/PH_CounterItem.png")
            };
        }

        private static CustomerDataSO ResolveCustomerAssetInPlace(
            string customerId,
            string suggestedFileName,
            Dictionary<string, CustomerDataSO> existingCustomerById)
        {
            string exactPath = $"{SoRoot}/Customers/{suggestedFileName}";
            CustomerDataSO exact = AssetDatabase.LoadAssetAtPath<CustomerDataSO>(exactPath);
            if (exact != null)
            {
                return exact;
            }

            if (!string.IsNullOrEmpty(customerId) &&
                existingCustomerById != null &&
                existingCustomerById.TryGetValue(customerId, out CustomerDataSO existingById) &&
                existingById != null)
            {
                return existingById;
            }

            CustomerDataSO created = CreateOrLoadAsset<CustomerDataSO>(exactPath);
            if (!string.IsNullOrEmpty(customerId) && existingCustomerById != null)
            {
                existingCustomerById[customerId] = created;
            }
            return created;
        }

        private static Dictionary<string, CustomerDataSO> BuildCustomerLookupById(GameDatabaseSO db)
        {
            var map = new Dictionary<string, CustomerDataSO>(StringComparer.OrdinalIgnoreCase);

            // Ưu tiên tuyệt đối các asset đang được tham chiếu trong GameDatabase.nights (giữ đúng liên kết)
            if (db != null && db.nights != null)
            {
                foreach (NightConfigSO night in db.nights)
                {
                    if (night == null || night.customers == null) continue;
                    foreach (CustomerDataSO c in night.customers)
                    {
                        if (c != null && !string.IsNullOrEmpty(c.customerId))
                        {
                            map[c.customerId] = c;
                        }
                    }
                }
            }

            // Bổ sung các CustomerDataSO khác trong thư mục Customers nếu chưa có trong map
            string customersFolder = $"{SoRoot}/Customers";
            if (AssetDatabase.IsValidFolder(customersFolder))
            {
                string[] guids = AssetDatabase.FindAssets("t:CustomerDataSO", new[] { customersFolder });
                foreach (string guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    CustomerDataSO c = AssetDatabase.LoadAssetAtPath<CustomerDataSO>(path);
                    if (c != null && !string.IsNullOrEmpty(c.customerId) && !map.ContainsKey(c.customerId))
                    {
                        map[c.customerId] = c;
                    }
                }
            }

            return map;
        }

        private static bool IsPlaceholderOrNull(Sprite sprite)
        {
            if (sprite == null) return true;
            string path = AssetDatabase.GetAssetPath(sprite);
            return string.IsNullOrEmpty(path) ||
                   path.StartsWith(PlaceholderArtDir, StringComparison.OrdinalIgnoreCase);
        }

        private static void SyncPlaceholderSprites(
            CustomerDataSO customer,
            string customerId,
            CustomerType type,
            ShadowType shadowType,
            string shadowDesc,
            PlaceholderSpriteSet sprites)
        {
            if (IsPlaceholderOrNull(customer.baseSprite))
            {
                // Ác linh giả dạng Chú Bảy (n2_04) dùng ảnh nền Chú Bảy để ngụy trang trước khi bị soi
                if (string.Equals(customerId, "n2_04", StringComparison.OrdinalIgnoreCase))
                {
                    customer.baseSprite = sprites.Neighbor;
                }
                else
                {
                    customer.baseSprite = type switch
                    {
                        CustomerType.RegularCustomer => sprites.Neighbor,
                        CustomerType.BenevolentSpirit => sprites.GoodSpirit,
                        CustomerType.GuiltyLiar => sprites.LivingCool,
                        CustomerType.EvilSpirit => sprites.Evil,
                        CustomerType.FerrySpirit => sprites.GoodSpirit,
                        _ => sprites.LivingWarm
                    };
                }
            }

            if (IsPlaceholderOrNull(customer.revealedSprite))
            {
                customer.revealedSprite = (type == CustomerType.EvilSpirit || type == CustomerType.FerrySpirit)
                    ? sprites.EvilRevealed
                    : customer.baseSprite;
            }

            bool shadowTypeChanged = customer.shadowType != shadowType;
            bool shadowSpriteMismatch = IsShadowSpriteMismatched(customer.shadowSprite, shadowType);
            if (IsPlaceholderOrNull(customer.shadowSprite) || shadowTypeChanged || shadowSpriteMismatch)
            {
                customer.shadowSprite = ResolveRealOrPlaceholderShadow(customer.displayName, shadowType, shadowDesc, sprites);
            }

            // R2-M4: Không gắn PH_CounterItem.png từ GeneratedPlaceholders nữa; gỡ về null nếu vẫn đang trỏ placeholder
            if (customer.counterItemSprite != null && IsPlaceholderOrNull(customer.counterItemSprite))
            {
                customer.counterItemSprite = null;
            }
        }

        private static bool IsShadowSpriteMismatched(Sprite currentSprite, ShadowType targetType)
        {
            if (currentSprite == null)
            {
                return targetType != ShadowType.DistortedOrNone;
            }

            string spriteName = currentSprite.name ?? string.Empty;
            return targetType switch
            {
                ShadowType.FaintSpirit => !spriteName.StartsWith("Shadow_Faint", StringComparison.OrdinalIgnoreCase),
                ShadowType.Normal => !spriteName.StartsWith("Shadow_Normal", StringComparison.OrdinalIgnoreCase),
                ShadowType.DistortedOrNone => !spriteName.StartsWith("Shadow_Distorted", StringComparison.OrdinalIgnoreCase),
                _ => false
            };
        }

        private static Sprite ResolveRealOrPlaceholderShadow(
            string displayName,
            ShadowType shadowType,
            string shadowDesc,
            PlaceholderSpriteSet sprites)
        {
            const string charArtDir = "Assets/_Game/Art/Characters";
            string desc = shadowDesc ?? string.Empty;
            string name = displayName ?? string.Empty;

            switch (shadowType)
            {
                case ShadowType.FaintSpirit:
                {
                    Sprite realFaint = AssetDatabase.LoadAssetAtPath<Sprite>($"{charArtDir}/Shadow_Faint_Spirit.png");
                    return realFaint != null ? realFaint : sprites.ShadowFaint;
                }

                case ShadowType.DistortedOrNone:
                {
                    if (desc.IndexOf("không hề có bóng", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        desc.IndexOf("không có bóng", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        desc.IndexOf("không hề có hình bóng", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return null;
                    }

                    bool preferTendrils =
                        desc.IndexOf("rong", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        desc.IndexOf("rêu", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        desc.IndexOf("lưới", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        desc.IndexOf("dây", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        desc.IndexOf("quấn", StringComparison.OrdinalIgnoreCase) >= 0;

                    Sprite realDistorted = AssetDatabase.LoadAssetAtPath<Sprite>(
                        preferTendrils ? $"{charArtDir}/Shadow_Distorted_Tendrils.png" : $"{charArtDir}/Shadow_Distorted_Tall.png");
                    if (realDistorted == null)
                    {
                        realDistorted = AssetDatabase.LoadAssetAtPath<Sprite>($"{charArtDir}/Shadow_Distorted_Tall.png");
                    }
                    return realDistorted != null ? realDistorted : sprites.ShadowDistorted;
                }

                default:
                {
                    string fileName = "Shadow_Normal_Male.png";
                    if (name.IndexOf("Cụ", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        name.IndexOf("Ông", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        name.IndexOf("Bà", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        name.IndexOf("Lão", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        fileName = "Shadow_Normal_Elder.png";
                    }
                    else if (name.IndexOf("Cô", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             name.IndexOf("Chị", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             name.IndexOf("Phụ Nữ", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             name.IndexOf("Gái", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             name.IndexOf("Mẹ", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        fileName = "Shadow_Normal_Female.png";
                    }

                    Sprite realNormal = AssetDatabase.LoadAssetAtPath<Sprite>($"{charArtDir}/{fileName}");
                    return realNormal != null ? realNormal : sprites.ShadowNormal;
                }
            }
        }

        private static Dictionary<string, OfferingDataSO> BuildOfferingLookup(GameDatabaseSO db)
        {
            var map = new Dictionary<string, OfferingDataSO>(StringComparer.OrdinalIgnoreCase);
            if (db.offerings == null) return map;
            foreach (OfferingDataSO off in db.offerings)
            {
                if (off != null && !string.IsNullOrEmpty(off.offeringId))
                {
                    map[off.offeringId] = off;
                }
            }
            return map;
        }

        private static Dictionary<string, LedgerEntrySO> BuildLedgerLookup(GameDatabaseSO db)
        {
            var map = new Dictionary<string, LedgerEntrySO>(StringComparer.OrdinalIgnoreCase);
            if (db.ledgerEntries == null) return map;
            foreach (LedgerEntrySO entry in db.ledgerEntries)
            {
                if (entry == null) continue;
                string path = AssetDatabase.GetAssetPath(entry);
                string fileName = !string.IsNullOrEmpty(path) ? Path.GetFileName(path) : string.Empty;
                if (!string.IsNullOrEmpty(fileName))
                {
                    map[fileName] = entry;
                }
            }
            return map;
        }

        private static void MergeNightsIntoDatabase(GameDatabaseSO db, List<NightConfigSO> importedNights)
        {
            if (db.nights == null) db.nights = new List<NightConfigSO>();
            foreach (NightConfigSO night in importedNights)
            {
                if (night == null) continue;
                int existingIdx = db.nights.FindIndex(n => n != null && n.nightNumber == night.nightNumber);
                if (existingIdx >= 0) db.nights[existingIdx] = night;
                else db.nights.Add(night);
            }

            db.nights.RemoveAll(n => n == null);
            db.nights.Sort((a, b) => a.nightNumber.CompareTo(b.nightNumber));
        }

        private static void MergeLedgersIntoDatabase(GameDatabaseSO db, IEnumerable<LedgerEntrySO> allLedgers)
        {
            if (db.ledgerEntries == null) db.ledgerEntries = new List<LedgerEntrySO>();
            db.ledgerEntries.RemoveAll(e => e == null);

            foreach (LedgerEntrySO entry in allLedgers)
            {
                if (entry == null) continue;
                int existingIdx = db.ledgerEntries.FindIndex(e => e != null && e.entryId == entry.entryId);
                if (existingIdx >= 0) db.ledgerEntries[existingIdx] = entry;
                else db.ledgerEntries.Add(entry);
            }

            db.ledgerEntries.RemoveAll(e => e == null);
            db.ledgerEntries.Sort((a, b) =>
            {
                string pa = Path.GetFileName(AssetDatabase.GetAssetPath(a));
                string pb = Path.GetFileName(AssetDatabase.GetAssetPath(b));
                return string.Compare(pa, pb, StringComparison.OrdinalIgnoreCase);
            });
        }

        // ============================================================
        // PHÂN TÍCH ENDINGS.MD -> 5 ENDING DATA SO (BẢO TOÀN SPRITE/BGM)
        // ============================================================

        private static List<EndingDataSO> ImportEndingsFromMarkdown(string storyDir, out int totalSlides)
        {
            totalSlides = 0;
            var imported = new List<EndingDataSO>();

            string endingsPath = Path.Combine(storyDir, EndingsStoryFile);
            if (!File.Exists(endingsPath))
            {
                Debug.LogWarning($"[Step4StoryImportTool] Chưa có file {EndingsStoryFile}, giữ nguyên EndingDataSO hiện tại.");
                return imported;
            }

            string normalized = File.ReadAllText(endingsPath).Replace("\r\n", "\n");
            string[] lines = normalized.Split('\n');

            // Đọc bảng tổng hợp đầu file để lấy tên Ending viết hoa chuẩn tiếng Việt (vd: "Đò Không Người")
            var titleByAssetFile = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            Regex summaryRowRegex = new Regex(@"^\|\s*\d+\s*\|\s*`(Ending_[^`]+\.asset)`\s*\|\s*`[^`]+`\s*\|\s*[^|]+\|\s*\*\*(.+?)\*\*\s*\|");
            foreach (string rawLine in lines)
            {
                Match rm = summaryRowRegex.Match(rawLine.Trim());
                if (rm.Success)
                {
                    titleByAssetFile[rm.Groups[1].Value.Trim()] = rm.Groups[2].Value.Trim();
                }
            }

            // Tách từng khối "## ENDING X — ..."
            Regex sectionHeaderRegex = new Regex(@"^##\s+ENDING\s+\d+\s+—\s+(.+)$");
            int currentStart = -1;

            for (int i = 0; i <= lines.Length; i++)
            {
                bool isEnd = i == lines.Length;
                bool isHeader = !isEnd && sectionHeaderRegex.IsMatch(lines[i].Trim());

                if (currentStart >= 0 && (isEnd || isHeader))
                {
                    EndingDataSO parsed = ParseSingleEndingBlock(lines, currentStart, i, titleByAssetFile);
                    if (parsed != null)
                    {
                        imported.Add(parsed);
                        totalSlides += parsed.slides != null ? parsed.slides.Count : 0;
                    }
                    currentStart = -1;
                }

                if (isHeader)
                {
                    currentStart = i;
                }
            }

            Debug.Log($"[Step4StoryImportTool] Endings.md: đã nạp {imported.Count} EndingDataSO ({totalSlides} slide CG).");
            return imported;
        }

        private static EndingDataSO ParseSingleEndingBlock(
            string[] lines,
            int startLine,
            int endLine,
            Dictionary<string, string> titleByAssetFile)
        {
            string blockText = string.Join("\n", lines, startLine, endLine - startLine);

            string assetFile = ExtractGroup(blockText, @"\*\*Asset:\*\*\s*`(Ending_[^`]+\.asset)`", string.Empty);
            if (string.IsNullOrEmpty(assetFile)) return null;

            EndingType endingType = ParseEnum(ExtractGroup(blockText, @"\*\*`endingType`:\*\*\s*`([^`]+)`", "None"), EndingType.None);
            string categoryLabel = ExtractGroup(blockText, @"\*\*`categoryLabel`:\*\*\s*`([^`]+)`", string.Empty);
            string lockedHint = CleanEndingText(ExtractGroup(blockText, @"\(`lockedGalleryHint`\):\*\*\s*(.+)", string.Empty));
            string unlockedSummary = CleanEndingText(ExtractGroup(blockText, @"\(`unlockedSummary`\):\*\*\s*(.+)", string.Empty));

            string endingTitle = titleByAssetFile.TryGetValue(assetFile, out string tableTitle) && !string.IsNullOrEmpty(tableTitle)
                ? tableTitle
                : ExtractGroup(lines[startLine].Trim(), @"^##\s+ENDING\s+\d+\s+—\s+([^*]+)", endingType.ToString()).Trim();

            var slideNarrations = new List<string>();
            Regex narrationRegex = new Regex(@"-\s*\*\*Lời dẫn chuyện\s*\(`narrationText`\):\*\*\s*(.+)$");
            for (int i = startLine; i < endLine; i++)
            {
                Match nm = narrationRegex.Match(lines[i].Trim());
                if (nm.Success)
                {
                    slideNarrations.Add(CleanEndingText(nm.Groups[1].Value.Trim()));
                }
            }

            string assetPath = $"{SoRoot}/Endings/{assetFile}";
            EndingDataSO ending = CreateOrLoadAsset<EndingDataSO>(assetPath);

            // Lưu lại các sprite CG hiện có của từng slide để không mất placeholder hoặc art thật khi cập nhật lời dẫn
            var previousSprites = new List<Sprite>();
            Sprite fallbackSprite = ending.galleryThumbnail;
            if (ending.slides != null)
            {
                foreach (EndingSlideData oldSlide in ending.slides)
                {
                    Sprite s = oldSlide != null ? oldSlide.cgSprite : null;
                    previousSprites.Add(s);
                    if (fallbackSprite == null && s != null)
                    {
                        fallbackSprite = s;
                    }
                }
            }

            ending.endingType = endingType;
            ending.endingTitle = endingTitle;
            ending.categoryLabel = categoryLabel;
            ending.lockedGalleryHint = lockedHint;
            ending.unlockedSummary = unlockedSummary;

            var rebuiltSlides = new List<EndingSlideData>();
            for (int i = 0; i < slideNarrations.Count; i++)
            {
                Sprite slideSprite = (i < previousSprites.Count && previousSprites[i] != null)
                    ? previousSprites[i]
                    : fallbackSprite;

                rebuiltSlides.Add(new EndingSlideData
                {
                    cgSprite = slideSprite,
                    narrationText = slideNarrations[i]
                });
            }

            ending.slides = rebuiltSlides;
            EditorUtility.SetDirty(ending);
            return ending;
        }

        private static void MergeEndingsIntoDatabase(GameDatabaseSO db, List<EndingDataSO> importedEndings)
        {
            if (db.endings == null) db.endings = new List<EndingDataSO>();
            foreach (EndingDataSO ending in importedEndings)
            {
                if (ending == null) continue;
                int existingIdx = db.endings.FindIndex(e => e != null && e.endingType == ending.endingType);
                if (existingIdx >= 0) db.endings[existingIdx] = ending;
                else db.endings.Add(ending);
            }

            db.endings.RemoveAll(e => e == null);
            db.endings.Sort((a, b) =>
            {
                string pa = Path.GetFileName(AssetDatabase.GetAssetPath(a));
                string pb = Path.GetFileName(AssetDatabase.GetAssetPath(b));
                return string.Compare(pa, pb, StringComparison.OrdinalIgnoreCase);
            });
        }

        private static string CleanEndingText(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return string.Empty;
            string s = raw.Trim();
            if (s.StartsWith("*") && s.EndsWith("*") && s.Length > 2 && !s.StartsWith("**"))
            {
                s = s.Substring(1, s.Length - 2).Trim();
            }

            if (s.StartsWith("\"") && s.EndsWith("\"") && s.Length >= 2)
            {
                s = s.Substring(1, s.Length - 2).Trim();
            }

            return CleanInlineMarkdown(s);
        }

        private static void ExtractLedgerTitleAndBody(
            string rawCell,
            string fallbackTitle,
            out string title,
            out string body,
            out string epKhaiBonus)
        {
            epKhaiBonus = string.Empty;
            string rawBody;

            Match m = Regex.Match(rawCell, @"^\*\*(.+?):\*\*\s*(.+)$");
            if (m.Success)
            {
                title = m.Groups[1].Value.Trim();
                rawBody = m.Groups[2].Value.Trim();
            }
            else
            {
                title = fallbackTitle;
                rawBody = rawCell.Trim();
            }

            // Tách ghi chú điều kiện "*(Nếu đã dùng Bùa Ép Khai ..., biết thêm <chi tiết>).*" ra trường epKhaiBonusContent riêng
            Match epNoteMatch = Regex.Match(
                rawBody,
                @"\s*\*?\(\s*Nếu đã dùng Bùa Ép Khai[^)]*?(?:biết thêm|còn biết thêm)\s+([^)]+?)\s*\)\.?\*?\s*$",
                RegexOptions.IgnoreCase);

            if (epNoteMatch.Success)
            {
                string extracted = CleanInlineMarkdown(epNoteMatch.Groups[1].Value.Trim()).TrimEnd('.', ' ');
                if (!string.IsNullOrEmpty(extracted))
                {
                    extracted = char.ToUpper(extracted[0], CultureInfo.CurrentCulture) + extracted.Substring(1) + ".";
                    epKhaiBonus = extracted;
                }

                rawBody = rawBody.Substring(0, epNoteMatch.Index).Trim();
            }

            body = CleanInlineMarkdown(rawBody);
        }

        private static void SyncTalismanBalance(GameDatabaseSO db)
        {
            if (db == null || db.talismans == null) return;

            foreach (TalismanDataSO t in db.talismans)
            {
                if (t == null) continue;
                switch (t.talismanType)
                {
                    case TalismanType.KinhChieu:
                        t.huongHoaCost = 35;
                        t.maxStockPerNight = 3;
                        break;
                    case TalismanType.SoiBong:
                        t.huongHoaCost = 20;
                        t.maxStockPerNight = 2;
                        break;
                    case TalismanType.EpKhai:
                        t.huongHoaCost = 60;
                        t.maxStockPerNight = 2;
                        t.tacticalNote = "Mở khóa Đêm 1.";
                        break;
                    case TalismanType.TroGao:
                        t.huongHoaCost = 40;
                        t.maxStockPerNight = 2;
                        break;
                    case TalismanType.HoThan:
                        t.huongHoaCost = 80;
                        t.maxStockPerNight = 1;
                        t.tacticalNote = "Tự động kích hoạt khi dán dưới mặt quầy.";
                        break;
                    case TalismanType.TinhQuan:
                        t.huongHoaCost = 65;
                        t.maxStockPerNight = 1;
                        t.tacticalNote = "Chỉ chế tạo và sử dụng giữa hai đêm.";
                        break;
                }
                EditorUtility.SetDirty(t);
            }
        }

        private static string CleanDialogueText(string raw, bool highlightBuyableOfferings, bool highlightUnmannedBoat = false)
        {
            string s = raw.Trim();
            bool wrappedInItalic = s.StartsWith("*") && s.EndsWith("*") && s.Length > 2 && !s.StartsWith("**");
            if (wrappedInItalic)
            {
                s = s.Substring(1, s.Length - 2).Trim();
            }

            if (s.StartsWith("\"") && s.EndsWith("\"") && s.Length >= 2)
            {
                s = s.Substring(1, s.Length - 2).Trim();
            }

            s = CleanInlineMarkdown(s);

            // Bỏ toàn bộ màu đỏ/vàng và in đậm rải rác trong lời thoại
            s = Regex.Replace(s, @"</?color(?:=[^>]+)?>", string.Empty, RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"</?b>", string.Empty, RegexOptions.IgnoreCase);

            // Chỉ in đậm vàng đúng tên các vật phẩm (món lễ) mà khách muốn mua
            if (highlightBuyableOfferings)
            {
                string pattern = highlightUnmannedBoat
                    ? @"(Tiền Vàng & Nhang Đèn|Quần Áo Giấy \(Áo Binh\)|Quần Áo Giấy|Ngựa & Hình Nhân Giấy|Đèn Hoa Đăng & Thẻ Đò|Chiếc Đò Giấy Không Người)"
                    : @"(Tiền Vàng & Nhang Đèn|Quần Áo Giấy \(Áo Binh\)|Quần Áo Giấy|Ngựa & Hình Nhân Giấy|Đèn Hoa Đăng & Thẻ Đò)";

                s = Regex.Replace(
                    s,
                    pattern,
                    "<color=#E8C56E><b>$1</b></color>",
                    RegexOptions.IgnoreCase);
            }

            return wrappedInItalic ? $"<i>{s}</i>" : s;
        }

        private static string CleanInlineMarkdown(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            string s = text.Trim();
            // Chuyển **bold** -> <b>bold</b>, *italic* -> <i>italic</i> cho TextMeshPro
            s = Regex.Replace(s, @"\*\*(.+?)\*\*", "<b>$1</b>");
            s = Regex.Replace(s, @"(?<!\*)\*(?!\*)(.+?)(?<!\*)\*(?!\*)", "<i>$1</i>");
            s = s.Replace("`", "");
            return s;
        }

        private static string ExtractGroup(string input, string pattern, string fallback)
        {
            Match m = Regex.Match(input, pattern);
            return m.Success ? m.Groups[1].Value.Trim() : fallback;
        }

        private static int ExtractInt(string input, string pattern, int fallback)
        {
            string s = ExtractGroup(input, pattern, null);
            return int.TryParse(s, out int val) ? val : fallback;
        }

        private static float ExtractFloat(string input, string pattern, float fallback)
        {
            string s = ExtractGroup(input, pattern, null);
            return float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out float val) ? val : fallback;
        }

        private static T ParseEnum<T>(string raw, T fallback) where T : struct
        {
            return Enum.TryParse(raw, true, out T parsed) ? parsed : fallback;
        }

        private static T CreateOrLoadAsset<T>(string assetPath) where T : ScriptableObject
        {
            T existing = AssetDatabase.LoadAssetAtPath<T>(assetPath);
            if (existing != null) return existing;

            string dir = Path.GetDirectoryName(assetPath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

            T created = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(created, assetPath);
            return created;
        }
    }
}
#endif
