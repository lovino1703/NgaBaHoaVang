#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using NgaBaHoaVang.Core;
using NgaBaHoaVang.Data;
using NgaBaHoaVang.UI;

namespace NgaBaHoaVang.Editor
{
    /// <summary>
    /// Công cụ Editor cho Bước 5: Tự sinh 5 EndingDataSO theo Ending Matrix trong GDD,
    /// dựng hoàn chỉnh MainMenuScene.unity & EndingScene.unity (font TMP tiếng Việt chuẩn)
    /// và đăng ký đủ 3 scene (MainMenuScene, GameplayScene, EndingScene) vào Build Settings.
    /// Chạy từ menu: NgaBaHoaVang -> 5. Dung MainMenuScene & EndingScene (Buoc 5).
    /// </summary>
    public static class Step5MenuAndEndingSetupTool
    {
        private const string SoRoot = "Assets/_Game/ScriptableObjects";
        private const string DatabasePath = "Assets/_Game/ScriptableObjects/GameDatabase.asset";
        private const string PlaceholderArtDir = "Assets/_Game/Art/UI/GeneratedPlaceholders";
        private const string MainMenuScenePath = "Assets/_Game/Scenes/MainMenuScene.unity";
        private const string GameplayScenePath = "Assets/_Game/Scenes/GameplayScene.unity";
        private const string EndingScenePath = "Assets/_Game/Scenes/EndingScene.unity";
        private const string SerifFontPath = "Assets/_Game/Art/Fonts/VietnameseSerif_SDF.asset";
        private const string BoldFontPath = "Assets/_Game/Art/Fonts/VietnameseSerifBold_SDF.asset";
        private const string UiFontPath = "Assets/_Game/Art/Fonts/VietnameseUI_SDF.asset";

        // Bảng 4 màu chủ đạo theo GDD Mục 5.2
        private static readonly Color ColInkBlack = new Color(0.094f, 0.102f, 0.106f, 1f);      // #181A1B
        private static readonly Color ColRiverMoss = new Color(0.145f, 0.200f, 0.184f, 1f);     // #25332F
        private static readonly Color ColWoodDark = new Color(0.200f, 0.145f, 0.105f, 1f);      // #33251B
        private static readonly Color ColDoPaper = new Color(0.902f, 0.835f, 0.663f, 1f);       // #E6D5A9
        private static readonly Color ColVermilion = new Color(0.722f, 0.196f, 0.153f, 1f);     // #B83227
        private static readonly Color ColWarmGold = new Color(0.910f, 0.773f, 0.431f, 1f);      // #E8C56E

        [MenuItem("NgaBaHoaVang/5. Dung MainMenuScene & EndingScene (Buoc 5)")]
        public static void BuildStep5MenuAndEnding()
        {
            TMP_FontAsset serifCheck = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(SerifFontPath);
            TMP_FontAsset uiCheck = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiFontPath);
            if (serifCheck == null || uiCheck == null)
            {
                EditorUtility.DisplayDialog(
                    "Chưa có TMP Font Tiếng Việt",
                    "Hãy chạy menu 'NgaBaHoaVang -> 1. Tao TMP Font Tieng Viet' trước.",
                    "OK");
                return;
            }

            GameDatabaseSO db = AssetDatabase.LoadAssetAtPath<GameDatabaseSO>(DatabasePath);
            if (db == null)
            {
                EditorUtility.DisplayDialog(
                    "Chưa có GameDatabase.asset",
                    "Hãy chạy menu 'NgaBaHoaVang -> 3. Cap nhat Buoc 3 (Khay Bua & Cua Hang)' trước để tạo GameDatabase.asset và GameplayScene.unity.",
                    "OK");
                return;
            }

            VietnameseFontSetupTool.RegisterFontsInTmpSettings(serifCheck, uiCheck);
            Directory.CreateDirectory(PlaceholderArtDir);

            // 1. Tạo 5 EndingDataSO chuẩn theo Ending Matrix (GDD Mục 3) và gắn vào GameDatabase
            List<EndingDataSO> endings = CreateFiveEndings();
            db.endings = endings;
            EditorUtility.SetDirty(db);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // 2. Dựng EndingScene.unity
            BuildEndingScene(db);

            // 3. Dựng MainMenuScene.unity (mở sẵn cuối cùng để bấm Play test ngay)
            BuildMainMenuScene(db);

            // 4. Đăng ký đủ 3 scene vào Build Settings (MainMenuScene = index 0)
            RegisterScenesInBuildSettings();

            EditorUtility.DisplayDialog(
                "Hoàn tất Bước 5 (MainMenuScene & EndingScene)!",
                "Đã tạo và cấu hình hoàn chỉnh:\n" +
                "- 5 EndingDataSO gắn vào GameDatabase.asset (Ending Gallery 5/5)\n" +
                "- MainMenuScene.unity (Chơi Mới, Tiếp Tục, Chọn Đêm, Bộ Sưu Tập 5/5, Thoát)\n" +
                "- EndingScene.unity (CG Slideshow + lời dẫn chuyện, quay về Menu)\n" +
                "- Đã đăng ký cả 3 scene (MainMenuScene, GameplayScene, EndingScene) vào Build Settings\n\n" +
                "MainMenuScene đang mở sẵn — hãy bấm Play (▶) để kiểm tra ngay!",
                "OK");
        }

        // ============================================================
        // 1. SINH 5 ENDING DATA SO THEO GDD MỤC 3
        // ============================================================

