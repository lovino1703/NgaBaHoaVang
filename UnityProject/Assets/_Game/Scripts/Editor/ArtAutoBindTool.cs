#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using NgaBaHoaVang.Data;
using NgaBaHoaVang.Gameplay;
using NgaBaHoaVang.UI;
using NgaBaHoaVang.VFX;

namespace NgaBaHoaVang.Editor
{
    /// <summary>
    /// Công cụ Editor Bước 6: Cấu hình TextureImporter theo batch (tối ưu MaxSize/Compression/Pivot/Shader FX),
    /// auto-bind toàn bộ ScriptableObject (50 CustomerDataSO chuẩn 1-1 độc bản, 6 Shadow, 6 Lá Bùa, 5 Món Lễ,
    /// 5 Ending / 16 CG, minh họa Sổ) và tự sắp xếp đúng tọa độ/thứ tự Layer cho GameplayScene & MainMenuScene.
    /// Chạy lặp lại an toàn (idempotent) sau các menu 3. / 4. / 5.
    /// </summary>
    public static class ArtAutoBindTool
    {
        private const string ArtRoot = "Assets/_Game/Art";
        private const string CharactersArtDir = "Assets/_Game/Art/Characters";
        private const string TalismansArtDir = "Assets/_Game/Art/Talismans";
        private const string ItemsArtDir = "Assets/_Game/Art/Items";
        private const string BackgroundsArtDir = "Assets/_Game/Art/Backgrounds";
        private const string CgEndingsArtDir = "Assets/_Game/Art/CG_Endings";
        private const string UiArtDir = "Assets/_Game/Art/UI";
        private const string MaterialsArtDir = "Assets/_Game/Art/Materials";
        private const string PlaceholderArtDir = "Assets/_Game/Art/UI/GeneratedPlaceholders";

        private const string CustomersSoDir = "Assets/_Game/ScriptableObjects/Customers";
        private const string TalismansSoDir = "Assets/_Game/ScriptableObjects/Talismans";
        private const string OfferingsSoDir = "Assets/_Game/ScriptableObjects/Offerings";
        private const string EndingsSoDir = "Assets/_Game/ScriptableObjects/Endings";
        private const string LedgerSoDir = "Assets/_Game/ScriptableObjects/Ledger";

        private const string MainMenuScenePath = "Assets/_Game/Scenes/MainMenuScene.unity";
        private const string GameplayScenePath = "Assets/_Game/Scenes/GameplayScene.unity";
        private const string BoldFontPath = "Assets/_Game/Art/Fonts/VietnameseSerifBold_SDF.asset";
        private const string UiFontPath = "Assets/_Game/Art/Fonts/VietnameseUI_SDF.asset";

        private const string PaperGrainShaderName = "NgaBaHoaVang/UI/PaperGrainMultiply";
        private const string PaperGrainShaderPath = "Assets/_Game/Art/Materials/UI_PaperGrainMultiply.shader";
        private const string PaperGrainMaterialPath = "Assets/_Game/Art/Materials/UI_PaperGrainMultiply.mat";

        // Ngoại lệ duy nhất dùng chung 1 file ảnh: Chú Bảy thật xuất hiện 4 đêm (Đ1, Đ3, Đ4, Đ5)
        private static readonly HashSet<string> RealChuBayIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "n1_03", "n3_03", "n4_04", "n5_03"
        };

        private static readonly Dictionary<TalismanType, string> TalismanFileMap = new Dictionary<TalismanType, string>
        {
            { TalismanType.KinhChieu, "Tal_01_KinhChieu" },
            { TalismanType.SoiBong,   "Tal_02_SoiBong" },
            { TalismanType.EpKhai,    "Tal_03_EpKhai" },
            { TalismanType.TroGao,    "Tal_04_TroGao" },
            { TalismanType.HoThan,    "Tal_05_HoThan" },
            { TalismanType.TinhQuan,  "Tal_06_TinhQuan" }
        };

        private static readonly Dictionary<string, string> OfferingFileMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "tien_vang",       "Item_Offer_TienVang" },
            { "quan_ao_giay",    "Item_Offer_QuanAoGiay" },
            { "ngua_nha_giay",   "Item_Offer_NguaNhaGiay" },
            { "hoa_dang_the_do", "Item_Offer_HoaDangTheDo" }
        };

        private struct EndingArtSpec
        {
            public string[] SlideFiles;
            public string ThumbFile;
        }

        private static readonly Dictionary<EndingType, EndingArtSpec> EndingArtMap = new Dictionary<EndingType, EndingArtSpec>
        {
            {
                EndingType.DoKhongNguoi,
                new EndingArtSpec
                {
                    SlideFiles = new[] { "CG_End01_01_TatNen", "CG_End01_02_BuocRaSuong", "CG_End01_03_ChuTiemMoi" },
                    ThumbFile = "CG_End01_03_ChuTiemMoi"
                }
            },
            {
                EndingType.KeTheMang,
                new EndingArtSpec
                {
                    SlideFiles = new[] { "CG_End02_01_DauAnCoTay", "CG_End02_02_OanLinhVayKin", "CG_End02_03_CuaBatTung" },
                    ThumbFile = "CG_End02_03_CuaBatTung"
                }
            },
            {
                EndingType.VongLapChuaTron,
                new EndingArtSpec
                {
                    SlideFiles = new[] { "CG_End03_01_Sang16YenTinh", "CG_End03_02_BenCuVangLang", "CG_End03_03_DongChuMoi" },
                    ThumbFile = "CG_End03_03_DongChuMoi"
                }
            },
            {
                EndingType.CongLyChuaDu,
                new EndingArtSpec
                {
                    SlideFiles = new[] { "CG_End04_01_BatGiuThuPham", "CG_End04_02_DoKhuyetDomSang", "CG_End04_03_LoiHuaNamSau" },
                    ThumbFile = "CG_End04_02_DoKhuyetDomSang"
                }
            },
            {
                EndingType.ChuyenDoBinhYen,
                new EndingArtSpec
                {
                    SlideFiles = new[]
                    {
                        "CG_End05_01_BonDomSangTanSuong",
                        "CG_End05_02_CongLyDuocThucThi",
                        "CG_End05_03_LoiTuBietOngNoi",
                        "CG_End05_04_ChuyenDoBinhYen"
                    },
                    ThumbFile = "CG_End05_04_ChuyenDoBinhYen"
                }
            }
        };

        // ============================================================
        // MENU CHÍNH (1 NÚT CHẠY TOÀN BỘ: IMPORTER + SO + 2 SCENE)
        // ============================================================

        [MenuItem("NgaBaHoaVang/6. Import & Auto-Bind Art 2D")]
        public static void ImportAndAutoBindAllArtAndScenes()
        {
            var boundLog = new List<string>();
            var missingLog = new List<string>();

            // 1. Cấu hình batch TextureImporter cho toàn bộ PNG trong Assets/_Game/Art/
            int reimportedCount = ConfigureAllArtImporters(ArtRoot);

            // 2. Bind toàn bộ ScriptableObject
            RunScriptableObjectBinding(boundLog, missingLog, out int customersBound, out int talismansBound, out int offeringsBound, out int endingSlidesBound);

            // 3. Bind cả MainMenuScene.unity & GameplayScene.unity (lưu và trả lại đúng scene đang mở)
            int scenesUpdated = BindBothGameScenes(boundLog, missingLog);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            string headline =
                $"TextureImporter cập nhật: {reimportedCount} PNG | " +
                $"Khách hàng: {customersBound}/50 | Lá bùa: {talismansBound}/6 | " +
                $"Món lễ: {offeringsBound}/5 | CG Ending: {endingSlidesBound}/16 | Scene cập nhật: {scenesUpdated}";

            PrintSummaryToConsole("IMPORT & AUTO-BIND ART 2D (TOÀN BỘ)", headline, boundLog, missingLog);

            EditorUtility.DisplayDialog(
                "Hoàn tất Import & Auto-Bind Art 2D!",
                $"{headline}\n\n" +
                $"- Số mục đã gắn: {boundLog.Count}\n" +
                $"- Số mục còn thiếu: {missingLog.Count}\n\n" +
                $"Xem chi tiết trong cửa sổ Console. Bạn có thể bấm Play từ MainMenuScene ngay!",
                "OK");
        }

        // ============================================================
        // 2 MENU PHỤ (TIỆN CHẠY RIÊNG TỪNG PHẦN KHI CẦN)
        // ============================================================

        [MenuItem("Tools/Ngã Ba Hóa Vàng/Auto-Bind Art Assets")]
        public static void AutoBindAllArtAssets()
        {
            var boundLog = new List<string>();
            var missingLog = new List<string>();

            int reimportedCount = ConfigureAllArtImporters(ArtRoot);
            RunScriptableObjectBinding(boundLog, missingLog, out int customersBound, out int talismansBound, out int offeringsBound, out int endingSlidesBound);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            PrintSummaryToConsole(
                "AUTO-BIND ART ASSETS (SO)",
                $"TextureImporter cập nhật: {reimportedCount} PNG | " +
                $"Khách hàng: {customersBound}/50 | Lá bùa: {talismansBound}/6 | " +
                $"Món lễ: {offeringsBound}/5 | CG Ending: {endingSlidesBound}/16",
                boundLog,
                missingLog);
        }

        [MenuItem("Tools/Ngã Ba Hóa Vàng/Auto-Bind Current Scene Art")]
        public static void AutoBindCurrentSceneArt()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            if (!activeScene.IsValid() || !activeScene.isLoaded)
            {
                Debug.LogWarning("[ArtAutoBindTool] Không có Scene nào đang mở.");
                return;
            }

            var boundLog = new List<string>();
            var missingLog = new List<string>();

            ConfigureAllArtImporters(BackgroundsArtDir);
            ConfigureAllArtImporters(ItemsArtDir);
            ConfigureAllArtImporters(TalismansArtDir);
            ConfigureAllArtImporters(UiArtDir);
            ConfigureAllArtImporters(MaterialsArtDir);

            bool modified = BindArtToScene(activeScene, boundLog, missingLog);
            if (modified)
            {
                EditorSceneManager.MarkSceneDirty(activeScene);
            }

            PrintSummaryToConsole(
                $"AUTO-BIND CURRENT SCENE ART ({activeScene.name})",
                modified
                    ? "Đã cập nhật Art & sắp xếp Layer cho Scene đang mở (nhớ nhấn Ctrl+S để lưu Scene)."
                    : "Không có thay đổi mới nào trong Scene đang mở.",
                boundLog,
                missingLog);
        }

        // ============================================================
        // CẤU HÌNH TEXTURE IMPORTER THEO BATCH (CHUẨN ART DIRECTOR)
        // ============================================================

        private static int ConfigureAllArtImporters(string rootFolder)
        {
            if (!AssetDatabase.IsValidFolder(rootFolder)) return 0;

            int updatedCount = 0;
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { rootFolder });

            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (string guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    if (string.IsNullOrEmpty(path) || !path.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) continue;
                    if (path.StartsWith(PlaceholderArtDir, StringComparison.OrdinalIgnoreCase)) continue;

                    TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                    if (importer == null) continue;

                    string fileName = Path.GetFileNameWithoutExtension(path);
                    bool isFxMaterial = path.StartsWith(MaterialsArtDir, StringComparison.OrdinalIgnoreCase) ||
                                        fileName.StartsWith("FX_", StringComparison.OrdinalIgnoreCase);

                    bool dirty = isFxMaterial
                        ? ApplyFxTextureSettings(importer, fileName)
                        : ApplySpriteTextureSettings(importer, fileName);

                    if (dirty)
                    {
                        importer.SaveAndReimport();
                        updatedCount++;
                    }
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }

            if (updatedCount > 0)
            {
                AssetDatabase.Refresh();
            }

            return updatedCount;
        }

        private static bool ApplyFxTextureSettings(TextureImporter importer, string fileName)
        {
            bool dirty = false;
            bool isPaperGrain = fileName.IndexOf("PaperGrain", StringComparison.OrdinalIgnoreCase) >= 0;
            bool isKinhChieuMask = fileName.IndexOf("KinhChieu_Mask", StringComparison.OrdinalIgnoreCase) >= 0;

            bool targetSrgb = isPaperGrain;
            TextureWrapMode targetWrap = isKinhChieuMask ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;

            if (importer.textureType != TextureImporterType.Default) { importer.textureType = TextureImporterType.Default; dirty = true; }
            if (importer.maxTextureSize != 512) { importer.maxTextureSize = 512; dirty = true; }
            if (importer.mipmapEnabled) { importer.mipmapEnabled = false; dirty = true; }
            if (importer.filterMode != FilterMode.Bilinear) { importer.filterMode = FilterMode.Bilinear; dirty = true; }
            if (importer.sRGBTexture != targetSrgb) { importer.sRGBTexture = targetSrgb; dirty = true; }
            if (importer.wrapMode != targetWrap) { importer.wrapMode = targetWrap; dirty = true; }
            if (importer.textureCompression != TextureImporterCompression.Compressed) { importer.textureCompression = TextureImporterCompression.Compressed; dirty = true; }

            return dirty;
        }

        private static bool ApplySpriteTextureSettings(TextureImporter importer, string fileName)
        {
            bool dirty = false;

            // Xác định MaxSize & Compression theo nhóm file Art Director đã chốt
            bool isLargeFullScreen =
                fileName.StartsWith("BG_", StringComparison.OrdinalIgnoreCase) ||
                fileName.StartsWith("CG_", StringComparison.OrdinalIgnoreCase) ||
                fileName.Equals("UI_Ledger_BookSpread", StringComparison.OrdinalIgnoreCase) ||
                fileName.Equals("UI_Menu_TitleLogo", StringComparison.OrdinalIgnoreCase);

            bool isCharacter = fileName.StartsWith("Char_", StringComparison.OrdinalIgnoreCase);
            bool isStoryClue = fileName.StartsWith("Item_Story_", StringComparison.OrdinalIgnoreCase);

            // Nâng riêng 3 ảnh manh mối cốt truyện (Item_Story_*) lên 1024 để nét vẽ & chữ trong Sổ/Popup sắc nét tối đa
            int targetMaxSize = isLargeFullScreen ? 2048 : ((isCharacter || isStoryClue) ? 1024 : 512);
            TextureImporterCompression targetCompression = isLargeFullScreen
                ? TextureImporterCompression.Compressed
                : TextureImporterCompression.CompressedHQ;

            if (importer.textureType != TextureImporterType.Sprite) { importer.textureType = TextureImporterType.Sprite; dirty = true; }
            if (importer.spriteImportMode != SpriteImportMode.Single) { importer.spriteImportMode = SpriteImportMode.Single; dirty = true; }
            if (!Mathf.Approximately(importer.spritePixelsPerUnit, 100f)) { importer.spritePixelsPerUnit = 100f; dirty = true; }
            if (importer.mipmapEnabled) { importer.mipmapEnabled = false; dirty = true; }
            if (importer.filterMode != FilterMode.Bilinear) { importer.filterMode = FilterMode.Bilinear; dirty = true; }
            if (!importer.sRGBTexture) { importer.sRGBTexture = true; dirty = true; }
            if (!importer.alphaIsTransparency) { importer.alphaIsTransparency = true; dirty = true; }
            if (importer.maxTextureSize != targetMaxSize) { importer.maxTextureSize = targetMaxSize; dirty = true; }
            if (importer.textureCompression != targetCompression) { importer.textureCompression = targetCompression; dirty = true; }

            // Chân dung khách (Char_*): đặt Pivot = Bottom Center (0.5, 0) để khách đứng sát mép bàn đồng đều
            if (isCharacter)
            {
                var tis = new TextureImporterSettings();
                importer.ReadTextureSettings(tis);
                if (tis.spriteAlignment != (int)SpriteAlignment.BottomCenter ||
                    !Mathf.Approximately(tis.spritePivot.x, 0.5f) ||
                    !Mathf.Approximately(tis.spritePivot.y, 0f))
                {
                    tis.spriteAlignment = (int)SpriteAlignment.BottomCenter;
                    tis.spritePivot = new Vector2(0.5f, 0f);
                    importer.SetTextureSettings(tis);
                    dirty = true;
                }
            }

            return dirty;
        }

        // ============================================================
        // BIND TOÀN BỘ SCRIPTABLEOBJECTS
        // ============================================================

        private static void RunScriptableObjectBinding(
            List<string> boundLog,
            List<string> missingLog,
            out int customersBound,
            out int talismansBound,
            out int offeringsBound,
            out int endingSlidesBound)
        {
            var charSprites = IndexSpritesInFolder(CharactersArtDir);
            var talismanSprites = IndexSpritesInFolder(TalismansArtDir);
            var itemSprites = IndexSpritesInFolder(ItemsArtDir);
            var cgSprites = IndexSpritesInFolder(CgEndingsArtDir);

            customersBound = BindAllCustomers(charSprites, itemSprites, boundLog, missingLog);
            talismansBound = BindAllTalismans(talismanSprites, boundLog, missingLog);
            offeringsBound = BindAllOfferings(itemSprites, boundLog, missingLog);
            endingSlidesBound = BindAllEndings(cgSprites, boundLog, missingLog);
            BindStoryLedgerIllustrations(itemSprites, boundLog);
        }

        private static int BindAllCustomers(
            Dictionary<string, Sprite> charSprites,
            Dictionary<string, Sprite> itemSprites,
            List<string> boundLog,
            List<string> missingLog)
        {
            if (!AssetDatabase.IsValidFolder(CustomersSoDir)) return 0;

            TryGetSpriteExact(charSprites, "Shadow_Normal_Male", out Sprite shadowNormalMale);
            TryGetSpriteExact(charSprites, "Shadow_Normal_Female", out Sprite shadowNormalFemale);
            TryGetSpriteExact(charSprites, "Shadow_Normal_Elder", out Sprite shadowNormalElder);
            TryGetSpriteExact(charSprites, "Shadow_Faint_Spirit", out Sprite shadowFaint);
            TryGetSpriteExact(charSprites, "Shadow_Distorted_Tall", out Sprite shadowDistortedTall);
            TryGetSpriteExact(charSprites, "Shadow_Distorted_Tendrils", out Sprite shadowDistortedTendrils);

            bool hasAnyShadowAsset = shadowNormalMale != null || shadowNormalFemale != null ||
                                     shadowNormalElder != null || shadowFaint != null ||
                                     shadowDistortedTall != null || shadowDistortedTendrils != null;

            if (!hasAnyShadowAsset)
            {
                missingLog.Add("Characters/Shadow_*.png (chưa có bộ 6 ảnh bóng vách)");
            }

            string[] guids = AssetDatabase.FindAssets("t:CustomerDataSO", new[] { CustomersSoDir });
            var customers = new List<CustomerDataSO>();
            foreach (string guid in guids)
            {
                CustomerDataSO c = AssetDatabase.LoadAssetAtPath<CustomerDataSO>(AssetDatabase.GUIDToAssetPath(guid));
                if (c != null) customers.Add(c);
            }
            customers.Sort((a, b) => string.Compare(a.customerId, b.customerId, StringComparison.OrdinalIgnoreCase));

            int boundPortraitCount = 0;

            foreach (CustomerDataSO customer in customers)
            {
                string id = customer.customerId?.Trim() ?? string.Empty;
                if (string.IsNullOrEmpty(id)) continue;

                bool modified = false;
                Sprite baseSpr = null;
                Sprite revSpr = null;

                // Bước 1: Ngoại lệ duy nhất — Chú Bảy thật xuất hiện 4 đêm (n1_03, n3_03, n4_04, n5_03)
                if (RealChuBayIds.Contains(id))
                {
                    TryGetSpriteExact(charSprites, "Char_Core_ChuBay_Base", out baseSpr);
                    revSpr = baseSpr;
                }
                else
                {
                    // Bước 2: Khớp chuẩn 1-1 mới (Char_{id}_Base), fallback Đợt 2A/2B (Char_{id}_*_Base)
                    baseSpr = FindExactOrPrefixSuffix(charSprites, $"Char_{id}_Base", $"Char_{id}_", "_Base");
                    revSpr = FindExactOrPrefixSuffix(charSprites, $"Char_{id}_Revealed", $"Char_{id}_", "_Revealed");

                    if (baseSpr != null && revSpr == null)
                    {
                        revSpr = baseSpr;
                    }
                }

                if (baseSpr != null)
                {
                    if (customer.baseSprite != baseSpr || customer.revealedSprite != revSpr)
                    {
                        customer.baseSprite = baseSpr;
                        customer.revealedSprite = revSpr;
                        modified = true;
                    }
                    boundPortraitCount++;
                    string revInfo = revSpr != null && revSpr != baseSpr ? $" + {revSpr.name}" : " (Base=Rev)";
                    boundLog.Add($"Customer [{id}] {customer.displayName}: {baseSpr.name}{revInfo}");
                }
                else
                {
                    string expected = RealChuBayIds.Contains(id) ? "Char_Core_ChuBay_Base.png" : $"Char_{id}_Base.png";
                    Debug.LogWarning($"[ArtAutoBindTool] Thiếu ảnh chân dung cho [{id}] ({customer.displayName}) — cần '{expected}'. Giữ nguyên placeholder.");
                    missingLog.Add($"Customer [{id}] ({customer.displayName}): {expected}");
                }

                // Gắn 6 bóng vách theo ShadowType
                if (hasAnyShadowAsset)
                {
                    Sprite targetShadow = ResolveShadowSprite(
                        customer,
                        shadowNormalMale,
                        shadowNormalFemale,
                        shadowNormalElder,
                        shadowFaint,
                        shadowDistortedTall,
                        shadowDistortedTendrils,
                        out bool shouldClearToNull);

                    if (shouldClearToNull)
                    {
                        if (customer.shadowSprite != null)
                        {
                            customer.shadowSprite = null;
                            modified = true;
                        }
                    }
                    else if (targetShadow != null && customer.shadowSprite != targetShadow)
                    {
                        customer.shadowSprite = targetShadow;
                        modified = true;
                    }
                }

                // R2-M4: Gỡ tham chiếu placeholder (PH_CounterItem.png) nếu khách chưa có sprite vật phẩm riêng
                if (customer.counterItemSprite != null)
                {
                    string curItemPath = AssetDatabase.GetAssetPath(customer.counterItemSprite);
                    if (!string.IsNullOrEmpty(curItemPath) &&
                        curItemPath.StartsWith(PlaceholderArtDir, StringComparison.OrdinalIgnoreCase))
                    {
                        customer.counterItemSprite = null;
                        modified = true;
                    }
                }

                // Tùy chọn P1/P2: ảnh vật phẩm đặt quầy nếu đã có Item_{id}.png / Item_{id}_Revealed.png
                if (TryGetSpriteExact(itemSprites, $"Item_{id}", out Sprite counterSpr) && customer.counterItemSprite != counterSpr)
                {
                    customer.counterItemSprite = counterSpr;
                    modified = true;
                    boundLog.Add($"CounterItem [{id}]: {counterSpr.name}");
                }

                if (TryGetSpriteExact(itemSprites, $"Item_{id}_Revealed", out Sprite revCounterSpr) && customer.revealedCounterItemSprite != revCounterSpr)
                {
                    customer.revealedCounterItemSprite = revCounterSpr;
                    modified = true;
                }

                if (modified)
                {
                    EditorUtility.SetDirty(customer);
                }
            }

            return boundPortraitCount;
        }

        private static Sprite ResolveShadowSprite(
            CustomerDataSO customer,
            Sprite normalMale,
            Sprite normalFemale,
            Sprite normalElder,
            Sprite faintSpirit,
            Sprite distortedTall,
            Sprite distortedTendrils,
            out bool shouldClearToNull)
        {
            shouldClearToNull = false;
            string desc = customer.shadowDescription ?? string.Empty;
            string name = customer.displayName ?? string.Empty;

            switch (customer.shadowType)
            {
                case ShadowType.FaintSpirit:
                    return faintSpirit;

                case ShadowType.DistortedOrNone:
                    if (desc.IndexOf("không hề có bóng", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        desc.IndexOf("không có bóng", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        desc.IndexOf("không hề có hình bóng", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        shouldClearToNull = true;
                        return null;
                    }

                    bool preferTendrils =
                        desc.IndexOf("rong", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        desc.IndexOf("rêu", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        desc.IndexOf("lưới", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        desc.IndexOf("dây", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        desc.IndexOf("quấn", StringComparison.OrdinalIgnoreCase) >= 0;

                    if (preferTendrils) return distortedTendrils != null ? distortedTendrils : distortedTall;
                    return distortedTall != null ? distortedTall : distortedTendrils;

                default:
                    if (ContainsAny(name, "Cụ", "Ông", "Bà", "Lão"))
                    {
                        return normalElder ?? normalMale ?? normalFemale;
                    }
                    if (ContainsAny(name, "Cô", "Chị", "Phụ Nữ", "Gái", "Mẹ"))
                    {
                        return normalFemale ?? normalMale ?? normalElder;
                    }
                    return normalMale ?? normalElder ?? normalFemale;
            }
        }

        private static int BindAllTalismans(
            Dictionary<string, Sprite> talismanSprites,
            List<string> boundLog,
            List<string> missingLog)
        {
            if (!AssetDatabase.IsValidFolder(TalismansSoDir)) return 0;

            int boundCount = 0;
            string[] guids = AssetDatabase.FindAssets("t:TalismanDataSO", new[] { TalismansSoDir });
            foreach (string guid in guids)
            {
                TalismanDataSO t = AssetDatabase.LoadAssetAtPath<TalismanDataSO>(AssetDatabase.GUIDToAssetPath(guid));
                if (t == null || !TalismanFileMap.TryGetValue(t.talismanType, out string fileName)) continue;

                if (TryGetSpriteExact(talismanSprites, fileName, out Sprite spr))
                {
                    if (t.icon != spr)
                    {
                        t.icon = spr;
                        EditorUtility.SetDirty(t);
                    }
                    boundCount++;
                    boundLog.Add($"Talisman [{t.talismanType}]: {spr.name}");
                }
                else
                {
                    Debug.LogWarning($"[ArtAutoBindTool] Thiếu icon Lá Bùa '{fileName}.png' trong {TalismansArtDir}.");
                    missingLog.Add($"Talismans/{fileName}.png");
                }
            }

            return boundCount;
        }

        private static int BindAllOfferings(
            Dictionary<string, Sprite> itemSprites,
            List<string> boundLog,
            List<string> missingLog)
        {
            if (!AssetDatabase.IsValidFolder(OfferingsSoDir)) return 0;

            int boundCount = 0;
            string[] guids = AssetDatabase.FindAssets("t:OfferingDataSO", new[] { OfferingsSoDir });
            foreach (string guid in guids)
            {
                OfferingDataSO off = AssetDatabase.LoadAssetAtPath<OfferingDataSO>(AssetDatabase.GUIDToAssetPath(guid));
                if (off == null) continue;

                Sprite spr = null;
                string expectedName;

                if (off.isUnmannedBoat || string.Equals(off.offeringId, "do_khong_nguoi", StringComparison.OrdinalIgnoreCase))
                {
                    expectedName = "Boat_04_Icon_UI.png";
                    if (!TryGetSpriteExact(itemSprites, "Boat_04_Icon_UI", out spr))
                    {
                        TryGetSpriteExact(itemSprites, "Boat_01_Unmanned", out spr);
                    }
                }
                else if (OfferingFileMap.TryGetValue(off.offeringId ?? string.Empty, out string mapped))
                {
                    expectedName = $"{mapped}.png";
                    TryGetSpriteExact(itemSprites, mapped, out spr);
                }
                else
                {
                    continue;
                }

                if (spr != null)
                {
                    if (off.icon != spr)
                    {
                        off.icon = spr;
                        EditorUtility.SetDirty(off);
                    }
                    boundCount++;
                    boundLog.Add($"Offering [{off.offeringId}]: {spr.name}");
                }
                else
                {
                    Debug.LogWarning($"[ArtAutoBindTool] Thiếu icon Món Lễ [{off.offeringId}] — cần '{expectedName}' trong {ItemsArtDir}.");
                    missingLog.Add($"Items/{expectedName}");
                }
            }

            return boundCount;
        }

        private static int BindAllEndings(
            Dictionary<string, Sprite> cgSprites,
            List<string> boundLog,
            List<string> missingLog)
        {
            if (!AssetDatabase.IsValidFolder(EndingsSoDir)) return 0;

            int totalSlidesBound = 0;
            string[] guids = AssetDatabase.FindAssets("t:EndingDataSO", new[] { EndingsSoDir });

            foreach (string guid in guids)
            {
                EndingDataSO ending = AssetDatabase.LoadAssetAtPath<EndingDataSO>(AssetDatabase.GUIDToAssetPath(guid));
                if (ending == null || !EndingArtMap.TryGetValue(ending.endingType, out EndingArtSpec spec)) continue;

                bool modified = false;

                if (ending.slides != null)
                {
                    int slideCount = Mathf.Min(ending.slides.Count, spec.SlideFiles.Length);
                    for (int i = 0; i < slideCount; i++)
                    {
                        string slideFile = spec.SlideFiles[i];
                        if (TryGetSpriteExact(cgSprites, slideFile, out Sprite cgSpr))
                        {
                            if (ending.slides[i].cgSprite != cgSpr)
                            {
                                ending.slides[i].cgSprite = cgSpr;
                                modified = true;
                            }
                            totalSlidesBound++;
                            boundLog.Add($"Ending [{ending.endingType}] Slide {i + 1}: {cgSpr.name}");
                        }
                        else
                        {
                            Debug.LogWarning($"[ArtAutoBindTool] Thiếu tranh CG '{slideFile}.png' cho {ending.endingType} (Slide {i + 1}).");
                            missingLog.Add($"CG_Endings/{slideFile}.png");
                        }
                    }
                }

                if (TryGetSpriteExact(cgSprites, spec.ThumbFile, out Sprite thumbSpr))
                {
                    if (ending.galleryThumbnail != thumbSpr)
                    {
                        ending.galleryThumbnail = thumbSpr;
                        modified = true;
                    }
                }

                if (modified)
                {
                    EditorUtility.SetDirty(ending);
                }
            }

            return totalSlidesBound;
        }

        private static void BindStoryLedgerIllustrations(Dictionary<string, Sprite> itemSprites, List<string> boundLog)
        {
            if (!AssetDatabase.IsValidFolder(LedgerSoDir)) return;

            TryGetSpriteExact(itemSprites, "Item_Story_DiaryPage", out Sprite diarySpr);
            TryGetSpriteExact(itemSprites, "Item_Story_CrimeEvidence", out Sprite evidenceSpr);

            string[] guids = AssetDatabase.FindAssets("t:LedgerEntrySO", new[] { LedgerSoDir });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                LedgerEntrySO entry = AssetDatabase.LoadAssetAtPath<LedgerEntrySO>(path);
                if (entry == null) continue;

                if (diarySpr != null && path.IndexOf("Ledger_10_", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    if (entry.illustration != diarySpr)
                    {
                        entry.illustration = diarySpr;
                        EditorUtility.SetDirty(entry);
                    }
                    boundLog.Add("Ledger_10.illustration ← Item_Story_DiaryPage");
                }
                else if (evidenceSpr != null && path.IndexOf("Ledger_12_", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    if (entry.illustration != evidenceSpr)
                    {
                        entry.illustration = evidenceSpr;
                        EditorUtility.SetDirty(entry);
                    }
                    boundLog.Add("Ledger_12.illustration ← Item_Story_CrimeEvidence");
                }
            }
        }

        // ============================================================
        // BIND SCENE ART (GAMEPLAYSCENE & MAINMENUSCENE)
        // ============================================================

        private static int BindBothGameScenes(List<string> boundLog, List<string> missingLog)
        {
            Scene activeScene = SceneManager.GetActiveScene();
            string originalScenePath = activeScene.IsValid() ? activeScene.path : string.Empty;
            int scenesUpdated = 0;

            if (activeScene.isDirty && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                Debug.LogWarning("[ArtAutoBindTool] Đã hủy cập nhật Scene vì Scene hiện tại chưa lưu.");
                return 0;
            }

            string[] targetScenes = { GameplayScenePath, MainMenuScenePath };
            bool switchedScene = false;

            foreach (string scenePath in targetScenes)
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null && !File.Exists(scenePath))
                {
                    Debug.LogWarning($"[ArtAutoBindTool] Không tìm thấy scene: {scenePath}");
                    continue;
                }

                // Luôn đọc lại activeScene hiện tại vì OpenSceneMode.Single ở vòng lặp trước sẽ unload scene cũ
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

                if (BindArtToScene(target, boundLog, missingLog))
                {
                    EditorSceneManager.MarkSceneDirty(target);
                    bool saved = EditorSceneManager.SaveScene(target);
                    if (saved)
                    {
                        scenesUpdated++;
                    }
                    else
                    {
                        Debug.LogWarning($"[ArtAutoBindTool] Không thể lưu scene: {scenePath}");
                    }
                }
            }

            if (switchedScene && !string.IsNullOrEmpty(originalScenePath))
            {
                Scene nowActive = SceneManager.GetActiveScene();
                if (!string.Equals(nowActive.path, originalScenePath, StringComparison.OrdinalIgnoreCase) &&
                    (AssetDatabase.LoadAssetAtPath<SceneAsset>(originalScenePath) != null || File.Exists(originalScenePath)))
                {
                    EditorSceneManager.OpenScene(originalScenePath, OpenSceneMode.Single);
                }
            }

            return scenesUpdated;
        }

        private static bool BindArtToScene(Scene scene, List<string> boundLog, List<string> missingLog)
        {
            if (!scene.IsValid() || !scene.isLoaded) return false;

            var bgSprites = IndexSpritesInFolder(BackgroundsArtDir);
            var itemSprites = IndexSpritesInFolder(ItemsArtDir);
            var talismanSprites = IndexSpritesInFolder(TalismansArtDir);
            var uiSprites = IndexSpritesInFolder(UiArtDir);
            Texture2D paperGrainTex = AssetDatabase.LoadAssetAtPath<Texture2D>($"{MaterialsArtDir}/FX_PaperGrain_Tile.png");

            bool modified = false;

            MainMenuController menuCtrl = FindComponentInScene<MainMenuController>(scene);
            if (menuCtrl != null)
            {
                modified |= BindMainMenuSceneArt(scene, bgSprites, uiSprites, paperGrainTex, boundLog, missingLog);
            }

            CustomerStageUI stageUI = FindComponentInScene<CustomerStageUI>(scene);
            if (stageUI != null)
            {
                modified |= BindGameplaySceneArt(scene, stageUI, bgSprites, itemSprites, talismanSprites, uiSprites, paperGrainTex, boundLog, missingLog);
            }

            return modified;
        }

        private static bool BindMainMenuSceneArt(
            Scene scene,
            Dictionary<string, Sprite> bgSprites,
            Dictionary<string, Sprite> uiSprites,
            Texture2D paperGrainTex,
            List<string> boundLog,
            List<string> missingLog)
        {
            bool modified = false;

            if (TryGetSpriteExact(bgSprites, "BG_MainMenu", out Sprite menuBg))
            {
                Transform bgTf = FindTransformByNameInScene(scene, "Background");
                Image bgImg = bgTf != null ? bgTf.GetComponent<Image>() : null;
                if (bgImg != null)
                {
                    bgImg.sprite = menuBg;
                    bgImg.color = Color.white;
                    bgImg.preserveAspect = false;
                    EditorUtility.SetDirty(bgImg);
                    modified = true;
                    boundLog.Add("MainMenuScene: Background ← BG_MainMenu");
                }

                // Làm trong suốt hoàn toàn khung InnerFrame cũ để không còn lớp phủ xám đục che mặt tiền BG_MainMenu
                Transform innerTf = FindTransformByNameInScene(scene, "InnerFrame");
                Image innerImg = innerTf != null ? innerTf.GetComponent<Image>() : null;
                if (innerImg != null)
                {
                    innerImg.color = new Color(0f, 0f, 0f, 0f);
                    innerImg.raycastTarget = false;
                    EditorUtility.SetDirty(innerImg);
                    modified = true;
                }
            }
            else
            {
                missingLog.Add("Backgrounds/BG_MainMenu.png");
            }

            if (TryGetSpriteExact(uiSprites, "UI_Menu_TitleLogo", out Sprite logoSpr))
            {
                Transform innerTf = FindTransformByNameInScene(scene, "InnerFrame");
                if (innerTf != null)
                {
                    Transform logoTf = FindTransformByNameInScene(scene, "TitleLogoImage");
                    if (logoTf == null)
                    {
                        GameObject logoObj = new GameObject("TitleLogoImage", typeof(RectTransform), typeof(Image));
                        logoObj.transform.SetParent(innerTf, false);
                        logoTf = logoObj.transform;
                    }

                    RectTransform logoRt = logoTf.GetComponent<RectTransform>();
                    logoRt.anchorMin = new Vector2(0.16f, 0.72f);
                    logoRt.anchorMax = new Vector2(0.84f, 0.96f);
                    logoRt.offsetMin = Vector2.zero;
                    logoRt.offsetMax = Vector2.zero;

                    Image logoImg = logoTf.GetComponent<Image>();
                    logoImg.sprite = logoSpr;
                    logoImg.color = Color.white;
                    logoImg.preserveAspect = true;
                    logoImg.raycastTarget = false;
                    EditorUtility.SetDirty(logoImg);

                    // Ẩn chữ GameTitle & AccentLine cũ để logo thư pháp nổi bật sạch sẽ
                    Transform oldTitle = FindTransformByNameInScene(scene, "GameTitle");
                    if (oldTitle != null) oldTitle.gameObject.SetActive(false);
                    Transform oldAccent = FindTransformByNameInScene(scene, "AccentLine");
                    if (oldAccent != null) oldAccent.gameObject.SetActive(false);

                    // R2-L1: Hạ GameSubtitle xuống Y: 0.64..0.71 để không giao chồng với đáy TitleLogoImage (Y: 0.72..0.96)
                    Transform subtitleTf = FindTransformByNameInScene(scene, "GameSubtitle");
                    if (subtitleTf != null)
                    {
                        SetAnchors(subtitleTf, 0.10f, 0.64f, 0.90f, 0.71f);
                    }

                    modified = true;
                    boundLog.Add("MainMenuScene: TitleLogoImage ← UI_Menu_TitleLogo (hạ GameSubtitle Y:0.64..0.71)");
                }
            }

            // Tắt hẳn PaperGrainOverlay trên MainMenuScene, cân lại cụm 6 nút (thêm nút Cài Đặt) & dựng SettingsOverlay
            Canvas canvas = FindComponentInScene<Canvas>(scene);
            if (canvas != null)
            {
                Transform existingGrain = canvas.transform.Find("PaperGrainOverlay");
                if (existingGrain != null)
                {
                    existingGrain.gameObject.SetActive(false);
                    EditorUtility.SetDirty(existingGrain.gameObject);
                    modified = true;
                    boundLog.Add("MainMenuScene: đã tắt hẳn PaperGrainOverlay (nền sạch sắc nét 100%)");
                }

                Transform innerTf = FindTransformByNameInScene(scene, "InnerFrame");
                Button settingsBtn = null;
                if (innerTf != null)
                {
                    SetAnchors(innerTf.Find("Btn_NewGame"), 0.32f, 0.540f, 0.68f, 0.614f);
                    SetAnchors(innerTf.Find("Btn_Continue"), 0.32f, 0.451f, 0.68f, 0.525f);
                    SetAnchors(innerTf.Find("Btn_NightSelect"), 0.32f, 0.362f, 0.68f, 0.436f);
                    SetAnchors(innerTf.Find("Btn_EndingGallery"), 0.32f, 0.273f, 0.68f, 0.347f);
                    settingsBtn = EnsureNamedButton(
                        innerTf,
                        "Btn_Settings",
                        "Cài Đặt",
                        new Color(0.20f, 0.145f, 0.105f, 1f),
                        new Color(0.902f, 0.835f, 0.663f, 1f),
                        23f,
                        useBoldFont: true,
                        0.32f, 0.184f, 0.68f, 0.258f);
                    SetAnchors(innerTf.Find("Btn_Quit"), 0.38f, 0.095f, 0.62f, 0.165f);
                    SetAnchors(innerTf.Find("StatusHintText"), 0.10f, 0.020f, 0.90f, 0.080f);
                }

                SettingsUI settingsUi = EnsureSettingsOverlay(canvas.transform);

                MainMenuController menuCtrl = FindComponentInScene<MainMenuController>(scene);
                if (menuCtrl != null)
                {
                    SerializedObject menuSo = new SerializedObject(menuCtrl);
                    SerializedProperty pBtn = menuSo.FindProperty("settingsButton");
                    SerializedProperty pUi = menuSo.FindProperty("settingsUI");
                    if (pBtn != null && settingsBtn != null) pBtn.objectReferenceValue = settingsBtn;
                    if (pUi != null && settingsUi != null) pUi.objectReferenceValue = settingsUi;
                    menuSo.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(menuCtrl);
                }

                // Đặt SettingsOverlay trên NightSelectOverlay/EndingGalleryOverlay và dưới ConfirmDialogOverlay
                string[] menuOrder =
                {
                    "Background",
                    "NightSelectOverlay",
                    "EndingGalleryOverlay",
                    "SettingsOverlay",
                    "ConfirmDialogOverlay",
                    "PaperGrainOverlay"
                };
                int menuSib = 0;
                foreach (string childName in menuOrder)
                {
                    Transform tf = canvas.transform.Find(childName);
                    if (tf != null)
                    {
                        tf.SetSiblingIndex(menuSib++);
                        EditorUtility.SetDirty(tf);
                    }
                }

                modified = true;
                boundLog.Add("MainMenuScene: đã thêm nút Cài Đặt (cân lại cụm 6 nút) + SettingsOverlay");
            }

            return modified;
        }

        private static bool BindGameplaySceneArt(
            Scene scene,
            CustomerStageUI stageUI,
            Dictionary<string, Sprite> bgSprites,
            Dictionary<string, Sprite> itemSprites,
            Dictionary<string, Sprite> talismanSprites,
            Dictionary<string, Sprite> uiSprites,
            Texture2D paperGrainTex,
            List<string> boundLog,
            List<string> missingLog)
        {
            bool modified = false;
            Canvas canvas = FindComponentInScene<Canvas>(scene);

            Transform shopBg = FindTransformByNameInScene(scene, "ShopBackground");
            Transform stageLayer = stageUI.transform;
            Transform innerWall = FindTransformByNameInScene(scene, "InnerWall");
            Transform windowSky = FindTransformByNameInScene(scene, "WindowNightSky");
            Transform windowFrame = FindTransformByNameInScene(scene, "WoodenWindowFrame");
            Transform customerRoot = FindTransformByNameInScene(scene, "CustomerRoot");
            Transform wallShadow = FindTransformByNameInScene(scene, "WallShadow");
            Transform counterDesk = FindTransformByNameInScene(scene, "CounterDesk");
            Transform counterItemSlot = FindTransformByNameInScene(scene, "CounterItemSlot");
            Transform ferryBoatSlot = FindTransformByNameInScene(scene, "FerryBoatSlot");
            Transform shadowBanner = FindTransformByNameInScene(scene, "ShadowNoteBanner");
            Transform inspectPopup = FindTransformByNameInScene(scene, "InspectPopup");

            // ------------------------------------------------------------
            // 1. SẮP XẾP ĐÚNG THỨ TỰ LAYER & TỌA ĐỘ NỀN (CHUẨN ART DIRECTOR)
            //    InnerWall (full 0..1) -> WindowNightSky (ô cửa) -> CustomerRoot ->
            //    WoodenWindowFrame (khung cửa giữa) -> WallShadow -> CounterDesk (Y:0..1, X:-0.035..1.035) ->
            //    OilLamp + HoThanUnderDesk + CounterItemSlot + FerryBoatSlot
            // ------------------------------------------------------------
            if (shopBg != null && innerWall != null && TryGetSpriteExact(bgSprites, "BG_Shop_InnerWall", out Sprite innerWallSpr))
            {
                innerWall.SetParent(shopBg, false);
                innerWall.SetSiblingIndex(0);
                SetAnchors(innerWall, 0f, 0f, 1f, 1f);
                ApplyImageSprite(innerWall, innerWallSpr, false, false);
                modified = true;
                boundLog.Add("GameplayScene: InnerWall (0..1) ← BG_Shop_InnerWall");
            }
            else if (!bgSprites.ContainsKey("BG_Shop_InnerWall"))
            {
                missingLog.Add("Backgrounds/BG_Shop_InnerWall.png");
            }

            if (shopBg != null && windowSky != null && TryGetSpriteExact(bgSprites, "BG_Shop_NightSky", out Sprite nightSkySpr))
            {
                // Đưa WindowNightSky lên trên InnerWall (vì InnerWall đặc alpha = 255), nằm gọn sau ô cửa giữa
                windowSky.SetParent(shopBg, false);
                windowSky.SetSiblingIndex(1);
                SetAnchors(windowSky, 0.24f, 0.36f, 0.76f, 0.90f);
                ApplyImageSprite(windowSky, nightSkySpr, false, false);
                modified = true;
                boundLog.Add("GameplayScene: WindowNightSky (ô cửa) ← BG_Shop_NightSky");
            }
            else if (!bgSprites.ContainsKey("BG_Shop_NightSky"))
            {
                missingLog.Add("Backgrounds/BG_Shop_NightSky.png");
            }

            // Thứ tự lớp trong CustomerStageLayer:
            //   0. WallShadowMask (RectMask2D trong lòng cửa sổ) + WallShadow (đứng SAU LƯNG khách, lệch nhẹ sang trên-phải)
            //   1. CustomerRoot (che phần lớn thân dưới/trái của bóng, để lộ phần đầu/vai/xúc tu bóng sau lưng bên phải khách)
            //   2. WoodenWindowFrame (khung cửa gỗ bọc ngoài cả khách lẫn bóng)
            //   3. CounterDesk (mặt bàn gỗ che phía trước)
            int stageOrder = 0;

            if (wallShadow != null)
            {
                // Bọc WallShadow trong khung RectMask2D trùng khít lòng cửa sổ (X: 0.345..0.654, Y: 0.442..0.794),
                // đặt TRƯỚC CustomerRoot để nhân vật che phần lớn thân bóng và chỉ để lộ phần phía trên ở sau lưng bên phải nhân vật.
                Transform shadowMaskTf = FindTransformByNameInScene(scene, "WallShadowMask");
                if (shadowMaskTf == null)
                {
                    GameObject maskObj = new GameObject("WallShadowMask", typeof(RectTransform), typeof(RectMask2D));
                    shadowMaskTf = maskObj.transform;
                }
                else if (shadowMaskTf.GetComponent<RectMask2D>() == null)
                {
                    shadowMaskTf.gameObject.AddComponent<RectMask2D>();
                }

                shadowMaskTf.SetParent(stageLayer, false);
                shadowMaskTf.SetSiblingIndex(stageOrder++);
                SetAnchors(shadowMaskTf, 0.345f, 0.442f, 0.654f, 0.794f);

                wallShadow.SetParent(shadowMaskTf, false);
                // Tương ứng tọa độ màn hình X: 0.485..0.638, Y: 0.442..0.794 (sau lưng bên phải nhân vật)
                SetAnchors(wallShadow, 0.453f, 0.00f, 0.948f, 1.00f);
                Image wsImg = wallShadow.GetComponent<Image>();
                if (wsImg != null)
                {
                    wsImg.preserveAspect = true;
                    wsImg.raycastTarget = false;
                    EditorUtility.SetDirty(wsImg);
                }

                modified = true;
                boundLog.Add("GameplayScene: WallShadow sau lưng bên phải nhân vật (bị nhân vật & khung cửa che gọn)");
            }

            if (customerRoot != null)
            {
                customerRoot.SetParent(stageLayer, false);
                customerRoot.SetSiblingIndex(stageOrder++);
                SetAnchors(customerRoot, 0.34f, 0.35f, 0.66f, 0.87f);
                EditorUtility.SetDirty(customerRoot);
            }

            if (windowFrame != null && TryGetSpriteExact(bgSprites, "BG_Shop_WindowFrame", out Sprite windowFrameSpr))
            {
                // Phương án ưu tiên: thu WoodenWindowFrame vào chính vùng khung cửa giữa, tắt raycastTarget để bấm được chân dung khách
                windowFrame.SetParent(stageLayer, false);
                windowFrame.SetSiblingIndex(stageOrder++);
                SetAnchors(windowFrame, 0.20f, 0.34f, 0.80f, 0.92f);
                ApplyImageSprite(windowFrame, windowFrameSpr, false, false);
                modified = true;
                boundLog.Add("GameplayScene: WoodenWindowFrame (0.20..0.80, 0.34..0.92) ← BG_Shop_WindowFrame");
            }
            else if (!bgSprites.ContainsKey("BG_Shop_WindowFrame"))
            {
                missingLog.Add("Backgrounds/BG_Shop_WindowFrame.png");
            }

            if (counterDesk != null && TryGetSpriteExact(bgSprites, "BG_Shop_CounterDesk", out Sprite counterDeskSpr))
            {
                // Bắt buộc kéo full chiều dọc Y: 0..1 và nới nhẹ X: -0.035..1.035 để che kín khe lề 3% trái/phải
                counterDesk.SetParent(stageLayer, false);
                counterDesk.SetSiblingIndex(stageOrder++);
                SetAnchors(counterDesk, -0.035f, 0f, 1.035f, 1f);
                ApplyImageSprite(counterDesk, counterDeskSpr, false, false);

                // Ẩn thanh viền & chữ watermark placeholder cũ
                Transform oldRim = counterDesk.Find("CounterDeskRim");
                if (oldRim != null) oldRim.gameObject.SetActive(false);
                Transform oldWatermark = counterDesk.Find("DeskTitleWatermark");
                if (oldWatermark != null) oldWatermark.gameObject.SetActive(false);

                modified = true;
                boundLog.Add("GameplayScene: CounterDesk (X:-0.035..1.035, Y:0..1) ← BG_Shop_CounterDesk");
            }
            else if (!bgSprites.ContainsKey("BG_Shop_CounterDesk"))
            {
                missingLog.Add("Backgrounds/BG_Shop_CounterDesk.png");
            }

            // Đèn dầu trên góc trái mặt bàn
            if (TryGetSpriteExact(bgSprites, "BG_Shop_OilLamp", out Sprite oilLampSpr))
            {
                Transform lampTf = FindTransformByNameInScene(scene, "OilLamp");
                if (lampTf == null)
                {
                    GameObject lampObj = new GameObject("OilLamp", typeof(RectTransform), typeof(Image));
                    lampTf = lampObj.transform;
                }
                lampTf.SetParent(stageLayer, false);
                lampTf.SetSiblingIndex(stageOrder++);
                // Đặt đáy đèn dầu vững trên mặt gỗ phẳng của quầy (Y: 0.28..0.40)
                SetAnchors(lampTf, 0.245f, 0.305f, 0.330f, 0.505f);
                ApplyImageSprite(lampTf, oilLampSpr, true, false);
                modified = true;
                boundLog.Add("GameplayScene: OilLamp (Y:0.305..0.505) ← BG_Shop_OilLamp");
            }
            else
            {
                missingLog.Add("Backgrounds/BG_Shop_OilLamp.png");
            }

            // Bùa Hộ Thân dán hé dưới mép bàn (dùng chính Tal_05_HoThan.png thu nhỏ cho rõ nét)
            SerializedObject stageSo = new SerializedObject(stageUI);
            bool stageSoChanged = false;

            if (TryGetSpriteExact(talismanSprites, "Tal_05_HoThan", out Sprite hoThanSpr))
            {
                Transform underDeskTf = FindTransformByNameInScene(scene, "HoThanUnderDesk");
                if (underDeskTf == null)
                {
                    GameObject obj = new GameObject("HoThanUnderDesk", typeof(RectTransform), typeof(Image));
                    underDeskTf = obj.transform;
                }
                underDeskTf.SetParent(stageLayer, false);
                underDeskTf.SetSiblingIndex(stageOrder++);
                SetAnchors(underDeskTf, 0.34f, 0.195f, 0.385f, 0.285f);
                Image underImg = ApplyImageSprite(underDeskTf, hoThanSpr, true, false);
                underDeskTf.gameObject.SetActive(false);

                stageSo.FindProperty("hoThanUnderDeskObject").objectReferenceValue = underDeskTf.gameObject;
                stageSo.FindProperty("hoThanUnderDeskImage").objectReferenceValue = underImg;
                stageSoChanged = true;
                boundLog.Add("GameplayScene: HoThanUnderDesk ← Tal_05_HoThan");
            }

            if (counterItemSlot != null)
            {
                counterItemSlot.SetParent(stageLayer, false);
                counterItemSlot.SetSiblingIndex(stageOrder++);
                SetAnchors(counterItemSlot, 0.395f, 0.280f, 0.605f, 0.382f);
                Image slotBg = counterItemSlot.GetComponent<Image>();
                if (slotBg != null)
                {
                    // Tắt preserveAspect để hộp tối giãn đầy đúng chiều rộng khung chữ (tránh bị thu thành ô vuông gây tràn chữ)
                    slotBg.preserveAspect = false;
                    slotBg.color = new Color(0.14f, 0.10f, 0.08f, 0.90f);
                    EditorUtility.SetDirty(slotBg);
                }

                TMP_Text itemLbl = counterItemSlot.GetComponentInChildren<TMP_Text>(true);
                if (itemLbl != null)
                {
                    SetAnchors(itemLbl.transform, 0.05f, 0.10f, 0.95f, 0.90f);
                    itemLbl.alignment = TextAlignmentOptions.Center;
                    itemLbl.enableWordWrapping = true;
                    itemLbl.enableAutoSizing = true;
                    itemLbl.fontSizeMin = 13f;
                    itemLbl.fontSizeMax = 18f;
                    itemLbl.fontSize = 17f;
                    itemLbl.margin = new Vector4(6f, 4f, 6f, 4f);
                    EditorUtility.SetDirty(itemLbl);
                }
                modified = true;
                boundLog.Add("GameplayScene: CounterItemSlot (khung chữ căn giữa, không tràn hộp)");
            }

            if (ferryBoatSlot != null)
            {
                ferryBoatSlot.SetParent(stageLayer, false);
                ferryBoatSlot.SetSiblingIndex(stageOrder++);
                // Nâng Chiếc Đò Giấy lên nằm gọn trên mặt gỗ phẳng góc phải quầy
                SetAnchors(ferryBoatSlot, 0.77f, 0.275f, 0.96f, 0.415f);

                Transform boatImgTf = ferryBoatSlot.Find("BoatImage");
                if (boatImgTf != null) SetAnchors(boatImgTf, 0.08f, 0.22f, 0.92f, 0.98f);
                Transform boatTxtTf = ferryBoatSlot.Find("BoatStatusText");
                if (boatTxtTf != null) SetAnchors(boatTxtTf, 0.02f, 0.00f, 0.98f, 0.22f);

                // Đặt nền khung cha trong suốt để không lộ hộp chữ nhật sau viền alpha của Chiếc Đò Giấy
                Image slotBg = ferryBoatSlot.GetComponent<Image>();
                if (slotBg != null)
                {
                    slotBg.color = new Color(0f, 0f, 0f, 0f);
                    slotBg.raycastTarget = false;
                    EditorUtility.SetDirty(slotBg);
                }
                modified = true;
            }

            // Nhích nhẹ đáy bảng Chốt Quyết Định lên Y=0.41 để không đè lên Chiếc Đò Giấy trên mặt bàn
            Transform decisionPanel = FindTransformByNameInScene(scene, "DecisionPanel_Right");
            if (decisionPanel != null)
            {
                SetAnchors(decisionPanel, 0.76f, 0.41f, 0.98f, 0.88f);
                modified = true;
            }

            // ------------------------------------------------------------
            // 2. GẮN BỘ CHIẾC ĐÒ GIẤY (Boat_01 / Boat_02 / Boat_03_SpiritLight / Boat_03_SpiritOrb)
            // ------------------------------------------------------------
            if (TryGetSpriteExact(itemSprites, "Boat_01_Unmanned", out Sprite unmannedSpr))
            {
                stageSo.FindProperty("unmannedBoatSprite").objectReferenceValue = unmannedSpr;
                Image boatImg = stageSo.FindProperty("ferryBoatImage").objectReferenceValue as Image;
                if (boatImg != null)
                {
                    boatImg.sprite = unmannedSpr;
                    boatImg.color = Color.white;
                    boatImg.preserveAspect = true;
                    boatImg.raycastTarget = false;
                    EditorUtility.SetDirty(boatImg);
                }
                stageSoChanged = true;
                boundLog.Add("CustomerStageUI: unmannedBoatSprite ← Boat_01_Unmanned");
            }
            else missingLog.Add("Items/Boat_01_Unmanned.png");

            if (TryGetSpriteExact(itemSprites, "Boat_02_Liberation", out Sprite libSpr))
            {
                stageSo.FindProperty("liberationBoatSprite").objectReferenceValue = libSpr;
                stageSoChanged = true;
                boundLog.Add("CustomerStageUI: liberationBoatSprite ← Boat_02_Liberation");
            }
            else missingLog.Add("Items/Boat_02_Liberation.png");

            if (TryGetSpriteExact(itemSprites, "Boat_03_SpiritLight", out Sprite fullGlowBoatSpr))
            {
                stageSo.FindProperty("fullLiberationBoatSprite").objectReferenceValue = fullGlowBoatSpr;
                stageSoChanged = true;
                boundLog.Add("CustomerStageUI: fullLiberationBoatSprite (4/4) ← Boat_03_SpiritLight");
            }
            else missingLog.Add("Items/Boat_03_SpiritLight.png");

            if (TryGetSpriteExact(itemSprites, "Boat_03_SpiritOrb", out Sprite orbSpr))
            {
                // Bảo đảm đủ 4 SpiritOrb đặt đúng trên thân/mui Chiếc Đò Siêu Thoát (khớp Boat_03_SpiritLight)
                Vector2[] fourOrbCenters =
                {
                    new Vector2(0.375f, 0.61f),
                    new Vector2(0.465f, 0.67f),
                    new Vector2(0.555f, 0.76f),
                    new Vector2(0.640f, 0.71f)
                };
                const float orbW = 0.080f;
                const float orbH = 0.200f;

                SerializedProperty lightsProp = stageSo.FindProperty("liberatedSpiritLights");
                if (ferryBoatSlot != null)
                {
                    lightsProp.arraySize = fourOrbCenters.Length;
                    for (int i = 0; i < fourOrbCenters.Length; i++)
                    {
                        string orbName = $"SpiritOrb_{i + 1}";
                        Transform orbTf = ferryBoatSlot.Find(orbName);
                        if (orbTf == null)
                        {
                            GameObject orbGo = new GameObject(orbName, typeof(RectTransform), typeof(Image));
                            orbGo.transform.SetParent(ferryBoatSlot, false);
                            orbGo.SetActive(false);
                            orbTf = orbGo.transform;
                        }

                        Vector2 c = fourOrbCenters[i];
                        SetAnchors(orbTf, c.x - orbW * 0.5f, c.y - orbH * 0.5f, c.x + orbW * 0.5f, c.y + orbH * 0.5f);

                        Image orbImg = orbTf.GetComponent<Image>();
                        if (orbImg == null) orbImg = orbTf.gameObject.AddComponent<Image>();
                        orbImg.sprite = orbSpr;
                        orbImg.color = Color.white;
                        orbImg.preserveAspect = true;
                        orbImg.raycastTarget = false;
                        EditorUtility.SetDirty(orbImg);

                        lightsProp.GetArrayElementAtIndex(i).objectReferenceValue = orbTf.gameObject;
                    }

                    stageSoChanged = true;
                    modified = true;
                    boundLog.Add("CustomerStageUI: 4 SpiritOrbs căn đúng thân/mui Đò Siêu Thoát ← Boat_03_SpiritOrb");
                }
            }
            else missingLog.Add("Items/Boat_03_SpiritOrb.png");

            if (stageSoChanged)
            {
                stageSo.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(stageUI);
                modified = true;
            }

            if (shadowBanner != null) { shadowBanner.SetParent(stageLayer, false); shadowBanner.SetSiblingIndex(stageOrder++); }

            // R2-H2 & R2-H3: Tách InspectPopup lên trực tiếp trên GameplayCanvas bên trong InspectPopupOverlay (chặn bấm xuyên & hết bị OilLampGlow đè),
            // kèm Image InspectIllustration để hiển thị Item_Story_LiberationRecipe.png ở Popup chế tạo Đò Đêm 5.
            if (canvas != null && inspectPopup != null)
            {
                Transform inspectOverlayTf = canvas.transform.Find("InspectPopupOverlay");
                if (inspectOverlayTf == null)
                {
                    GameObject overlayObj = new GameObject("InspectPopupOverlay", typeof(RectTransform), typeof(Image));
                    overlayObj.transform.SetParent(canvas.transform, false);
                    inspectOverlayTf = overlayObj.transform;
                }
                SetAnchors(inspectOverlayTf, 0f, 0f, 1f, 1f);
                Image overlayBg = inspectOverlayTf.GetComponent<Image>();
                if (overlayBg == null) overlayBg = inspectOverlayTf.gameObject.AddComponent<Image>();
                overlayBg.color = new Color(0f, 0f, 0f, 0.65f);
                overlayBg.raycastTarget = true;
                EditorUtility.SetDirty(overlayBg);

                inspectPopup.SetParent(inspectOverlayTf, false);
                SetAnchors(inspectPopup, 0.24f, 0.20f, 0.76f, 0.84f);
                inspectPopup.gameObject.SetActive(true);
                inspectOverlayTf.gameObject.SetActive(false);

                // Tạo ảnh minh họa tùy chọn trên InspectPopup (ẩn mặc định, bật khi ShowInspectPopup truyền illustration)
                Transform inspectIllusTf = inspectPopup.Find("InspectIllustration");
                if (inspectIllusTf == null)
                {
                    GameObject illusObj = new GameObject("InspectIllustration", typeof(RectTransform), typeof(Image));
                    illusObj.transform.SetParent(inspectPopup, false);
                    inspectIllusTf = illusObj.transform;
                }
                SetAnchors(inspectIllusTf, 0.08f, 0.47f, 0.92f, 0.81f);
                Image inspectIllusImg = inspectIllusTf.GetComponent<Image>();
                inspectIllusImg.color = Color.white;
                inspectIllusImg.preserveAspect = true;
                inspectIllusImg.raycastTarget = false;
                inspectIllusTf.gameObject.SetActive(false);
                EditorUtility.SetDirty(inspectIllusImg);

                stageSo.FindProperty("inspectPopupPanel").objectReferenceValue = inspectOverlayTf.gameObject;
                SerializedProperty inspectIllusProp = stageSo.FindProperty("inspectPopupIllustration");
                if (inspectIllusProp != null) inspectIllusProp.objectReferenceValue = inspectIllusImg;
                stageSo.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(stageUI);

                modified = true;
                boundLog.Add("GameplayScene: tách InspectPopup lên GameplayCanvas/InspectPopupOverlay + gắn InspectIllustration");
            }

            // R2-H2: Gắn Item_Story_LiberationRecipe cho Popup chế tạo Đò Siêu Thoát trên NightFlowController
            NightFlowController nightFlow = FindComponentInScene<NightFlowController>(scene);
            if (nightFlow != null && TryGetSpriteExact(itemSprites, "Item_Story_LiberationRecipe", out Sprite recipeSpr))
            {
                SerializedObject flowSo = new SerializedObject(nightFlow);
                SerializedProperty recipeProp = flowSo.FindProperty("liberationRecipeIllustration");
                if (recipeProp != null)
                {
                    recipeProp.objectReferenceValue = recipeSpr;
                    flowSo.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(nightFlow);
                    modified = true;
                    boundLog.Add("NightFlowController: liberationRecipeIllustration ← Item_Story_LiberationRecipe");
                }
            }

            // ------------------------------------------------------------
            // 3. NẾN DƯƠNG KHÍ (HUD), ICON KHAY BÙA, ICON MÓN LỄ & SỔ HÓA VÀNG
            // ------------------------------------------------------------
            HUDController hud = FindComponentInScene<HUDController>(scene);
            if (hud != null &&
                TryGetSpriteExact(uiSprites, "UI_Icon_Candle_Lit", out Sprite candleLit) &&
                TryGetSpriteExact(uiSprites, "UI_Icon_Candle_Out", out Sprite candleOut))
            {
                SerializedObject hudSo = new SerializedObject(hud);
                hudSo.FindProperty("litCandleSprite").objectReferenceValue = candleLit;
                hudSo.FindProperty("extinguishedCandleSprite").objectReferenceValue = candleOut;

                SerializedProperty candlesProp = hudSo.FindProperty("candleIcons");
                for (int i = 0; i < candlesProp.arraySize; i++)
                {
                    Image cImg = candlesProp.GetArrayElementAtIndex(i).objectReferenceValue as Image;
                    if (cImg != null)
                    {
                        cImg.sprite = candleLit;
                        cImg.color = Color.white;
                        cImg.preserveAspect = true;
                        EditorUtility.SetDirty(cImg);
                    }
                }

                hudSo.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(hud);
                modified = true;
                boundLog.Add("HUDController: 4 nến Dương Khí ← UI_Icon_Candle_Lit / UI_Icon_Candle_Out");
            }

            // Thêm IconImage vào TalismanSlotTemplate & OfferingBtnTemplate để hiển thị Tal_01..06 và Item_Offer_*
            Transform talTpl = FindTransformByNameInScene(scene, "TalismanSlotTemplate");
            if (talTpl != null)
            {
                EnsureSlotIconImage(talTpl, new Vector2(0.02f, 0.08f), new Vector2(0.16f, 0.92f));
                Transform nameTf = talTpl.Find("NameText");
                if (nameTf != null) SetAnchors(nameTf, 0.18f, 0.05f, 0.68f, 0.95f);
                modified = true;
                boundLog.Add("TalismanTrayUI: TalismanSlotTemplate sẵn sàng hiển thị icon Tal_01..06");
            }

            Transform offTpl = FindTransformByNameInScene(scene, "OfferingBtnTemplate");
            if (offTpl != null)
            {
                EnsureSlotIconImage(offTpl, new Vector2(0.03f, 0.10f), new Vector2(0.17f, 0.90f));
                Transform labelTf = offTpl.Find("Label");
                if (labelTf != null)
                {
                    SetAnchors(labelTf, 0.19f, 0.04f, 0.96f, 0.96f);
                    TMP_Text lbl = labelTf.GetComponent<TMP_Text>();
                    if (lbl != null) lbl.alignment = TextAlignmentOptions.MidlineLeft;
                }
                modified = true;
                boundLog.Add("DecisionPanelUI: OfferingBtnTemplate sẵn sàng hiển thị icon Item_Offer_*");
            }

            // R2-L2: Thêm IconImage vào ShopRowTemplate trong InterNightShopUI để hiển thị Tal_01..06
            Transform shopRowTpl = FindTransformByNameInScene(scene, "ShopRowTemplate");
            if (shopRowTpl != null)
            {
                EnsureSlotIconImage(shopRowTpl, new Vector2(0.015f, 0.10f), new Vector2(0.075f, 0.90f));
                Transform shopNameTf = shopRowTpl.Find("NameText");
                if (shopNameTf != null) SetAnchors(shopNameTf, 0.085f, 0.10f, 0.25f, 0.90f);
                Transform shopDescTf = shopRowTpl.Find("DescText");
                if (shopDescTf != null) SetAnchors(shopDescTf, 0.26f, 0.08f, 0.60f, 0.92f);
                modified = true;
                boundLog.Add("InterNightShopUI: ShopRowTemplate sẵn sàng hiển thị icon Tal_01..06");
            }

            // Ẩn nhãn "Hộ Thân: Bật/Tắt" trên TopHUD và dòng phụ "Dưới quầy: Bùa Hộ Thân ĐANG BẬT" ở Khay Lá Bùa
            Transform hoThanBadge = FindTransformByNameInScene(scene, "HoThanBadge");
            if (hoThanBadge != null)
            {
                hoThanBadge.gameObject.SetActive(false);
                EditorUtility.SetDirty(hoThanBadge.gameObject);
                modified = true;
                boundLog.Add("TopHUD: đã ẩn nhãn HoThanBadge");
            }

            Transform hoThanStatus = FindTransformByNameInScene(scene, "HoThanStatusText");
            if (hoThanStatus != null)
            {
                hoThanStatus.gameObject.SetActive(false);
                EditorUtility.SetDirty(hoThanStatus.gameObject);
                modified = true;
                boundLog.Add("TalismanTray_Left: đã ẩn dòng chữ phụ HoThanStatusText");
            }

            Transform talSlotList = FindTransformByNameInScene(scene, "TalismanSlotList");
            if (talSlotList != null)
            {
                SetAnchors(talSlotList, 0.04f, 0.34f, 0.96f, 0.910f);
                modified = true;
            }

            // Gắn UI_Ledger_BookSpread vào Sổ Hóa Vàng và căn chuẩn BookHeader + LeftPage + RightPage lọt đúng viền đỏ
            if (TryGetSpriteExact(uiSprites, "UI_Ledger_BookSpread", out Sprite bookSpreadSpr))
            {
                Transform bookTf = FindTransformByNameInScene(scene, "SoHoaVangBook");
                if (bookTf != null)
                {
                    // Tỉ lệ khung đúng 16:9 (0.78 x 0.78) khớp ảnh 2688x1512, chừa khoảng trống trên cho BookHeader dưới TopHUD
                    SetAnchors(bookTf, 0.11f, 0.08f, 0.89f, 0.86f);

                    Image bookImg = bookTf.GetComponent<Image>();
                    if (bookImg != null)
                    {
                        bookImg.sprite = bookSpreadSpr;
                        bookImg.color = Color.white;
                        bookImg.preserveAspect = false;
                        EditorUtility.SetDirty(bookImg);
                    }

                    // Thanh SỔ HÓA VÀNG khít ngang đúng mép bìa cuốn sổ (X: 0.052..0.948) và nằm ngay phía trên bìa
                    Transform headerTf = bookTf.Find("BookHeader");
                    if (headerTf != null)
                    {
                        SetAnchors(headerTf, 0.052f, 0.912f, 0.948f, 1.015f);
                        ConfigureHeaderChild(headerTf, "BookTitle", 0.02f, 0.10f, 0.28f, 0.90f, 26f);
                        ConfigureHeaderChild(headerTf, "Tab_Rules", 0.29f, 0.16f, 0.46f, 0.84f, 17f);
                        ConfigureHeaderChild(headerTf, "Tab_Signs", 0.47f, 0.16f, 0.62f, 0.84f, 17f);
                        ConfigureHeaderChild(headerTf, "Tab_Journal", 0.63f, 0.16f, 0.82f, 0.84f, 17f);
                        ConfigureHeaderChild(headerTf, "CloseBookBtn", 0.83f, 0.16f, 0.98f, 0.84f, 18f);
                    }

                    // Trang trái: lọt gọn trong khung viền đỏ trái (0.111..0.463, Y: 0.171..0.825) + RectMask2D & ScrollRect chống tràn
                    Transform leftPage = bookTf.Find("LeftPage");
                    if (leftPage != null)
                    {
                        SetAnchors(leftPage, 0.125f, 0.195f, 0.448f, 0.805f);
                        if (leftPage.TryGetComponent(out Image leftImg))
                        {
                            leftImg.color = new Color(0f, 0f, 0f, 0f);
                            leftImg.raycastTarget = true;
                            EditorUtility.SetDirty(leftImg);
                        }

                        if (leftPage.GetComponent<RectMask2D>() == null)
                        {
                            leftPage.gameObject.AddComponent<RectMask2D>();
                        }

                        Transform entryListTf = leftPage.Find("EntryList");
                        if (entryListTf != null)
                        {
                            RectTransform entryListRt = entryListTf as RectTransform;
                            if (entryListRt != null)
                            {
                                entryListRt.anchorMin = new Vector2(0f, 1f);
                                entryListRt.anchorMax = new Vector2(1f, 1f);
                                entryListRt.pivot = new Vector2(0.5f, 1f);
                                entryListRt.offsetMin = Vector2.zero;
                                entryListRt.offsetMax = Vector2.zero;
                                EditorUtility.SetDirty(entryListRt);
                            }

                            VerticalLayoutGroup vlg = entryListTf.GetComponent<VerticalLayoutGroup>();
                            if (vlg != null)
                            {
                                vlg.padding = new RectOffset(8, 8, 8, 8);
                                vlg.spacing = 8f;
                                vlg.childAlignment = TextAnchor.UpperCenter;
                                vlg.childControlWidth = true;
                                vlg.childControlHeight = true;
                                vlg.childForceExpandWidth = true;
                                vlg.childForceExpandHeight = false;
                                EditorUtility.SetDirty(vlg);
                            }

                            ContentSizeFitter fitter = entryListTf.GetComponent<ContentSizeFitter>();
                            if (fitter == null) fitter = entryListTf.gameObject.AddComponent<ContentSizeFitter>();
                            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
                            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
                            EditorUtility.SetDirty(fitter);

                            ScrollRect leftScroll = leftPage.GetComponent<ScrollRect>();
                            if (leftScroll == null) leftScroll = leftPage.gameObject.AddComponent<ScrollRect>();
                            leftScroll.content = entryListRt;
                            leftScroll.viewport = leftPage as RectTransform;
                            leftScroll.horizontal = false;
                            leftScroll.vertical = true;
                            leftScroll.movementType = ScrollRect.MovementType.Clamped;
                            leftScroll.scrollSensitivity = 30f;
                            EditorUtility.SetDirty(leftScroll);
                        }

                        Transform entryTplTf = leftPage.Find("EntryBtnTemplate");
                        if (entryTplTf != null)
                        {
                            LayoutElement le = entryTplTf.GetComponent<LayoutElement>();
                            if (le != null)
                            {
                                le.minHeight = 56f;
                                le.preferredHeight = 56f;
                                EditorUtility.SetDirty(le);
                            }

                            TMP_Text tplLabel = entryTplTf.GetComponentInChildren<TMP_Text>(true);
                            if (tplLabel != null)
                            {
                                tplLabel.fontSize = 17f;
                                tplLabel.enableWordWrapping = true;
                                tplLabel.enableAutoSizing = true;
                                tplLabel.fontSizeMin = 13f;
                                tplLabel.fontSizeMax = 17f;
                                tplLabel.margin = new Vector4(10, 4, 8, 4);
                                EditorUtility.SetDirty(tplLabel);
                            }
                        }
                    }

                    // Trang phải: lọt gọn trong khung viền đỏ phải (0.537..0.889, Y: 0.171..0.825), tách hẳn gáy sổ
                    Transform rightPage = bookTf.Find("RightPage");
                    if (rightPage != null)
                    {
                        SetAnchors(rightPage, 0.552f, 0.195f, 0.875f, 0.805f);
                        if (rightPage.TryGetComponent(out Image rightImg))
                        {
                            rightImg.color = new Color(0f, 0f, 0f, 0f);
                            EditorUtility.SetDirty(rightImg);
                        }

                        Transform titleTf = rightPage.Find("DetailTitle");
                        if (titleTf != null)
                        {
                            SetAnchors(titleTf, 0.03f, 0.83f, 0.97f, 0.98f);
                            TMP_Text titleTxt = titleTf.GetComponent<TMP_Text>();
                            if (titleTxt != null)
                            {
                                titleTxt.fontSize = 23f;
                                titleTxt.enableWordWrapping = true;
                                titleTxt.enableAutoSizing = true;
                                titleTxt.fontSizeMin = 17f;
                                titleTxt.fontSizeMax = 23f;
                                titleTxt.alignment = TextAlignmentOptions.MidlineLeft;
                                EditorUtility.SetDirty(titleTxt);
                            }
                        }

                        Transform bodyScrollTf = rightPage.Find("DetailBodyScrollView");
                        if (bodyScrollTf != null)
                        {
                            SetAnchors(bodyScrollTf, 0.03f, 0.03f, 0.97f, 0.81f);
                            TMP_Text bodyTxt = bodyScrollTf.GetComponentInChildren<TMP_Text>(true);
                            if (bodyTxt != null)
                            {
                                bodyTxt.fontSize = 19f;
                                bodyTxt.lineSpacing = 6f;
                                bodyTxt.enableWordWrapping = true;
                                EditorUtility.SetDirty(bodyTxt);
                            }
                        }

                        // R2-H2: Tạo DetailIllustration trên RightPage và gắn vào LedgerUI.detailIllustration để hiện ảnh Ledger_10 & Ledger_12
                        Transform detailIllusTf = rightPage.Find("DetailIllustration");
                        if (detailIllusTf == null)
                        {
                            GameObject illusObj = new GameObject("DetailIllustration", typeof(RectTransform), typeof(Image));
                            illusObj.transform.SetParent(rightPage, false);
                            detailIllusTf = illusObj.transform;
                        }
                        SetAnchors(detailIllusTf, 0.06f, 0.48f, 0.94f, 0.81f);
                        Image detailIllusImg = detailIllusTf.GetComponent<Image>();
                        detailIllusImg.color = Color.white;
                        detailIllusImg.preserveAspect = true;
                        detailIllusImg.raycastTarget = false;
                        detailIllusTf.gameObject.SetActive(false);
                        EditorUtility.SetDirty(detailIllusImg);

                        LedgerUI ledgerCtrl = FindComponentInScene<LedgerUI>(scene);
                        if (ledgerCtrl != null)
                        {
                            SerializedObject ledgerSo = new SerializedObject(ledgerCtrl);
                            SerializedProperty illusProp = ledgerSo.FindProperty("detailIllustration");
                            if (illusProp != null)
                            {
                                illusProp.objectReferenceValue = detailIllusImg;
                                ledgerSo.ApplyModifiedPropertiesWithoutUndo();
                                EditorUtility.SetDirty(ledgerCtrl);
                            }
                        }
                    }

                    modified = true;
                    boundLog.Add("LedgerUI: SoHoaVangBook ← UI_Ledger_BookSpread (khớp BookHeader, viền đỏ & DetailIllustration)");
                }
            }

            // ------------------------------------------------------------
            // 4. R2-M1 (PHƯƠNG ÁN A), R2-M2, R2-H3 & PHẦN A+B (SETTINGS + JUICE):
            //    - Nút Cài Đặt trên TopHUD + SettingsOverlay dùng chung (nối vào HUDController & DialogueUI)
            //    - CanvasGroup trên CustomerRoot, ScreenFlashOverlay & SceneFadeOverlay (nối vào CustomerStageUI, HUDController, NightFlowController)
            //    - Chỉ giữ 1 lớp overlay toàn màn hình duy nhất (PaperGrainVignetteOverlay), tắt _Lighting2D thừa & nối OilLampFlicker2D
            //    - Chuẩn hóa Sibling Order toàn bộ GameplayCanvas
            // ------------------------------------------------------------
            if (canvas != null)
            {
                // 4a. Gắn CanvasGroup cho CustomerRoot & tạo ScreenFlashOverlay / SceneFadeOverlay (Juice)
                CanvasGroup customerCg = null;
                if (customerRoot != null)
                {
                    customerCg = customerRoot.GetComponent<CanvasGroup>();
                    if (customerCg == null) customerCg = customerRoot.gameObject.AddComponent<CanvasGroup>();
                    customerCg.alpha = 1f;
                    EditorUtility.SetDirty(customerCg);
                }

                Image screenFlashImg = EnsureFullscreenEffectImage(canvas.transform, "ScreenFlashOverlay", activeByDefault: true);
                Image sceneFadeImg = EnsureFullscreenEffectImage(canvas.transform, "SceneFadeOverlay", activeByDefault: false);

                SerializedObject stageJuiceSo = new SerializedObject(stageUI);
                SerializedProperty pCustCg = stageJuiceSo.FindProperty("customerCanvasGroup");
                SerializedProperty pShake = stageJuiceSo.FindProperty("shakeTargetRect");
                SerializedProperty pFlash = stageJuiceSo.FindProperty("screenFlashOverlay");
                if (pCustCg != null && customerCg != null) pCustCg.objectReferenceValue = customerCg;
                if (pShake != null) pShake.objectReferenceValue = stageLayer as RectTransform;
                if (pFlash != null) pFlash.objectReferenceValue = screenFlashImg;
                stageJuiceSo.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(stageUI);

                if (nightFlow != null)
                {
                    SerializedObject flowFadeSo = new SerializedObject(nightFlow);
                    SerializedProperty pFade = flowFadeSo.FindProperty("sceneFadeOverlay");
                    if (pFade != null)
                    {
                        pFade.objectReferenceValue = sceneFadeImg;
                        flowFadeSo.ApplyModifiedPropertiesWithoutUndo();
                        EditorUtility.SetDirty(nightFlow);
                    }
                }

                // 4b. Thêm nút Cài Đặt cạnh nút Menu trên TopHUD + dựng SettingsOverlay trên GameplayCanvas
                SettingsUI gameplaySettingsUi = EnsureSettingsOverlay(canvas.transform);
                Transform topHudTf = canvas.transform.Find("TopHUD");
                Button hudSettingsBtn = null;
                if (topHudTf != null)
                {
                    SetAnchors(topHudTf.Find("OpenLedgerBtn"), 0.720f, 0.15f, 0.825f, 0.85f);
                    hudSettingsBtn = EnsureNamedButton(
                        topHudTf,
                        "SettingsBtn",
                        "Cài Đặt",
                        new Color(0.24f, 0.20f, 0.16f, 1f),
                        new Color(0.902f, 0.835f, 0.663f, 1f),
                        19f,
                        useBoldFont: false,
                        0.833f, 0.15f, 0.910f, 0.85f);
                    SetAnchors(topHudTf.Find("MenuBtn"), 0.918f, 0.15f, 0.988f, 0.85f);
                }

                if (hud != null)
                {
                    SerializedObject hudSettingsSo = new SerializedObject(hud);
                    SerializedProperty pHudSetBtn = hudSettingsSo.FindProperty("settingsButton");
                    SerializedProperty pHudSetUi = hudSettingsSo.FindProperty("settingsUI");
                    SerializedProperty pHudStage = hudSettingsSo.FindProperty("customerStageUI");
                    if (pHudSetBtn != null && hudSettingsBtn != null) pHudSetBtn.objectReferenceValue = hudSettingsBtn;
                    if (pHudSetUi != null && gameplaySettingsUi != null) pHudSetUi.objectReferenceValue = gameplaySettingsUi;
                    if (pHudStage != null) pHudStage.objectReferenceValue = stageUI;
                    hudSettingsSo.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(hud);
                }

                // 4c. Gắn OilLampFlicker2D trực tiếp lên OilLampGlow_UI và vô hiệu hóa _Lighting2D thừa (Canvas Overlay)
                Transform lampGlowTf = canvas.transform.Find("OilLampGlow_UI");
                OilLampFlicker2D activeFlicker = null;
                if (lampGlowTf != null)
                {
                    Graphic glowGraphic = lampGlowTf.GetComponent<Graphic>();
                    activeFlicker = lampGlowTf.GetComponent<OilLampFlicker2D>();
                    if (activeFlicker == null) activeFlicker = lampGlowTf.gameObject.AddComponent<OilLampFlicker2D>();

                    SerializedObject flickerSo = new SerializedObject(activeFlicker);
                    SerializedProperty propLamp = flickerSo.FindProperty("oilLampLight");
                    SerializedProperty propAmbient = flickerSo.FindProperty("ambientGlobalLight");
                    SerializedProperty propUiGlow = flickerSo.FindProperty("uiLampGlowGraphic");
                    if (propLamp != null) propLamp.objectReferenceValue = null;
                    if (propAmbient != null) propAmbient.objectReferenceValue = null;
                    if (propUiGlow != null && glowGraphic != null) propUiGlow.objectReferenceValue = glowGraphic;
                    flickerSo.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(activeFlicker);
                    boundLog.Add("GameplayScene: OilLampFlicker2D gắn trực tiếp trên OilLampGlow_UI");
                }

                Transform lightingRoot = FindTransformByNameInScene(scene, "_Lighting2D");
                if (lightingRoot != null && lightingRoot.gameObject.activeSelf)
                {
                    lightingRoot.gameObject.SetActive(false);
                    EditorUtility.SetDirty(lightingRoot.gameObject);
                    boundLog.Add("GameplayScene: đã tắt cụm _Lighting2D thừa trên Canvas Overlay");
                }

                TalismanController talismanCtrl = FindComponentInScene<TalismanController>(scene);
                if (talismanCtrl != null && activeFlicker != null)
                {
                    SerializedObject talSo = new SerializedObject(talismanCtrl);
                    SerializedProperty flickerProp = talSo.FindProperty("oilLampFlicker");
                    if (flickerProp != null)
                    {
                        flickerProp.objectReferenceValue = activeFlicker;
                        talSo.ApplyModifiedPropertiesWithoutUndo();
                        EditorUtility.SetDirty(talismanCtrl);
                        boundLog.Add("TalismanController: nối OilLampFlicker2D (bùng sáng đèn dầu khi dùng Bùa Soi Bóng)");
                    }
                }

                // 4d. Nối các modal overlay (kể cả SettingsUI) vào DialogueUI để chặn Space/Enter tua thoại xuyên popup
                DialogueUI dialogueCtrl = FindComponentInScene<DialogueUI>(scene);
                if (dialogueCtrl != null)
                {
                    SerializedObject dlgSo = new SerializedObject(dialogueCtrl);
                    LedgerUI ledgerRef = FindComponentInScene<LedgerUI>(scene);
                    ConfirmDialogUI confirmRef = FindComponentInScene<ConfirmDialogUI>(scene);
                    SerializedProperty pLedger = dlgSo.FindProperty("ledgerUI");
                    SerializedProperty pConfirm = dlgSo.FindProperty("confirmDialogUI");
                    SerializedProperty pStage = dlgSo.FindProperty("customerStageUI");
                    SerializedProperty pSettings = dlgSo.FindProperty("settingsUI");
                    if (pLedger != null) pLedger.objectReferenceValue = ledgerRef;
                    if (pConfirm != null) pConfirm.objectReferenceValue = confirmRef;
                    if (pStage != null) pStage.objectReferenceValue = stageUI;
                    if (pSettings != null) pSettings.objectReferenceValue = gameplaySettingsUi;
                    dlgSo.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(dialogueCtrl);
                }

                // 4e. Phương án A (R2-M1): Chỉ giữ duy nhất 1 lớp overlay toàn màn hình
                Transform vignetteOverlay = canvas.transform.Find("PaperGrainVignetteOverlay");
                Transform legacyGrainOverlay = canvas.transform.Find("PaperGrainOverlay");
                if (vignetteOverlay != null)
                {
                    vignetteOverlay.gameObject.SetActive(true);
                    if (vignetteOverlay.TryGetComponent(out Graphic vg)) vg.raycastTarget = false;
                    if (legacyGrainOverlay != null)
                    {
                        legacyGrainOverlay.gameObject.SetActive(false);
                        EditorUtility.SetDirty(legacyGrainOverlay.gameObject);
                    }
                    boundLog.Add("GameplayScene: chỉ giữ duy nhất PaperGrainVignetteOverlay (đã tắt PaperGrainOverlay cũ)");
                }
                else if (paperGrainTex != null)
                {
                    // Fallback nếu Scene chưa chạy Bước 7
                    EnsurePaperGrainOverlay(canvas.transform, paperGrainTex, 0.28f);
                    boundLog.Add("GameplayScene: PaperGrainOverlay (Multiply 0.28) ← FX_PaperGrain_Tile");
                }

                // 4f. Chuẩn hóa Sibling Order toàn bộ GameplayCanvas (SettingsOverlay trên Ledger, dưới Toast/Confirm; ScreenFlash & SceneFade dưới PaperGrainVignetteOverlay)
                string[] orderedCanvasChildren =
                {
                    "ShopBackground",
                    "CustomerStageLayer",
                    "OilLampGlow_UI",
                    "TalismanTray_Left",
                    "DecisionPanel_Right",
                    "OfferingPickerPopup",
                    "DialogueBox_Bottom",
                    "InspectPopupOverlay",
                    "NightSummaryOverlay",
                    "InterNightShopOverlay",
                    "TopHUD",
                    "LedgerOverlay",
                    "SettingsOverlay",
                    "ToastPanel",
                    "ConfirmDialogOverlay",
                    "ScreenFlashOverlay",
                    "SceneFadeOverlay",
                    "PaperGrainVignetteOverlay",
                    "PaperGrainOverlay"
                };

                int siblingIndex = 0;
                foreach (string childName in orderedCanvasChildren)
                {
                    Transform childTf = canvas.transform.Find(childName);
                    if (childTf != null)
                    {
                        childTf.SetSiblingIndex(siblingIndex++);
                        EditorUtility.SetDirty(childTf);
                    }
                }

                modified = true;
                boundLog.Add("GameplayScene: đã gắn SettingsUI (TopHUD), ScreenFlashOverlay, SceneFadeOverlay & chuẩn hóa Sibling Order");
            }

            return modified;
        }

        // ============================================================
        // HÀM TIỆN ÍCH SCENE, SETTINGS UI, JUICE OVERLAY & SPRITE
        // ============================================================

        private static Image EnsureFullscreenEffectImage(Transform canvasRoot, string objName, bool activeByDefault)
        {
            Transform existing = canvasRoot.Find(objName);
            GameObject obj = existing != null
                ? existing.gameObject
                : new GameObject(objName, typeof(RectTransform), typeof(Image));
            if (existing == null)
            {
                obj.transform.SetParent(canvasRoot, false);
            }

            SetAnchors(obj.transform, 0f, 0f, 1f, 1f);
            Image img = obj.GetComponent<Image>();
            if (img == null) img = obj.AddComponent<Image>();
            img.sprite = null;
            img.color = new Color(0f, 0f, 0f, 0f);
            img.raycastTarget = false;
            obj.SetActive(activeByDefault);
            EditorUtility.SetDirty(img);
            return img;
        }

        private static SettingsUI EnsureSettingsOverlay(Transform canvasRoot)
        {
            // Xóa bản cũ (nếu có) để tái dựng sạch 100% đúng bố cục & tham chiếu tiếng Việt (idempotent)
            Transform existing = canvasRoot.Find("SettingsOverlay");
            if (existing != null)
            {
                UnityEngine.Object.DestroyImmediate(existing.gameObject);
            }

            TMP_FontAsset boldFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BoldFontPath);
            TMP_FontAsset uiFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiFontPath) ?? boldFont;

            Color colBackdrop = new Color(0.03f, 0.04f, 0.04f, 0.80f);
            Color colWoodDark = new Color(0.18f, 0.13f, 0.10f, 0.98f);
            Color colHeader = new Color(0.11f, 0.09f, 0.08f, 0.98f);
            Color colVermilion = new Color(0.722f, 0.196f, 0.153f, 1f);
            Color colWarmGold = new Color(0.910f, 0.773f, 0.431f, 1f);
            Color colDoPaper = new Color(0.902f, 0.835f, 0.663f, 1f);

            GameObject overlayObj = new GameObject("SettingsOverlay", typeof(RectTransform), typeof(Image), typeof(SettingsUI));
            overlayObj.transform.SetParent(canvasRoot, false);
            SetAnchors(overlayObj.transform, 0f, 0f, 1f, 1f);
            Image overlayBg = overlayObj.GetComponent<Image>();
            overlayBg.color = colBackdrop;
            overlayBg.raycastTarget = true;

            SettingsUI settingsUi = overlayObj.GetComponent<SettingsUI>();

            GameObject cardObj = new GameObject("SettingsCard", typeof(RectTransform), typeof(Image));
            cardObj.transform.SetParent(overlayObj.transform, false);
            SetAnchors(cardObj.transform, 0.25f, 0.19f, 0.75f, 0.83f);
            cardObj.GetComponent<Image>().color = colWoodDark;

            // Header
            GameObject headerObj = new GameObject("Header", typeof(RectTransform), typeof(Image));
            headerObj.transform.SetParent(cardObj.transform, false);
            SetAnchors(headerObj.transform, 0f, 0.84f, 1f, 1f);
            headerObj.GetComponent<Image>().color = colHeader;

            CreateVietnameseTmpText("Title", headerObj.transform, boldFont, "CÀI ĐẶT", 28f, colWarmGold,
                TextAlignmentOptions.Center, 0.05f, 0.10f, 0.95f, 0.90f);

            // 3 dòng Slider âm lượng
            CreateSettingsSliderRow(cardObj.transform, "BgmRow", "Nhạc Nền (BGM)", uiFont, colDoPaper, colWarmGold,
                0.66f, 0.78f, out Slider bgmSlider, out TMP_Text bgmPercent);
            CreateSettingsSliderRow(cardObj.transform, "AmbienceRow", "Môi Trường (Mưa/Sông)", uiFont, colDoPaper, colWarmGold,
                0.51f, 0.63f, out Slider ambSlider, out TMP_Text ambPercent);
            CreateSettingsSliderRow(cardObj.transform, "SfxRow", "Hiệu Ứng (SFX)", uiFont, colDoPaper, colWarmGold,
                0.36f, 0.48f, out Slider sfxSlider, out TMP_Text sfxPercent);

            // Dòng chuyển Toàn màn hình / Cửa sổ
            CreateVietnameseTmpText("DisplayLabel", cardObj.transform, uiFont, "Hiển Thị", 20f, colDoPaper,
                TextAlignmentOptions.MidlineLeft, 0.06f, 0.21f, 0.38f, 0.32f);
            Button fullscreenBtn = EnsureNamedButton(
                cardObj.transform,
                "FullscreenToggleBtn",
                "Toàn màn hình (Bật)",
                new Color(0.27f, 0.20f, 0.14f, 1f),
                colWarmGold,
                19f,
                useBoldFont: false,
                0.40f, 0.22f, 0.94f, 0.31f);
            TMP_Text fullscreenLabel = fullscreenBtn.GetComponentInChildren<TMP_Text>(true);

            // Hàng nút đáy: Mặc Định & Đóng (Esc)
            Button resetBtn = EnsureNamedButton(
                cardObj.transform,
                "ResetDefaultBtn",
                "Mặc Định",
                new Color(0.24f, 0.22f, 0.20f, 1f),
                colDoPaper,
                20f,
                useBoldFont: false,
                0.08f, 0.05f, 0.46f, 0.155f);
            Button closeBtn = EnsureNamedButton(
                cardObj.transform,
                "CloseBtn",
                "Đóng (Esc)",
                colVermilion,
                Color.white,
                20f,
                useBoldFont: true,
                0.54f, 0.05f, 0.92f, 0.155f);

            SerializedObject so = new SerializedObject(settingsUi);
            so.FindProperty("rootPanel").objectReferenceValue = overlayObj;
            so.FindProperty("bgmSlider").objectReferenceValue = bgmSlider;
            so.FindProperty("bgmPercentText").objectReferenceValue = bgmPercent;
            so.FindProperty("ambienceSlider").objectReferenceValue = ambSlider;
            so.FindProperty("ambiencePercentText").objectReferenceValue = ambPercent;
            so.FindProperty("sfxSlider").objectReferenceValue = sfxSlider;
            so.FindProperty("sfxPercentText").objectReferenceValue = sfxPercent;
            so.FindProperty("fullscreenToggleButton").objectReferenceValue = fullscreenBtn;
            so.FindProperty("fullscreenStatusLabel").objectReferenceValue = fullscreenLabel;
            so.FindProperty("resetDefaultButton").objectReferenceValue = resetBtn;
            so.FindProperty("closeButton").objectReferenceValue = closeBtn;
            so.ApplyModifiedPropertiesWithoutUndo();

            overlayObj.SetActive(false);
            EditorUtility.SetDirty(settingsUi);
            return settingsUi;
        }

        private static void CreateSettingsSliderRow(
            Transform parent,
            string rowName,
            string labelText,
            TMP_FontAsset font,
            Color textColor,
            Color fillColor,
            float minY,
            float maxY,
            out Slider slider,
            out TMP_Text percentText)
        {
            GameObject rowObj = new GameObject(rowName, typeof(RectTransform));
            rowObj.transform.SetParent(parent, false);
            SetAnchors(rowObj.transform, 0.06f, minY, 0.94f, maxY);

            CreateVietnameseTmpText("Label", rowObj.transform, font, labelText, 20f, textColor,
                TextAlignmentOptions.MidlineLeft, 0.00f, 0.10f, 0.38f, 0.90f);

            GameObject sliderObj = new GameObject("Slider", typeof(RectTransform), typeof(Slider));
            sliderObj.transform.SetParent(rowObj.transform, false);
            SetAnchors(sliderObj.transform, 0.39f, 0.18f, 0.84f, 0.82f);

            GameObject bgObj = new GameObject("Background", typeof(RectTransform), typeof(Image));
            bgObj.transform.SetParent(sliderObj.transform, false);
            SetAnchors(bgObj.transform, 0f, 0.34f, 1f, 0.66f);
            bgObj.GetComponent<Image>().color = new Color(0.10f, 0.08f, 0.07f, 1f);

            GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(sliderObj.transform, false);
            SetAnchors(fillArea.transform, 0f, 0.34f, 1f, 0.66f);

            GameObject fillObj = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillObj.transform.SetParent(fillArea.transform, false);
            SetAnchors(fillObj.transform, 0f, 0f, 1f, 1f);
            fillObj.GetComponent<Image>().color = fillColor;

            GameObject handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(sliderObj.transform, false);
            SetAnchors(handleArea.transform, 0.02f, 0.12f, 0.98f, 0.88f);

            GameObject handleObj = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handleObj.transform.SetParent(handleArea.transform, false);
            RectTransform handleRt = handleObj.GetComponent<RectTransform>();
            handleRt.anchorMin = new Vector2(0f, 0f);
            handleRt.anchorMax = new Vector2(0f, 1f);
            handleRt.sizeDelta = new Vector2(22f, 0f);
            handleRt.anchoredPosition = Vector2.zero;
            Image handleImg = handleObj.GetComponent<Image>();
            handleImg.color = textColor;

            slider = sliderObj.GetComponent<Slider>();
            slider.fillRect = fillObj.GetComponent<RectTransform>();
            slider.handleRect = handleRt;
            slider.targetGraphic = handleImg;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.wholeNumbers = false;
            slider.value = 0.7f;
            Navigation nav = slider.navigation;
            nav.mode = Navigation.Mode.None;
            slider.navigation = nav;

            percentText = CreateVietnameseTmpText("PercentText", rowObj.transform, font, "70%", 19f, fillColor,
                TextAlignmentOptions.MidlineRight, 0.85f, 0.10f, 1.00f, 0.90f);
        }

        private static Button EnsureNamedButton(
            Transform parent,
            string buttonName,
            string labelText,
            Color bgColor,
            Color textColor,
            float fontSize,
            bool useBoldFont,
            float minX,
            float minY,
            float maxX,
            float maxY)
        {
            TMP_FontAsset boldFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BoldFontPath);
            TMP_FontAsset uiFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiFontPath) ?? boldFont;
            TMP_FontAsset chosenFont = useBoldFont ? (boldFont ?? uiFont) : uiFont;

            Transform existing = parent.Find(buttonName);
            GameObject btnObj;
            if (existing != null)
            {
                btnObj = existing.gameObject;
            }
            else
            {
                btnObj = new GameObject(buttonName, typeof(RectTransform), typeof(Image), typeof(Button));
                btnObj.transform.SetParent(parent, false);
            }

            SetAnchors(btnObj.transform, minX, minY, maxX, maxY);

            Image bg = btnObj.GetComponent<Image>();
            if (bg == null) bg = btnObj.AddComponent<Image>();
            bg.color = bgColor;
            EditorUtility.SetDirty(bg);

            Button btn = btnObj.GetComponent<Button>();
            if (btn == null) btn = btnObj.AddComponent<Button>();
            btn.targetGraphic = bg;
            Navigation nav = btn.navigation;
            nav.mode = Navigation.Mode.None;
            btn.navigation = nav;
            EditorUtility.SetDirty(btn);

            Transform lblTf = btnObj.transform.Find("Label");
            if (lblTf == null)
            {
                CreateVietnameseTmpText("Label", btnObj.transform, chosenFont, labelText, fontSize, textColor,
                    TextAlignmentOptions.Center, 0.04f, 0.04f, 0.96f, 0.96f);
            }
            else if (lblTf.TryGetComponent(out TextMeshProUGUI existingTmp))
            {
                existingTmp.text = labelText;
                existingTmp.fontSize = fontSize;
                existingTmp.color = textColor;
                AssignVietnameseFont(existingTmp, chosenFont);
            }

            return btn;
        }

        private static TMP_Text CreateVietnameseTmpText(
            string name,
            Transform parent,
            TMP_FontAsset font,
            string content,
            float fontSize,
            Color color,
            TextAlignmentOptions alignment,
            float minX,
            float minY,
            float maxX,
            float maxY)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(parent, false);
            SetAnchors(obj.transform, minX, minY, maxX, maxY);

            TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
            AssignVietnameseFont(tmp, font);
            tmp.text = content;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = alignment;
            tmp.enableWordWrapping = true;
            tmp.richText = true;
            tmp.raycastTarget = false;
            EditorUtility.SetDirty(tmp);
            return tmp;
        }

        private static void AssignVietnameseFont(TextMeshProUGUI tmp, TMP_FontAsset font)
        {
            if (tmp == null || font == null) return;
            tmp.font = font;
            if (font.material != null) tmp.fontSharedMaterial = font.material;

            SerializedObject so = new SerializedObject(tmp);
            so.FindProperty("m_fontAsset").objectReferenceValue = font;
            if (font.material != null) so.FindProperty("m_sharedMaterial").objectReferenceValue = font.material;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsurePaperGrainOverlay(Transform canvasRoot, Texture2D grainTex, float multiplyStrength)
        {
            Transform existing = canvasRoot.Find("PaperGrainOverlay");
            GameObject obj;
            if (existing != null)
            {
                obj = existing.gameObject;
            }
            else
            {
                obj = new GameObject("PaperGrainOverlay", typeof(RectTransform), typeof(RawImage));
                obj.transform.SetParent(canvasRoot, false);
            }

            obj.transform.SetAsLastSibling();
            SetAnchors(obj.transform, 0f, 0f, 1f, 1f);

            Material multiplyMat = EnsurePaperGrainMultiplyMaterial();
            RawImage raw = obj.GetComponent<RawImage>();
            raw.texture = grainTex;
            raw.material = multiplyMat;
            // Nếu có shader Multiply thì dùng cường độ multiplyStrength (0.25..0.28); fallback cực nhẹ 0.015 để không đục màn
            raw.color = multiplyMat != null
                ? new Color(1f, 1f, 1f, multiplyStrength)
                : new Color(1f, 1f, 1f, 0.015f);
            raw.uvRect = new Rect(0f, 0f, 3.75f, 2.11f);
            raw.raycastTarget = false;
            EditorUtility.SetDirty(raw);
        }

        private static Material EnsurePaperGrainMultiplyMaterial()
        {
            Shader shader = Shader.Find(PaperGrainShaderName);
            if (shader == null && File.Exists(PaperGrainShaderPath))
            {
                AssetDatabase.ImportAsset(PaperGrainShaderPath, ImportAssetOptions.ForceUpdate);
                shader = AssetDatabase.LoadAssetAtPath<Shader>(PaperGrainShaderPath) ?? Shader.Find(PaperGrainShaderName);
            }

            if (shader == null)
            {
                Debug.LogWarning($"[ArtAutoBindTool] Không tìm thấy shader '{PaperGrainShaderName}' tại {PaperGrainShaderPath}.");
                return null;
            }

            Material mat = AssetDatabase.LoadAssetAtPath<Material>(PaperGrainMaterialPath);
            if (mat == null)
            {
                mat = new Material(shader) { name = "UI_PaperGrainMultiply" };
                AssetDatabase.CreateAsset(mat, PaperGrainMaterialPath);
                AssetDatabase.SaveAssets();
            }
            else if (mat.shader != shader)
            {
                mat.shader = shader;
                EditorUtility.SetDirty(mat);
            }

            return mat;
        }

        private static void ConfigureHeaderChild(
            Transform headerTf, string childName, float minX, float minY, float maxX, float maxY, float fontSize)
        {
            Transform child = headerTf.Find(childName);
            if (child == null) return;
            SetAnchors(child, minX, minY, maxX, maxY);
            TMP_Text txt = child.GetComponentInChildren<TMP_Text>(true);
            if (txt != null)
            {
                txt.fontSize = fontSize;
                EditorUtility.SetDirty(txt);
            }
        }

        private static void EnsureSlotIconImage(Transform slotRoot, Vector2 anchorMin, Vector2 anchorMax)
        {
            Transform existing = slotRoot.Find("IconImage");
            GameObject obj;
            if (existing != null)
            {
                obj = existing.gameObject;
            }
            else
            {
                obj = new GameObject("IconImage", typeof(RectTransform), typeof(Image));
                obj.transform.SetParent(slotRoot, false);
            }

            SetAnchors(obj.transform, anchorMin.x, anchorMin.y, anchorMax.x, anchorMax.y);
            Image img = obj.GetComponent<Image>();
            img.color = Color.white;
            img.preserveAspect = true;
            img.raycastTarget = false;
            EditorUtility.SetDirty(img);
        }

        private static Image ApplyImageSprite(Transform tf, Sprite sprite, bool preserveAspect, bool raycastTarget)
        {
            Image img = tf.GetComponent<Image>();
            if (img == null) img = tf.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = Color.white;
            img.preserveAspect = preserveAspect;
            img.raycastTarget = raycastTarget;
            EditorUtility.SetDirty(img);
            return img;
        }

        private static void SetAnchors(Transform tf, float minX, float minY, float maxX, float maxY)
        {
            RectTransform rt = tf as RectTransform;
            if (rt == null) return;
            rt.anchorMin = new Vector2(minX, minY);
            rt.anchorMax = new Vector2(maxX, maxY);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            EditorUtility.SetDirty(rt);
        }

        private static Dictionary<string, Sprite> IndexSpritesInFolder(string folderPath)
        {
            var map = new Dictionary<string, Sprite>(StringComparer.OrdinalIgnoreCase);
            if (!AssetDatabase.IsValidFolder(folderPath)) return map;

            string[] guids = AssetDatabase.FindAssets("t:Sprite", new[] { folderPath });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (string.IsNullOrEmpty(path)) continue;
                if (path.StartsWith(PlaceholderArtDir, StringComparison.OrdinalIgnoreCase)) continue;

                Sprite spr = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (spr == null) continue;

                string fileKey = Path.GetFileNameWithoutExtension(path);
                if (!string.IsNullOrEmpty(fileKey) && !map.ContainsKey(fileKey))
                {
                    map[fileKey] = spr;
                }
            }

            return map;
        }

        private static bool TryGetSpriteExact(Dictionary<string, Sprite> index, string exactName, out Sprite sprite)
        {
            if (index != null && !string.IsNullOrEmpty(exactName) && index.TryGetValue(exactName, out sprite) && sprite != null)
            {
                return true;
            }
            sprite = null;
            return false;
        }

        private static Sprite FindExactOrPrefixSuffix(
            Dictionary<string, Sprite> index,
            string exactName,
            string prefix,
            string suffix)
        {
            if (TryGetSpriteExact(index, exactName, out Sprite exact))
            {
                return exact;
            }

            foreach (var kv in index)
            {
                if (kv.Key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) &&
                    kv.Key.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
                {
                    return kv.Value;
                }
            }

            return null;
        }

        private static T FindComponentInScene<T>(Scene scene) where T : Component
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                T found = root.GetComponentInChildren<T>(true);
                if (found != null) return found;
            }
            return null;
        }

        private static Transform FindTransformByNameInScene(Scene scene, string targetName)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (Transform tf in root.GetComponentsInChildren<Transform>(true))
                {
                    if (string.Equals(tf.name, targetName, StringComparison.OrdinalIgnoreCase))
                    {
                        return tf;
                    }
                }
            }
            return null;
        }

        private static bool ContainsAny(string text, params string[] keywords)
        {
            if (string.IsNullOrEmpty(text)) return false;
            foreach (string kw in keywords)
            {
                if (text.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            }
            return false;
        }

        private static void PrintSummaryToConsole(string title, string headline, List<string> boundLog, List<string> missingLog)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"========== [ArtAutoBindTool] {title} ==========");
            sb.AppendLine(headline);
            sb.AppendLine($"• Đã gắn ({boundLog.Count}):");
            foreach (string item in boundLog)
            {
                sb.AppendLine($"   + {item}");
            }

            if (missingLog.Count > 0)
            {
                sb.AppendLine($"• Còn thiếu ({missingLog.Count}) — đã giữ nguyên placeholder:");
                foreach (string miss in missingLog)
                {
                    sb.AppendLine($"   - {miss}");
                }
            }
            else
            {
                sb.AppendLine("• Đã đủ 100% file Art, không còn file thiếu!");
            }

            Debug.Log(sb.ToString());
        }
    }
}
#endif