        private static List<EndingDataSO> CreateFiveEndings()
        {
            Sprite cgBad1 = CreatePlaceholderCg("PH_CG_End01_DoKhongNguoi.png", new Color(0.08f, 0.12f, 0.14f), new Color(0.32f, 0.44f, 0.44f));
            Sprite cgBad2 = CreatePlaceholderCg("PH_CG_End02_KeTheMang.png", new Color(0.20f, 0.06f, 0.06f), ColVermilion);
            Sprite cgNorm1 = CreatePlaceholderCg("PH_CG_End03_VongLapChuaTron.png", new Color(0.18f, 0.21f, 0.20f), ColDoPaper);
            Sprite cgNorm2 = CreatePlaceholderCg("PH_CG_End04_CongLyChuaDu.png", new Color(0.24f, 0.22f, 0.17f), ColWarmGold);
            Sprite cgTrue = CreatePlaceholderCg("PH_CG_End05_ChuyenDoBinhYen.png", new Color(0.36f, 0.28f, 0.16f), ColWarmGold);

            var list = new List<EndingDataSO>
            {
                CreateEndingAsset(
                    "Ending_01_DoKhongNguoi.asset",
                    EndingType.DoKhongNguoi,
                    "Đò Không Người",
                    "Bad Ending 1",
                    "Ngọn hồn đăng trên quầy chỉ chịu đựng được vài lần âm khí xâm nhập...",
                    "An cạn kiệt Dương Khí và bị cuốn vào màn sương mù ngoài Bến Cũ. Sáng hôm sau tiệm vẫn mở cửa, nhưng người đứng sau quầy đã không còn là người sống.",
                    cgBad1,
                    new[]
                    {
                        "Ngọn nến cuối cùng trên bàn vụt tắt. Khói nhang lạnh lẽo quấn lấy khung cửa gỗ, hơi sương sông tràn ngập gian tiệm nhỏ.",
                        "Tiếng mái chèo khua nước vang lên ngay ngoài ngõ. An bước ra theo bản năng, rồi bóng dáng dần tan hòa vào màn sương trắng nơi Bến Cũ.",
                        "Sáng hôm sau, người trong ngõ thấy tiệm vàng mã Ngã Ba vẫn sáng đèn mở cửa — nhưng chủ tiệm mới lặng lẽ đứng sau quầy đã không còn hơi ấm người sống."
                    }),

                CreateEndingAsset(
                    "Ending_02_KeTheMang.asset",
                    EndingType.KeTheMang,
                    "Kẻ Thế Mạng",
                    "Bad Ending 2",
                    "Lời dặn mực đỏ ở trang cuối Sổ Hóa Vàng tuyệt đối không phải để đọc cho vui vào Đêm 4.",
                    "Vì đồng ý giao Chiếc Đò Giấy Không Người làm lễ thế mạng ở Đêm 4, sát khí năm xưa bám lấy An. Cuối Đêm Rằm, các oán linh Bến Cũ đồng loạt ập tới.",
                    cgBad2,
                    new[]
                    {
                        "Khi tiếng trống canh cuối Đêm Rằm vang lên, mùi bùn sông tanh nồng bất ngờ bủa vây khắp bốn vách tiệm.",
                        "Sát khí từ lễ thế mạng Đêm 4 đã trói chặt nghiệp quả vụ chìm đò 15 năm trước lên người An. Những oán linh Bến Cũ không còn nhận ra An là nạn nhân năm xưa nữa.",
                        "Cánh cửa gỗ bật tung trong cơn gió lạnh. Ánh đèn dầu tắt lịm giữa tiếng gào khóc vọng lên từ đáy sông."
                    }),

                CreateEndingAsset(
                    "Ending_03_VongLapChuaTron.asset",
                    EndingType.VongLapChuaTron,
                    "Vòng Lặp Chưa Trọn",
                    "Normal Ending 1",
                    "Sống sót qua Đêm Rằm và không sa bẫy Đêm 4, nhưng bí mật Bến Cũ vẫn chưa được hóa giải.",
                    "Sáng 16/7, ngõ phố yên bình trở lại. An sống sót qua 5 đêm, nhưng ông nội vẫn bặt vô âm tín và cuốn Sổ Hóa Vàng lại hiện dòng đếm ngược cho mùa tháng Bảy năm sau.",
                    cgNorm1,
                    new[]
                    {
                        "Ánh nắng sớm ngày 16 tháng Bảy rọi qua khe cửa gỗ. Sương mù ngoài bến sông dần tan, tiếng rao sáng quen thuộc trở lại đầu ngõ.",
                        "An đã trụ vững qua năm đêm thử thách mà không giao nộp Chiếc Đò Không Người, nhưng những oán linh năm xưa vẫn lặng lẽ rời đi trong nước mắt.",
                        "Khi An khép cuốn Sổ Hóa Vàng lại, ở trang cuối bỗng rỉ ra hàng chữ mực đỏ mới: 'Hẹn mùa Rằm tháng Bảy sang năm...'"
                    }),

                CreateEndingAsset(
                    "Ending_04_CongLyChuaDu.asset",
                    EndingType.CongLyChuaDu,
                    "Công Lý Chưa Đủ",
                    "Normal Ending 2",
                    "Vạch trần thủ phạm Đêm 4 và chế tạo Đò Siêu Thoát, nhưng vẫn còn oán linh Bến Cũ bị bỏ sót ở Đêm 5.",
                    "An mang chứng cứ Đêm 4 báo công an khiến kẻ thủ phạm phải trả giá trước pháp luật. Tuy nhiên vì chưa siêu thoát trọn vẹn mọi oán linh, An tự hứa năm sau sẽ hoàn thành nốt chuyến đò.",
                    cgNorm2,
                    new[]
                    {
                        "Rạng sáng 16 tháng Bảy, An đem toàn bộ vật chứng thu được ở Đêm 4 giao cho cơ quan chức năng. Sự thật về vụ cắt dây đò 15 năm trước cuối cùng cũng được phơi bày.",
                        "Kẻ thủ phạm phải trả giá trước pháp luật, ngõ phố trở lại bình yên. Nhưng nhìn Chiếc Đò Siêu Thoát còn khuyết đốm sáng trên góc bàn, lòng An vẫn trĩu nặng.",
                        "Ông nội vẫn chưa trở về, và trang cuối Sổ Hóa Vàng vẫn âm ỉ lời hẹn. An cất kỹ chiếc đò, tự nhủ mùa Rằm năm sau nhất định sẽ đưa nốt những người còn sót lại qua sông."
                    }),

                CreateEndingAsset(
                    "Ending_05_ChuyenDoBinhYen.asset",
                    EndingType.ChuyenDoBinhYen,
                    "Chuyến Đò Bình Yên",
                    "True Ending",
                    "Phơi bày tội ác Đêm 4, hoàn thành Chiếc Đò Siêu Thoát và không bỏ sót bất kỳ Oán linh Bến Cũ nào trong Đêm Rằm.",
                    "Oán khí tan biến hoàn toàn, kẻ thủ phạm sa lưới pháp luật. Lúc bình minh 16/7, ông nội gửi lời từ biệt thanh thản khi chiếc đò chở toàn bộ các nạn nhân năm xưa xuôi dòng bình yên.",
                    cgTrue,
                    new[]
                    {
                        "Khi đốm sáng cuối cùng đáp xuống Chiếc Đò Siêu Thoát, màn sương nặng nề phủ kín Bến Cũ suốt mười lăm năm bỗng tan biến trong tiếng chuông gió thanh thoát.",
                        "Sáng 16 tháng Bảy, chứng cứ của An giúp công an bắt giữ kẻ thủ phạm vụ chìm đò năm xưa. Giữa làn gió sớm ấm áp, giọng nói hiền từ của ông nội khẽ vang lên lời từ biệt an lòng.",
                        "Ngoài mặt sông lấp lánh nắng mai, một chuyến đò bình yên chầm chậm trôi xuôi dòng — chở toàn bộ những người thân và các nạn nhân năm cũ mỉm cười thanh thản."
                    })
            };

            return list;
        }

        private static EndingDataSO CreateEndingAsset(
            string fileName,
            EndingType type,
            string title,
            string category,
            string lockedHint,
            string unlockedSummary,
            Sprite cgSprite,
            string[] narrationSlides)
        {
            EndingDataSO so = CreateOrLoadAsset<EndingDataSO>($"{SoRoot}/Endings/{fileName}");
            so.endingType = type;
            so.endingTitle = title;
            so.categoryLabel = category;
            so.lockedGalleryHint = lockedHint;
            so.unlockedSummary = unlockedSummary;
            so.galleryThumbnail = cgSprite;
            so.slides = new List<EndingSlideData>();

            foreach (string text in narrationSlides)
            {
                so.slides.Add(new EndingSlideData
                {
                    cgSprite = cgSprite,
                    narrationText = text
                });
            }

            EditorUtility.SetDirty(so);
            return so;
        }

        // ============================================================
        // 2. DỰNG MAIN MENU SCENE (16:9 - 1920x1080)
        // ============================================================

        private static void BuildMainMenuScene(GameDatabaseSO db)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Nạp lại TMP Font sau NewScene để đảm bảo Scene lưu đúng font tiếng Việt
            TMP_FontAsset serifFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(SerifFontPath);
            TMP_FontAsset boldFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BoldFontPath) ?? serifFont;
            TMP_FontAsset uiFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiFontPath) ?? serifFont;

            CreateCameraAndEventSystem();

            // Core Managers tồn tại xuyên suốt 3 Scene
            GameObject coreObj = new GameObject("_CoreManagers");
            coreObj.AddComponent<StoryFlagManager>();
            GameManager gm = coreObj.AddComponent<GameManager>();
            SetPrivateField(gm, "database", db);

            GameObject audioObj = new GameObject("_AudioManager");
            audioObj.AddComponent<AudioManager>();

            // Canvas 1920x1080
            Canvas canvas = CreateStandardCanvas("MainMenuCanvas");
            Transform root = canvas.transform;

            // Nền chính theo 4 màu GDD
            RectTransform bg = CreatePanel("Background", root, ColRiverMoss);
            StretchFull(bg);

            RectTransform innerFrame = CreatePanel("InnerFrame", bg, new Color(0.10f, 0.11f, 0.11f, 0.90f));
            innerFrame.anchorMin = new Vector2(0.05f, 0.06f);
            innerFrame.anchorMax = new Vector2(0.95f, 0.94f);
            innerFrame.offsetMin = Vector2.zero;
            innerFrame.offsetMax = Vector2.zero;

            // Dải trang trí đỏ son
            RectTransform accentBar = CreatePanel("AccentLine", innerFrame, ColVermilion);
            accentBar.anchorMin = new Vector2(0.24f, 0.68f);
            accentBar.anchorMax = new Vector2(0.76f, 0.686f);
            accentBar.offsetMin = Vector2.zero;
            accentBar.offsetMax = Vector2.zero;

            // Tiêu đề game
            CreateText("GameTitle", innerFrame, boldFont, "NGÃ BA HÓA VÀNG", 64, ColWarmGold, TextAlignmentOptions.Center,
                new Vector2(0.08f, 0.75f), new Vector2(0.92f, 0.92f));
            CreateText("GameSubtitle", innerFrame, serifFont, "Năm đêm cuối tháng Bảy âm lịch • Tiệm vàng mã cuối ngõ sát Bến Cũ", 24, ColDoPaper,
                TextAlignmentOptions.Center, new Vector2(0.10f, 0.64f), new Vector2(0.90f, 0.71f));

            // Cột 5 nút điều hướng chính
            Button btnNewGame = CreateButton("Btn_NewGame", innerFrame, ColVermilion, boldFont, "Chơi Mới", 26, Color.white,
                new Vector2(0.32f, 0.54f), new Vector2(0.68f, 0.63f));
            Button btnContinue = CreateButton("Btn_Continue", innerFrame, ColWoodDark, boldFont, "Tiếp Tục", 24, ColDoPaper,
                new Vector2(0.32f, 0.43f), new Vector2(0.68f, 0.515f));
            Button btnNightSelect = CreateButton("Btn_NightSelect", innerFrame, ColWoodDark, boldFont, "Chọn Đêm (Khóa)", 24, ColDoPaper,
                new Vector2(0.32f, 0.32f), new Vector2(0.68f, 0.405f));
            Button btnEndingGallery = CreateButton("Btn_EndingGallery", innerFrame, ColWoodDark, boldFont, "Bộ Sưu Tập Kết Thúc (0/5)", 24, ColDoPaper,
                new Vector2(0.32f, 0.21f), new Vector2(0.68f, 0.295f));
            Button btnQuit = CreateButton("Btn_Quit", innerFrame, new Color(0.20f, 0.20f, 0.22f, 1f), uiFont, "Thoát Trò Chơi", 22, Color.white,
                new Vector2(0.38f, 0.11f), new Vector2(0.62f, 0.185f));

            TMP_Text statusHint = CreateText("StatusHintText", innerFrame, uiFont, "", 18, new Color(0.85f, 0.80f, 0.68f, 0.88f),
                TextAlignmentOptions.Center, new Vector2(0.10f, 0.03f), new Vector2(0.90f, 0.09f));

            // Popup Chọn Đêm, Popup Bộ Sưu Tập Kết Thúc & Hộp thoại xác nhận dùng chung (nằm trên cùng)
            NightSelectUI nightSelectUI = BuildNightSelectPopup(root, boldFont, uiFont);
            EndingGalleryUI endingGalleryUI = BuildEndingGalleryPopup(root, serifFont, boldFont, uiFont);
            ConfirmDialogUI confirmDialogUI = BuildConfirmDialogPopup(root, serifFont, boldFont, uiFont);
            SetPrivateField(nightSelectUI, "confirmDialogUI", confirmDialogUI);

            // Gắn MainMenuController
            MainMenuController menuCtrl = canvas.gameObject.AddComponent<MainMenuController>();
            SetPrivateField(menuCtrl, "fallbackDatabase", db);
            SetPrivateField(menuCtrl, "newGameButton", btnNewGame);
            SetPrivateField(menuCtrl, "continueButton", btnContinue);
            SetPrivateField(menuCtrl, "continueButtonLabel", btnContinue.GetComponentInChildren<TMP_Text>());
            SetPrivateField(menuCtrl, "nightSelectButton", btnNightSelect);
            SetPrivateField(menuCtrl, "nightSelectButtonLabel", btnNightSelect.GetComponentInChildren<TMP_Text>());
            SetPrivateField(menuCtrl, "endingGalleryButton", btnEndingGallery);
            SetPrivateField(menuCtrl, "endingGalleryButtonLabel", btnEndingGallery.GetComponentInChildren<TMP_Text>());
            SetPrivateField(menuCtrl, "quitButton", btnQuit);
            SetPrivateField(menuCtrl, "statusHintText", statusHint);
            SetPrivateField(menuCtrl, "nightSelectUI", nightSelectUI);
            SetPrivateField(menuCtrl, "endingGalleryUI", endingGalleryUI);
            SetPrivateField(menuCtrl, "confirmDialogUI", confirmDialogUI);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, MainMenuScenePath);
            Debug.Log($"[Step5MenuAndEndingSetupTool] Đã dựng và lưu thành công {MainMenuScenePath}.");
        }

        private static NightSelectUI BuildNightSelectPopup(Transform parent, TMP_FontAsset boldFont, TMP_FontAsset uiFont)
        {
            RectTransform overlay = CreatePanel("NightSelectOverlay", parent, new Color(0.03f, 0.04f, 0.04f, 0.90f));
            StretchFull(overlay);
            NightSelectUI ui = overlay.gameObject.AddComponent<NightSelectUI>();

            RectTransform card = CreatePanel("NightSelectCard", overlay, ColWoodDark);
            card.anchorMin = new Vector2(0.14f, 0.10f);
            card.anchorMax = new Vector2(0.86f, 0.90f);
            card.offsetMin = Vector2.zero;
            card.offsetMax = Vector2.zero;

            RectTransform header = CreatePanel("Header", card, new Color(0.11f, 0.09f, 0.08f, 0.96f));
            header.anchorMin = new Vector2(0.02f, 0.86f);
            header.anchorMax = new Vector2(0.98f, 0.98f);
            header.offsetMin = Vector2.zero;
            header.offsetMax = Vector2.zero;

            CreateText("Title", header, boldFont, "CHỌN ĐÊM (CHECKPOINT)", 28, ColWarmGold, TextAlignmentOptions.MidlineLeft,
                new Vector2(0.03f, 0.10f), new Vector2(0.80f, 0.90f));
            Button closeBtn = CreateButton("CloseBtn", header, ColVermilion, boldFont, "Đóng (X)", 19, Color.white,
                new Vector2(0.84f, 0.18f), new Vector2(0.98f, 0.82f));

            RectTransform listPanel = CreatePanel("NightListPanel", card, new Color(0.12f, 0.10f, 0.09f, 0.94f));
            listPanel.anchorMin = new Vector2(0.02f, 0.11f);
            listPanel.anchorMax = new Vector2(0.98f, 0.84f);
            listPanel.offsetMin = Vector2.zero;
            listPanel.offsetMax = Vector2.zero;

            GameObject listObj = new GameObject("NightListContainer", typeof(RectTransform), typeof(VerticalLayoutGroup));
            listObj.transform.SetParent(listPanel, false);
            StretchFull(listObj.GetComponent<RectTransform>());
            VerticalLayoutGroup vlg = listObj.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(16, 16, 14, 14);
            vlg.spacing = 12f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Template 1 dòng Chọn Đêm
            RectTransform rowTpl = CreatePanel("NightRowTemplate", listPanel, new Color(0.20f, 0.16f, 0.13f, 0.96f));
            LayoutElement rowLe = rowTpl.gameObject.AddComponent<LayoutElement>();
            rowLe.minHeight = 96f;
            rowLe.preferredHeight = 96f;

            CreateText("NightTitleText", rowTpl, boldFont, "ĐÊM 1 (11/7 Âm lịch)", 22, ColWarmGold, TextAlignmentOptions.MidlineLeft,
                new Vector2(0.02f, 0.48f), new Vector2(0.76f, 0.92f));
            CreateText("CheckpointStatusText", rowTpl, uiFont, "Checkpoint sẵn sàng", 17, ColDoPaper, TextAlignmentOptions.MidlineLeft,
                new Vector2(0.02f, 0.08f), new Vector2(0.76f, 0.48f));
            CreateButton("PlayNightButton", rowTpl, ColVermilion, boldFont, "Chơi", 19, Color.white,
                new Vector2(0.78f, 0.18f), new Vector2(0.98f, 0.82f));
            rowTpl.gameObject.SetActive(false);

            TMP_Text hint = CreateText("HintText", card, uiFont, "", 17, ColDoPaper, TextAlignmentOptions.Center,
                new Vector2(0.04f, 0.02f), new Vector2(0.96f, 0.095f));

            SetPrivateField(ui, "rootPanel", overlay.gameObject);
            SetPrivateField(ui, "nightListContainer", listObj.transform);
            SetPrivateField(ui, "nightRowTemplate", rowTpl.gameObject);
            SetPrivateField(ui, "hintText", hint);
            SetPrivateField(ui, "closeButton", closeBtn);

            return ui;
        }

        private static EndingGalleryUI BuildEndingGalleryPopup(
            Transform parent, TMP_FontAsset serifFont, TMP_FontAsset boldFont, TMP_FontAsset uiFont)
        {
            RectTransform overlay = CreatePanel("EndingGalleryOverlay", parent, new Color(0.03f, 0.04f, 0.04f, 0.90f));
            StretchFull(overlay);
            EndingGalleryUI ui = overlay.gameObject.AddComponent<EndingGalleryUI>();

            RectTransform card = CreatePanel("GalleryCard", overlay, ColWoodDark);
            card.anchorMin = new Vector2(0.08f, 0.08f);
            card.anchorMax = new Vector2(0.92f, 0.92f);
            card.offsetMin = Vector2.zero;
            card.offsetMax = Vector2.zero;

            RectTransform header = CreatePanel("Header", card, new Color(0.11f, 0.09f, 0.08f, 0.96f));
            header.anchorMin = new Vector2(0.02f, 0.87f);
            header.anchorMax = new Vector2(0.98f, 0.98f);
            header.offsetMin = Vector2.zero;
            header.offsetMax = Vector2.zero;

            TMP_Text progressTitle = CreateText("ProgressTitle", header, boldFont, "BỘ SƯU TẬP KẾT THÚC (0/5)", 28, ColWarmGold,
                TextAlignmentOptions.MidlineLeft, new Vector2(0.03f, 0.10f), new Vector2(0.80f, 0.90f));
            Button closeBtn = CreateButton("CloseBtn", header, ColVermilion, boldFont, "Đóng (X)", 19, Color.white,
                new Vector2(0.85f, 0.18f), new Vector2(0.98f, 0.82f));

            // Cột trái: 5 ô kết thúc
            RectTransform leftPanel = CreatePanel("EndingListPanel", card, new Color(0.12f, 0.10f, 0.09f, 0.94f));
            leftPanel.anchorMin = new Vector2(0.02f, 0.03f);
            leftPanel.anchorMax = new Vector2(0.38f, 0.85f);
            leftPanel.offsetMin = Vector2.zero;
            leftPanel.offsetMax = Vector2.zero;

            GameObject listObj = new GameObject("EndingListContainer", typeof(RectTransform), typeof(VerticalLayoutGroup));
            listObj.transform.SetParent(leftPanel, false);
            StretchFull(listObj.GetComponent<RectTransform>());
            VerticalLayoutGroup vlg = listObj.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(14, 14, 14, 14);
            vlg.spacing = 12f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            RectTransform slotTplRt = CreatePanel("EndingSlotTemplate", leftPanel, new Color(0.22f, 0.17f, 0.13f, 0.96f));
            Button slotBtn = slotTplRt.gameObject.AddComponent<Button>();
            slotBtn.targetGraphic = slotTplRt.GetComponent<Image>();
            LayoutElement slotLe = slotTplRt.gameObject.AddComponent<LayoutElement>();
            slotLe.minHeight = 112f;
            slotLe.preferredHeight = 112f;

            CreateText("TitleText", slotTplRt, boldFont, "???", 22, ColWarmGold, TextAlignmentOptions.MidlineLeft,
                new Vector2(0.05f, 0.45f), new Vector2(0.95f, 0.90f));
            CreateText("StatusText", slotTplRt, uiFont, "Chưa mở", 16, ColDoPaper, TextAlignmentOptions.MidlineLeft,
                new Vector2(0.05f, 0.08f), new Vector2(0.95f, 0.46f));
            slotTplRt.gameObject.SetActive(false);

            // Cột phải: Chi tiết kết thúc + Thumbnail CG + Nút Xem lại
            RectTransform rightPanel = CreatePanel("EndingDetailPanel", card, new Color(0.11f, 0.09f, 0.08f, 0.95f));
            rightPanel.anchorMin = new Vector2(0.40f, 0.03f);
            rightPanel.anchorMax = new Vector2(0.98f, 0.85f);
            rightPanel.offsetMin = Vector2.zero;
            rightPanel.offsetMax = Vector2.zero;

            RectTransform thumbFrame = CreatePanel("ThumbnailFrame", rightPanel, ColInkBlack);
            thumbFrame.anchorMin = new Vector2(0.05f, 0.48f);
            thumbFrame.anchorMax = new Vector2(0.95f, 0.95f);
            thumbFrame.offsetMin = Vector2.zero;
            thumbFrame.offsetMax = Vector2.zero;

            GameObject thumbObj = new GameObject("ThumbnailImage", typeof(RectTransform), typeof(Image));
            thumbObj.transform.SetParent(thumbFrame, false);
            StretchFull(thumbObj.GetComponent<RectTransform>());
            Image thumbImg = thumbObj.GetComponent<Image>();
            thumbImg.preserveAspect = true;

            TMP_Text detailCat = CreateText("DetailCategory", rightPanel, uiFont, "True Ending", 18, ColVermilion,
                TextAlignmentOptions.MidlineLeft, new Vector2(0.05f, 0.41f), new Vector2(0.95f, 0.47f));
            TMP_Text detailTitle = CreateText("DetailTitle", rightPanel, boldFont, "Kết thúc chưa mở khóa", 28, ColWarmGold,
                TextAlignmentOptions.MidlineLeft, new Vector2(0.05f, 0.34f), new Vector2(0.95f, 0.415f));
            TMP_Text detailBody = CreateText("DetailBody", rightPanel, serifFont, "", 20, ColDoPaper,
                TextAlignmentOptions.TopLeft, new Vector2(0.05f, 0.14f), new Vector2(0.95f, 0.33f));
            detailBody.lineSpacing = 6f;

            Button replayBtn = CreateButton("ReplayEndingBtn", rightPanel, ColVermilion, boldFont, "Xem Lại Kết Thúc", 21, Color.white,
                new Vector2(0.30f, 0.03f), new Vector2(0.70f, 0.12f));

            SetPrivateField(ui, "rootPanel", overlay.gameObject);
            SetPrivateField(ui, "headerProgressText", progressTitle);
            SetPrivateField(ui, "endingListContainer", listObj.transform);
            SetPrivateField(ui, "endingSlotTemplate", slotBtn);
            SetPrivateField(ui, "closeButton", closeBtn);
            SetPrivateField(ui, "detailThumbnailImage", thumbImg);
            SetPrivateField(ui, "detailCategoryText", detailCat);
            SetPrivateField(ui, "detailTitleText", detailTitle);
            SetPrivateField(ui, "detailBodyText", detailBody);
            SetPrivateField(ui, "replayEndingButton", replayBtn);
            SetPrivateField(ui, "replayEndingButtonLabel", replayBtn.GetComponentInChildren<TMP_Text>());

            return ui;
        }

        // ============================================================
        // 3. DỰNG ENDING SCENE (CG SLIDESHOW 16:9)
        // ============================================================

        private static void BuildEndingScene(GameDatabaseSO db)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            TMP_FontAsset serifFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(SerifFontPath);
            TMP_FontAsset boldFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BoldFontPath) ?? serifFont;
            TMP_FontAsset uiFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiFontPath) ?? serifFont;

            CreateCameraAndEventSystem();

            Canvas canvas = CreateStandardCanvas("EndingCanvas");
            Transform root = canvas.transform;

            RectTransform bg = CreatePanel("EndingBackground", root, ColInkBlack);
            StretchFull(bg);

            // Thanh tiêu đề phía trên
            RectTransform topBar = CreatePanel("TopBar", root, new Color(0.11f, 0.09f, 0.08f, 0.94f));
            topBar.anchorMin = new Vector2(0f, 0.89f);
            topBar.anchorMax = new Vector2(1f, 1f);
            topBar.offsetMin = Vector2.zero;
            topBar.offsetMax = Vector2.zero;

            RectTransform catBadge = CreatePanel("CategoryBadge", topBar, ColVermilion);
            catBadge.anchorMin = new Vector2(0.03f, 0.22f);
            catBadge.anchorMax = new Vector2(0.17f, 0.78f);
            catBadge.offsetMin = Vector2.zero;
            catBadge.offsetMax = Vector2.zero;
            TMP_Text catText = CreateText("CategoryText", catBadge, boldFont, "TRUE ENDING", 19, Color.white,
                TextAlignmentOptions.Center, Vector2.zero, Vector2.one);

            TMP_Text titleText = CreateText("EndingTitleText", topBar, boldFont, "Chuyến Đò Bình Yên", 32, ColWarmGold,
                TextAlignmentOptions.MidlineLeft, new Vector2(0.19f, 0.12f), new Vector2(0.72f, 0.88f));
            TMP_Text progressText = CreateText("SlideProgressText", topBar, uiFont, "1 / 3", 21, ColDoPaper,
                TextAlignmentOptions.MidlineRight, new Vector2(0.73f, 0.18f), new Vector2(0.82f, 0.82f));
            Button menuBtn = CreateButton("ReturnMenuBtn", topBar, ColWoodDark, uiFont, "Về Menu Chính", 19, ColDoPaper,
                new Vector2(0.84f, 0.18f), new Vector2(0.97f, 0.82f));
            DisableButtonNavigation(menuBtn);

            // Khung tranh minh họa CG trung tâm
            RectTransform cgFrame = CreatePanel("CGFrame", root, ColWoodDark);
            cgFrame.anchorMin = new Vector2(0.08f, 0.27f);
            cgFrame.anchorMax = new Vector2(0.92f, 0.86f);
            cgFrame.offsetMin = Vector2.zero;
            cgFrame.offsetMax = Vector2.zero;

            GameObject cgObj = new GameObject("CGImage", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            cgObj.transform.SetParent(cgFrame, false);
            RectTransform cgRt = cgObj.GetComponent<RectTransform>();
            cgRt.anchorMin = new Vector2(0.01f, 0.02f);
            cgRt.anchorMax = new Vector2(0.99f, 0.98f);
            cgRt.offsetMin = Vector2.zero;
            cgRt.offsetMax = Vector2.zero;
            Image cgImg = cgObj.GetComponent<Image>();
            cgImg.preserveAspect = true;
            CanvasGroup cgGroup = cgObj.GetComponent<CanvasGroup>();
            cgGroup.alpha = 1f;

            // Hộp lời dẫn chuyện phía dưới
            RectTransform narrBox = CreatePanel("NarrationBox", root, new Color(0.10f, 0.09f, 0.08f, 0.96f));
            narrBox.anchorMin = new Vector2(0.08f, 0.03f);
            narrBox.anchorMax = new Vector2(0.92f, 0.25f);
            narrBox.offsetMin = Vector2.zero;
            narrBox.offsetMax = Vector2.zero;

            TMP_Text narrText = CreateText("NarrationText", narrBox, serifFont, "", 25, ColDoPaper, TextAlignmentOptions.TopLeft,
                new Vector2(0.03f, 0.32f), new Vector2(0.97f, 0.92f));
            narrText.lineSpacing = 8f;

            Button nextBtn = CreateButton("NextSlideBtn", narrBox, ColVermilion, boldFont, "Tiếp Theo >>", 21, Color.white,
                new Vector2(0.73f, 0.06f), new Vector2(0.97f, 0.28f));
            DisableButtonNavigation(nextBtn);

            EndingSceneController ctrl = canvas.gameObject.AddComponent<EndingSceneController>();
            SetPrivateField(ctrl, "fallbackDatabase", db);
            SetPrivateField(ctrl, "fallbackEndingType", EndingType.ChuyenDoBinhYen);
            SetPrivateField(ctrl, "cgImage", cgImg);
            SetPrivateField(ctrl, "categoryBadgeText", catText);
            SetPrivateField(ctrl, "endingTitleText", titleText);
            SetPrivateField(ctrl, "slideProgressText", progressText);
            SetPrivateField(ctrl, "narrationText", narrText);
            SetPrivateField(ctrl, "nextSlideButton", nextBtn);
            SetPrivateField(ctrl, "nextSlideButtonLabel", nextBtn.GetComponentInChildren<TMP_Text>());
            SetPrivateField(ctrl, "returnMenuButton", menuBtn);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, EndingScenePath);
            Debug.Log($"[Step5MenuAndEndingSetupTool] Đã dựng và lưu thành công {EndingScenePath}.");
        }

        // ============================================================
        // 4. ĐĂNG KÝ 3 SCENE VÀO BUILD SETTINGS
        // ============================================================

        private static void RegisterScenesInBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>();
            AddSceneIfExists(scenes, MainMenuScenePath);
            AddSceneIfExists(scenes, GameplayScenePath);
            AddSceneIfExists(scenes, EndingScenePath);

            EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log($"[Step5MenuAndEndingSetupTool] Đã đăng ký {scenes.Count} scene vào Build Settings.");
        }

        private static void AddSceneIfExists(List<EditorBuildSettingsScene> list, string scenePath)
        {
            if (File.Exists(scenePath))
            {
                list.Add(new EditorBuildSettingsScene(scenePath, true));
            }
            else
            {
                Debug.LogWarning($"[Step5MenuAndEndingSetupTool] Không tìm thấy scene '{scenePath}' để thêm vào Build Settings.");
            }
        }

        // ============================================================
        // HỘP THOẠI XÁC NHẬN DÙNG CHUNG & HÀM TIỆN ÍCH DỰNG UI
        // ============================================================

        private static ConfirmDialogUI BuildConfirmDialogPopup(
            Transform parent, TMP_FontAsset serifFont, TMP_FontAsset boldFont, TMP_FontAsset uiFont)
        {
            RectTransform overlay = CreatePanel("ConfirmDialogOverlay", parent, new Color(0f, 0f, 0f, 0.78f));
            StretchFull(overlay);
            ConfirmDialogUI dialog = overlay.gameObject.AddComponent<ConfirmDialogUI>();

            RectTransform card = CreatePanel("ConfirmCard", overlay, ColWoodDark);
            card.anchorMin = new Vector2(0.28f, 0.32f);
            card.anchorMax = new Vector2(0.72f, 0.68f);
            card.offsetMin = Vector2.zero;
            card.offsetMax = Vector2.zero;

            TMP_Text title = CreateText("TitleText", card, boldFont, "Xác Nhận", 28, ColWarmGold, TextAlignmentOptions.Center,
                new Vector2(0.06f, 0.74f), new Vector2(0.94f, 0.92f));
            TMP_Text msg = CreateText("MessageText", card, serifFont, "", 22, ColDoPaper, TextAlignmentOptions.Center,
                new Vector2(0.06f, 0.28f), new Vector2(0.94f, 0.72f));
            msg.lineSpacing = 6f;

            Button cancelBtn = CreateButton("CancelBtn", card, new Color(0.24f, 0.24f, 0.26f, 1f), uiFont, "Hủy", 20, Color.white,
                new Vector2(0.10f, 0.08f), new Vector2(0.46f, 0.23f));
            Button confirmBtn = CreateButton("ConfirmBtn", card, ColVermilion, boldFont, "Xác Nhận", 20, Color.white,
                new Vector2(0.54f, 0.08f), new Vector2(0.90f, 0.23f));
            DisableButtonNavigation(cancelBtn);
            DisableButtonNavigation(confirmBtn);

            SetPrivateField(dialog, "rootPanel", overlay.gameObject);
            SetPrivateField(dialog, "titleText", title);
            SetPrivateField(dialog, "messageText", msg);
            SetPrivateField(dialog, "confirmButton", confirmBtn);
            SetPrivateField(dialog, "confirmButtonLabel", confirmBtn.GetComponentInChildren<TMP_Text>());
            SetPrivateField(dialog, "cancelButton", cancelBtn);
            SetPrivateField(dialog, "cancelButtonLabel", cancelBtn.GetComponentInChildren<TMP_Text>());

            overlay.gameObject.SetActive(false);
            return dialog;
        }

        private static void DisableButtonNavigation(Button button)
        {
            if (button == null) return;
            Navigation nav = button.navigation;
            nav.mode = Navigation.Mode.None;
            button.navigation = nav;
        }

        // ============================================================
        // HÀM TIỆN ÍCH DỰNG UI & ASSET
        // ============================================================

        private static void CreateCameraAndEventSystem()
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            Camera cam = camObj.AddComponent<Camera>();
            cam.orthographic = true;
            cam.backgroundColor = ColInkBlack;
            cam.clearFlags = CameraClearFlags.SolidColor;
            camObj.AddComponent<AudioListener>();
            camObj.transform.position = new Vector3(0, 0, -10);

            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
            esObj.AddComponent<StandaloneInputModule>();
        }

        private static Canvas CreateStandardCanvas(string canvasName)
        {
            GameObject canvasObj = new GameObject(canvasName);
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObj.AddComponent<GraphicRaycaster>();
            return canvas;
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

        private static Sprite CreatePlaceholderCg(string fileName, Color baseColor, Color accentColor)
        {
            string fullPath = $"{PlaceholderArtDir}/{fileName}";
            const int width = 960;
            const int height = 540;
            const int border = 12;

            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            for (int y = 0; y < height; y++)
            {
                float grad = (float)y / height;
                for (int x = 0; x < width; x++)
                {
                    bool isBorder = x < border || x >= width - border || y < border || y >= height - border;
                    Color c = isBorder ? accentColor : Color.Lerp(baseColor * 0.72f, Color.Lerp(baseColor, accentColor, 0.30f), grad);
                    c.a = 1f;
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();

            File.WriteAllBytes(fullPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(fullPath, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(fullPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(fullPath);
        }

        private static RectTransform CreatePanel(string name, Transform parent, Color color)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
            obj.transform.SetParent(parent, false);
            obj.GetComponent<Image>().color = color;
            return obj.GetComponent<RectTransform>();
        }

        private static TMP_Text CreateText(
            string name, Transform parent, TMP_FontAsset font, string content, float fontSize, Color color,
            TextAlignmentOptions alignment, Vector2 anchorMin, Vector2 anchorMax)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(parent, false);
            RectTransform rt = obj.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
            if (font != null)
            {
                tmp.font = font;
                if (font.material != null)
                {
                    tmp.fontSharedMaterial = font.material;
                }

                SerializedObject so = new SerializedObject(tmp);
                so.FindProperty("m_fontAsset").objectReferenceValue = font;
                if (font.material != null)
                {
                    so.FindProperty("m_sharedMaterial").objectReferenceValue = font.material;
                }
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            tmp.text = content;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = alignment;
            tmp.enableWordWrapping = true;
            tmp.richText = true;
            EditorUtility.SetDirty(tmp);
            return tmp;
        }

        private static Button CreateButton(
            string name, Transform parent, Color bgColor, TMP_FontAsset font, string labelText, float fontSize, Color textColor,
            Vector2 anchorMin, Vector2 anchorMax)
        {
            RectTransform rt = CreatePanel(name, parent, bgColor);
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Button btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = rt.GetComponent<Image>();
            CreateText("Label", rt, font, labelText, fontSize, textColor, TextAlignmentOptions.Center,
                new Vector2(0.04f, 0.04f), new Vector2(0.96f, 0.96f));
            return btn;
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName,
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                field.SetValue(target, value);
            }
            else
            {
                Debug.LogWarning($"[Step5MenuAndEndingSetupTool] Không tìm thấy field '{fieldName}' trên {target.GetType().Name}");
            }
        }
    }
}
#endif
