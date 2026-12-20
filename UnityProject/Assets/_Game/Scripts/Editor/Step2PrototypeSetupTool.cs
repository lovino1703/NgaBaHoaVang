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
using NgaBaHoaVang.Gameplay;
using NgaBaHoaVang.UI;

namespace NgaBaHoaVang.Editor
{
    /// <summary>
    /// Công cụ Editor cho Bước 2: Tự động sinh dữ liệu Prototype Đêm 1 (10 vị khách, 6 lá bùa, 5 món lễ, Sổ Hóa Vàng),
    /// hình tạm gọn đẹp theo bảng 4 màu GDD và dựng hoàn chỉnh GameplayScene.unity (16:9).
    /// Chạy từ menu: NgaBaHoaVang -> 2. Dung Prototype Dem 1 & GameplayScene.
    /// </summary>
    public static class Step2PrototypeSetupTool
    {
        private const string SoRoot = "Assets/_Game/ScriptableObjects";
        private const string PlaceholderArtDir = "Assets/_Game/Art/UI/GeneratedPlaceholders";
        private const string GameplayScenePath = "Assets/_Game/Scenes/GameplayScene.unity";
        private const string SerifFontPath = "Assets/_Game/Art/Fonts/VietnameseSerif_SDF.asset";
        private const string BoldFontPath = "Assets/_Game/Art/Fonts/VietnameseSerifBold_SDF.asset";
        private const string UiFontPath = "Assets/_Game/Art/Fonts/VietnameseUI_SDF.asset";

        // Bảng 4 màu chủ đạo theo GDD Mục 5.2
        private static readonly Color ColInkBlack = new Color(0.094f, 0.102f, 0.106f, 1f);      // #181A1B
        private static readonly Color ColRiverMoss = new Color(0.145f, 0.200f, 0.184f, 1f);     // #25332F
        private static readonly Color ColWoodDark = new Color(0.200f, 0.145f, 0.105f, 1f);      // #33251B
        private static readonly Color ColDoPaper = new Color(0.902f, 0.835f, 0.663f, 1f);       // #E6D5A9
        private static readonly Color ColDoPaperDark = new Color(0.760f, 0.680f, 0.500f, 1f);
        private static readonly Color ColVermilion = new Color(0.722f, 0.196f, 0.153f, 1f);     // #B83227
        private static readonly Color ColWarmGold = new Color(0.910f, 0.773f, 0.431f, 1f);      // #E8C56E

        [MenuItem("NgaBaHoaVang/2. Dung Prototype Dem 1 & GameplayScene")]
        public static void BuildStep2Prototype()
        {
            BuildPrototypeAndScene();
        }

        [MenuItem("NgaBaHoaVang/3. Cap nhat Buoc 3 (Khay Bua & Cua Hang)")]
        public static void BuildStep3TalismanAndShop()
        {
            BuildPrototypeAndScene();
        }

        private static void BuildPrototypeAndScene()
        {
            TMP_FontAsset serifCheck = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(SerifFontPath);
            TMP_FontAsset uiCheck = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiFontPath);

            if (serifCheck == null || uiCheck == null)
            {
                EditorUtility.DisplayDialog(
                    "Chưa có TMP Font Tiếng Việt",
                    "Hãy chạy menu 'NgaBaHoaVang -> 1. Tao TMP Font Tieng Viet' trước khi chạy Bước 2.",
                    "OK");
                return;
            }

            // Đảm bảo TMP Settings luôn đăng ký font tiếng Việt làm Default & Fallback
            VietnameseFontSetupTool.RegisterFontsInTmpSettings(serifCheck, uiCheck);

            Directory.CreateDirectory(PlaceholderArtDir);

            // 1. Tạo các sprite hình tạm rõ ràng theo bảng màu
            Sprite sprLivingWarm = CreatePlaceholderSprite("PH_LivingWarm.png", 360, 480, new Color(0.45f, 0.36f, 0.28f), new Color(0.86f, 0.78f, 0.62f));
            Sprite sprLivingCool = CreatePlaceholderSprite("PH_LivingCool.png", 360, 480, new Color(0.34f, 0.37f, 0.40f), new Color(0.82f, 0.78f, 0.65f));
            Sprite sprNeighbor = CreatePlaceholderSprite("PH_ChuBay.png", 360, 480, new Color(0.32f, 0.38f, 0.34f), new Color(0.82f, 0.76f, 0.60f));
            Sprite sprGoodSpirit = CreatePlaceholderSprite("PH_GoodSpirit.png", 360, 480, new Color(0.28f, 0.42f, 0.40f), new Color(0.85f, 0.92f, 0.89f));
            Sprite sprEvil = CreatePlaceholderSprite("PH_EvilSpirit.png", 360, 480, new Color(0.18f, 0.15f, 0.16f), new Color(0.68f, 0.22f, 0.18f));
            Sprite sprEvilRevealed = CreatePlaceholderSprite("PH_EvilSpirit_Revealed.png", 360, 480, new Color(0.28f, 0.08f, 0.08f), new Color(0.95f, 0.30f, 0.22f));
            Sprite sprShadowNormal = CreatePlaceholderSprite("PH_ShadowNormal.png", 260, 420, new Color(0.08f, 0.08f, 0.09f), new Color(0.12f, 0.12f, 0.13f));
            Sprite sprShadowFaint = CreatePlaceholderSprite("PH_ShadowFaint.png", 260, 420, new Color(0.45f, 0.55f, 0.52f), new Color(0.60f, 0.70f, 0.67f));
            Sprite sprShadowDistorted = CreatePlaceholderSprite("PH_ShadowDistorted.png", 260, 420, new Color(0.20f, 0.04f, 0.04f), new Color(0.45f, 0.10f, 0.08f));
            Sprite sprItemDefault = CreatePlaceholderSprite("PH_CounterItem.png", 180, 140, new Color(0.55f, 0.46f, 0.30f), ColDoPaper);
            Sprite sprBoat = CreatePlaceholderSprite("PH_FerryBoat.png", 240, 140, new Color(0.78f, 0.68f, 0.46f), ColVermilion);
            Sprite sprCandle = CreatePlaceholderSprite("PH_Candle.png", 48, 72, ColWarmGold, ColVermilion);

            AssetDatabase.Refresh();

            // 2. Tạo 6 lá bùa ScriptableObject
            var talismans = CreateSixTalismans();

            // 3. Tạo 5 món lễ vàng mã ScriptableObject
            var offerings = CreateOfferings(
                out OfferingDataSO offTienVang,
                out OfferingDataSO offQuanAo,
                out OfferingDataSO offNguaGiay,
                out OfferingDataSO offHoaDang,
                out OfferingDataSO offDoKhongNguoi);

            // 4. Tạo các trang Sổ Hóa Vàng khởi đầu
            var ledgerEntries = CreateStarterLedgerEntries(out LedgerEntrySO ledgerBenCuHint);

            // 5. Tạo 10 vị khách Đêm 1 (phần lớn là khách lạ/khách vãng lai, chỉ 1 người quen đầu ngõ)
            var night1Customers = CreateNight1Customers(
                sprLivingWarm, sprLivingCool, sprNeighbor, sprGoodSpirit, sprEvil, sprEvilRevealed,
                sprShadowNormal, sprShadowFaint, sprShadowDistorted, sprItemDefault,
                offTienVang, offQuanAo, offNguaGiay, offHoaDang, ledgerBenCuHint);

            // 6. Tạo NightConfig Đêm 1
            NightConfigSO night1 = CreateOrLoadAsset<NightConfigSO>($"{SoRoot}/Nights/NightConfig_01.asset");
            night1.nightNumber = 1;
            night1.lunarDateLabel = "11/7 Âm lịch";
            night1.nightTitle = "Mở Cửa Tiệm";
            night1.nightObjectiveHint = "Làm quen quầy hàng, Sổ Hóa Vàng và tiếp đón những vị khách đêm đầu tháng Bảy.";
            night1.customers = night1Customers;
            night1.shopTalismans = new List<TalismanDataSO>(talismans);
            night1.autoUnlockLedgerEntries = new List<LedgerEntrySO>();
            night1.nightIntroDialogues = new List<DialogueLineData>
            {
                new DialogueLineData
                {
                    dialogueId = "n1_intro_01",
                    speakerName = "An",
                    text = "Đêm 11 tháng Bảy âm lịch. Ông nội biệt tăm đã ba hôm, chỉ để lại cuốn Sổ Hóa Vàng và hộp bùa cũ trên quầy."
                },
                new DialogueLineData
                {
                    dialogueId = "n1_intro_02",
                    speakerName = "Lời dặn mực đỏ của ông nội",
                    text = "<i>\"Còn 5 đêm nữa đến Rằm tháng Bảy. Tiệm tuyệt đối không được đóng cửa. Hóa đúng lễ cho người cần, đuổi kẻ giả dạng, và sống chết không được giao Chiếc Đò Giấy Không Người cho bất kỳ ai gõ cửa sau nửa đêm.\"</i>"
                }
            };
            EditorUtility.SetDirty(night1);

            // 7. Tạo GameDatabaseSO tổng hợp
            GameDatabaseSO db = CreateOrLoadAsset<GameDatabaseSO>($"{SoRoot}/GameDatabase.asset");
            db.nights = new List<NightConfigSO> { night1 };
            db.talismans = talismans;
            db.offerings = offerings;
            db.ledgerEntries = ledgerEntries;
            EditorUtility.SetDirty(db);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // 8. Dựng hoàn chỉnh GameplayScene.unity (nạp lại font sau khi tạo Scene mới)
            BuildGameplayScene(db, sprBoat, sprCandle);

            EditorUtility.DisplayDialog(
                "Hoàn tất dựng GameplayScene (Bước 2 & Bước 3)!",
                "Đã cập nhật hoàn chỉnh:\n" +
                "- TalismanController nối vào EncounterController cho đủ 6 Lá Bùa\n" +
                "- TalismanTrayUI (khay bùa bên trái) hiển thị số lượng real-time, khóa theo đêm, đặt Bùa Hộ Thân\n" +
                "- InterNightShopUI (Cửa hàng Hương Hỏa giữa đêm) mua bùa giới hạn tồn kho & đốt Bùa Tịnh Quán (+1 Dương Khí)\n" +
                "- Toàn bộ UI sử dụng font TMP tiếng Việt và layout không trùng dòng\n\n" +
                "Hãy bấm Play (▶) để kiểm tra ngay!",
                "OK");
        }

        private static List<TalismanDataSO> CreateSixTalismans()
        {
            return new List<TalismanDataSO>
            {
                CreateTalisman("Talisman_01_KinhChieu.asset", TalismanType.KinhChieu, TalismanCategory.Inspect,
                    "Bùa Kính Chiếu", "Soi trực tiếp vào 1 vùng bị che mờ trên người hoặc vật phẩm của khách để lộ dấu vết thật.",
                    "Mở khóa Đêm 1. Hiệu quả nhất với vết bùn, sẹo hoặc vật giấu trong tay áo.", 1, 35, 3, false),
                CreateTalisman("Talisman_02_SoiBong.asset", TalismanType.SoiBong, TalismanCategory.Inspect,
                    "Bùa Soi Bóng", "Kích hoạt ánh đèn dầu soi bóng khách lên vách tiệm.",
                    "Mở khóa Đêm 1. Bóng rõ = người thường, bóng mờ = vong thiện, bóng méo/không bóng = ác linh.", 1, 20, 2, false),
                CreateTalisman("Talisman_03_EpKhai.asset", TalismanType.EpKhai, TalismanCategory.Interrogate,
                    "Bùa Ép Khai", "Hương Dẫn Hồn: Buộc khách trả lời thành thật hoặc phơi bày lời nói dối.",
                    "Mở khóa Đêm 1.", 1, 60, 2, false),
                CreateTalisman("Talisman_04_TroGao.asset", TalismanType.TroGao, TalismanCategory.Interrogate,
                    "Bùa Tro Gạo", "Rắc ngang quầy thử phản ứng: ác linh/kẻ giả dạng giật mình lộ sơ hở.",
                    "Mở khóa Đêm 2. Rắc nhầm lên khách thiện sẽ khiến họ hoảng sợ (giảm Hương hỏa).", 2, 40, 2, false),
                CreateTalisman("Talisman_05_HoThan.asset", TalismanType.HoThan, TalismanCategory.Defense,
                    "Bùa Hộ Thân", "Đặt sẵn dưới quầy; tự động cháy để chặn 1 lần mất Dương khí khi đoán sai.",
                    "Tự động kích hoạt khi dán dưới mặt quầy.", 3, 80, 1, false),
                CreateTalisman("Talisman_06_TinhQuan.asset", TalismanType.TinhQuan, TalismanCategory.Defense,
                    "Bùa Tịnh Quán", "Đốt thanh tẩy gian tiệm giữa hai đêm để hồi phục 1 điểm Dương khí.",
                    "Chỉ chế tạo và sử dụng giữa hai đêm.", 2, 65, 1, true)
            };
        }

        private static TalismanDataSO CreateTalisman(
            string fileName, TalismanType type, TalismanCategory cat, string displayName,
            string desc, string note, int unlockNight, int cost, int maxStock, bool interNightOnly)
        {
            var so = CreateOrLoadAsset<TalismanDataSO>($"{SoRoot}/Talismans/{fileName}");
            so.talismanType = type;
            so.category = cat;
            so.displayName = displayName;
            so.shortDescription = desc;
            so.tacticalNote = note;
            so.unlockNight = unlockNight;
            so.huongHoaCost = cost;
            so.maxStockPerNight = maxStock;
            so.isInterNightOnly = interNightOnly;
            EditorUtility.SetDirty(so);
            return so;
        }

        private static List<OfferingDataSO> CreateOfferings(
            out OfferingDataSO tienVang, out OfferingDataSO quanAo, out OfferingDataSO nguaGiay,
            out OfferingDataSO hoaDang, out OfferingDataSO doKhongNguoi)
        {
            tienVang = CreateOffering("Offering_01_TienVang.asset", "tien_vang", "Tiền Vàng & Nhang Đèn",
                "Lễ cơ bản dùng cho người đi cúng gia tiên, cúng rằm hoặc thí thực cô hồn.", false, false);
            quanAo = CreateOffering("Offering_02_QuanAoGiay.asset", "quan_ao_giay", "Quần Áo Giấy (Áo Binh)",
                "Lễ y phục giấy dành cho vong linh thiện hay người thân cúng mùa Vu Lan.", false, false);
            nguaGiay = CreateOffering("Offering_03_NguaNhaGiay.asset", "ngua_nha_giay", "Ngựa & Hình Nhân Giấy",
                "Lễ lớn dành cho cúng tạ lễ, cúng giải hạn hoặc cầu bình an đi đường xa.", false, false);
            hoaDang = CreateOffering("Offering_04_HoaDangTheDo.asset", "hoa_dang_the_do", "Đèn Hoa Đăng & Thẻ Đò",
                "Dùng thả sông cầu siêu hoặc dẫn đường cho vong linh nơi sông nước.", false, false);
            doKhongNguoi = CreateOffering("Offering_05_DoKhongNguoi.asset", "do_khong_nguoi", "Chiếc Đò Giấy Không Người",
                "Cổ vật giấy ông nội tự tay dán đặt trên góc bàn.", true, false);

            return new List<OfferingDataSO> { tienVang, quanAo, nguaGiay, hoaDang, doKhongNguoi };
        }

        private static OfferingDataSO CreateOffering(string fileName, string id, string name, string desc, bool isUnmanned, bool isLib)
        {
            var so = CreateOrLoadAsset<OfferingDataSO>($"{SoRoot}/Offerings/{fileName}");
            so.offeringId = id;
            so.displayName = name;
            so.description = desc;
            so.isUnmannedBoat = isUnmanned;
            so.isLiberationBoat = isLib;
            EditorUtility.SetDirty(so);
            return so;
        }

        private static List<LedgerEntrySO> CreateStarterLedgerEntries(out LedgerEntrySO benCuHint)
        {
            var e1 = CreateLedger("Ledger_01_QuyTacTiem.asset", "rule_shop", LedgerTabType.CustomRules,
                "Quy tắc mở tiệm tháng Bảy",
                "1. Tiệm Ngã Ba mở cửa suốt 5 đêm 11/7 – 15/7 âm lịch.\n\n" +
                "2. Khách đến mua vàng mã phải giao ĐÚNG món lễ phù hợp nhu cầu của họ.\n\n" +
                "3. Với người ghé thăm hỏi không mua hàng, hãy chọn <color=#B83227>Từ chối / Tiễn khách</color> lịch sự.\n\n" +
                "4. Gặp Ác linh hoặc Kẻ giả dạng: Tuyệt đối KHÔNG giao lễ, hãy chọn <color=#B83227>Trấn yểm</color> hoặc <color=#B83227>Từ chối</color>.\n\n" +
                "5. <color=#B83227>Lời dặn tối thượng:</color> Không được giao Chiếc Đò Giấy Không Người cho bất kỳ ai sau nửa đêm.",
                1, true);

            var e2 = CreateLedger("Ledger_02_MonLeVangMa.asset", "rule_offerings", LedgerTabType.CustomRules,
                "Phân biệt 4 món lễ vàng mã",
                "• <b>Tiền Vàng & Nhang Đèn:</b> Cúng gia tiên, cúng rằm, cúng cô hồn thông thường.\n\n" +
                "• <b>Quần Áo Giấy (Áo Binh):</b> Dành cho vong linh hiền lành thiếu áo mặc hoặc lễ cúng Vu Lan.\n\n" +
                "• <b>Ngựa & Hình Nhân Giấy:</b> Dành cho lễ tạ, cúng giải hạn, cầu bình an đường xa.\n\n" +
                "• <b>Đèn Hoa Đăng & Thẻ Đò:</b> Thả bến sông cầu siêu, soi đường cho người đi sông nước.",
                1, true);

            var e3 = CreateLedger("Ledger_03_DauHieuAmDuong.asset", "sign_yinyang", LedgerTabType.YinYangSigns,
                "Dấu hiệu nhận biết Âm - Dương",
                "• <b>Người sống:</b> Bóng rõ nét dưới đèn dầu, hơi ấm bình thường, đôi khi nói quanh co vì chuyện đời tư.\n\n" +
                "• <b>Vong linh thiện:</b> Da tái, tay lạnh, bóng mờ như sương, lời kể chân thành và nhất quán. Giao đúng lễ sẽ giúp họ an lòng.\n\n" +
                "• <b>Ác linh / Kẻ giả dạng:</b> Quanh co đòi vật lạ, sặc mùi bùn sông tanh nồng, bóng méo mó hoặc không có bóng.",
                1, true);

            var e4 = CreateLedger("Ledger_04_LoiDanOngNoi.asset", "journal_grandpa_note", LedgerTabType.JournalAndEvidence,
                "Dòng mực đỏ của ông nội",
                "Tìm thấy ở trang cuối cuốn Sổ Hóa Vàng đêm 11/7:\n\n" +
                "<i>\"An, nếu con đọc được những dòng này, ông đã phải đi trả món nợ năm xưa. Đừng đóng cửa tiệm trước Rằm tháng Bảy. Giữ chặt Chiếc Đò Giấy Không Người bên mình.\"</i>",
                1, true);

            benCuHint = CreateLedger("Ledger_05_LoiDonBenCu.asset", "journal_bencu_rumor", LedgerTabType.JournalAndEvidence,
                "Lời kể của Chú Bảy về Bến Cũ",
                "Chú Bảy đầu ngõ nhắc lại vụ chìm đò đêm bão 15 năm trước ngay sau lưng tiệm.\n\n" +
                "Dân làng ai cũng nghĩ là tai nạn, nhưng từ dạo ấy ông nội đột ngột đóng cửa bến và ít khi cho tôi lại gần bờ sông.",
                1, false);

            return new List<LedgerEntrySO> { e1, e2, e3, e4, benCuHint };
        }

        private static LedgerEntrySO CreateLedger(
            string fileName, string id, LedgerTabType tab, string title, string content, int unlockNight, bool defaultUnlocked)
        {
            var so = CreateOrLoadAsset<LedgerEntrySO>($"{SoRoot}/Ledger/{fileName}");
            so.entryId = id;
            so.tabType = tab;
            so.title = title;
            so.content = content;
            so.unlockNight = unlockNight;
            so.unlockedByDefault = defaultUnlocked;
            EditorUtility.SetDirty(so);
            return so;
        }

        private static List<CustomerDataSO> CreateNight1Customers(
            Sprite sprWarm, Sprite sprCool, Sprite sprNeighbor, Sprite sprGoodSpirit, Sprite sprEvil, Sprite sprEvilRev,
            Sprite shNormal, Sprite shFaint, Sprite shDistorted, Sprite sprItem,
            OfferingDataSO offTienVang, OfferingDataSO offQuanAo, OfferingDataSO offNguaGiay, OfferingDataSO offHoaDang,
            LedgerEntrySO ledgerBenCuHint)
        {
            var list = new List<CustomerDataSO>();

            // 1. Bà Tư (Người lạ mua Tiền Vàng, giấu chuyện đời thường)
            list.Add(CreateSimpleCustomer("N1_01_BaTu.asset", "n1_01", "Bà Tư (Khách vãng lai)", CustomerType.LivingNormal,
                "Thở gấp, tay cầm tờ tiền lẻ nhàu nhĩ, mắt hơi đỏ như vừa khóc.",
                sprWarm, sprWarm, shNormal, ShadowType.Normal, "Bóng đổ rõ xuống vách — hoàn toàn là người sống.",
                "Tờ tiền lẻ ướt mưa", "Mấy tờ tiền gấp vội, dính ít bột gạo bếp chứ không phải bùn sông.", sprItem,
                "Khăn tay vò nhàu", "Chỉ là chuyện cãi vã gia đình, không hề có âm khí.",
                new[] {
                    ("n1_c1_01", "Bà Tư", "Tiệm còn mở đèn à cậu? May quá, đi khắp chợ đêm giờ mới thấy hàng vàng mã."),
                    ("n1_c1_02", "Bà Tư", "Bán cho tôi một xấp <color=#E8C56E><b>Tiền Vàng & Nhang Đèn</b></color> về cúng ông bà đầu tháng Bảy. Trời sắp đổ mưa rồi...")
                },
                "Thật ra tối nay tôi cãi nhau với con dâu nên lén chạy ra mua vàng mã cúng ông nhà tôi cho khuây khỏa, chứ có làm gì nên tội đâu!",
                "Á! Cậu rắc tro gạo lên người tôi làm gì thế?! Mất vía quá đi mất!",
                new List<DecisionAction> { DecisionAction.ServeOffering }, offTienVang, false, true, 15, 5, null,
                "Cảm ơn cậu nhé. Gió sông tối nay lạnh quá, cậu nhớ cài then cửa cẩn thận.",
                "Cậu đưa nhầm món rồi hay sao ấy? Thôi tôi đi về kẻo mưa lớn...", null, null));

            // 2. Anh Minh (Tài xế chạy hàng đêm mua Ngựa & Hình Nhân giải hạn)
            list.Add(CreateSimpleCustomer("N1_02_AnhMinh.asset", "n1_02", "Anh Minh (Lái xe đêm)", CustomerType.LivingNormal,
                "Mặc áo khoác gió bụi đường, tay còn dính vết dầu máy, giọng nói nhanh và dứt khoát.",
                sprCool, sprCool, shNormal, ShadowType.Normal, "Bóng người cao lớn đổ rõ rệt lên vách gỗ.",
                "Móc chìa khóa xe tải", "Sắt lạnh mùi dầu nhớt quen thuộc, không có mùi nước sông.", sprItem,
                "Bùa bình an treo xe bị sờn", "Anh vừa suýt gặp tai nạn ở ngã tư nên vội đi mua lễ giải hạn.",
                new[] {
                    ("n1_c2_01", "Anh Minh", "Chào chú em, tôi chạy chuyến hàng đêm ngang qua ngã ba thấy tiệm sáng đèn nên tạt vào."),
                    ("n1_c2_02", "Anh Minh", "Hôm qua suýt đâm vào gốc đa đầu cầu, sợ quá. Bán tôi bộ <color=#E8C56E><b>Ngựa & Hình Nhân Giấy</b></color> về cúng giải hạn cầu bình an đường xa.")
                },
                "Nói thật là lúc chiều tôi uống hơi quá chén nên lạc tay lái, sợ vợ mắng nên giấu. Tôi chỉ muốn mua bộ giải hạn thôi mà!",
                "Này! Rắc tro gạo bẩn hết áo khoác của tôi rồi!",
                new List<DecisionAction> { DecisionAction.ServeOffering }, offNguaGiay, false, true, 15, 5, null,
                "Đúng thứ tôi cần rồi. Cảm ơn chú em, chúc buôn may bán đắt nhé!",
                "Ủa chú em bán nhầm lễ à? Thôi để mai tôi ra chợ huyện mua vậy...", null, null));

            // 3. Chú Bảy (Khách quen đầu ngõ duy nhất Đêm 1 - ghé biếu trà & nhắc chuyện Bến Cũ)
            list.Add(CreateSimpleCustomer("N1_03_ChuBay.asset", "n1_03", "Chú Bảy (Hàng xóm)", CustomerType.RegularCustomer,
                "Người quen đầu ngõ, tay xách gói trà cũ, ánh mắt chân thành lo lắng cho ông nội.",
                sprNeighbor, sprNeighbor, shNormal, ShadowType.Normal, "Bóng chú Bảy rõ nét, ấm áp bình thường.",
                "Gói trà mạn khô", "Chú Bảy mang biếu ông nội, không phải khách tới mua vàng mã.", sprItem,
                "Thư tay cũ trong túi áo", "Chú thực sự lo ông nội An xảy ra chuyện trước ngày giỗ Bến Cũ.",
                new[] {
                    ("n1_c3_01", "Chú Bảy", "An ơi, chú ghé gửi gói trà cho ông mày. Mấy hôm nay không thấy ông ra đầu ngõ uống nước, lòng chú cứ bất an."),
                    ("n1_c3_02", "Chú Bảy", "Sắp tới Rằm tháng Bảy rồi, cũng đúng tròn 15 năm vụ chìm đò ở Bến Cũ sau tiệm mình đấy. Chú không mua gì đâu, cháu tiễn chú về kẻo muộn nhé.")
                },
                "Khói hương gì khét thế cháu? Chú chỉ nhớ hồi 15 năm trước ông mày ốm liệt giường cả tháng ngay sau đêm lật đò ấy thôi.",
                "Úi giời, cháu định đuổi cả chú Bảy à? Làm chú giật hết cả mình!",
                new List<DecisionAction> { DecisionAction.Refuse }, null, false, true, 15, 5, ledgerBenCuHint,
                "Ừ, cháu trông tiệm cẩn thận. Có chuyện gì lạ thì chạy lên đầu ngõ gọi chú nhé.",
                "Ơ chú có mua đồ hay làm ma đâu mà cháu đối xử lạ thế? Thôi chú về đây...",
                "Ừ, cháu trông tiệm cẩn thận. Có chuyện gì lạ thì chạy lên đầu ngõ gọi chú nhé.", null));

            // 4. Cô Mây (Vong linh thiện vãng lai - cần Quần Áo Giấy)
            list.Add(CreateSimpleCustomer("N1_04_CoMay.asset", "n1_04", "Cô Mây", CustomerType.BenevolentSpirit,
                "Áo bà ba bạc màu, bàn tay tái nhợt đặt nhẹ lên quầy, hơi thở gần như không có nhưng ánh mắt hiền lành.",
                sprGoodSpirit, sprGoodSpirit, shFaint, ShadowType.FaintSpirit, "Bóng mờ nhạt như làn sương — dấu hiệu của Vong linh thiện.",
                "Đồng xu cổ rỉ xanh", "Đồng tiền cổ lạnh ngắt nhưng sạch sẽ, không có mùi bùn tanh hay oán khí.", sprItem,
                "Ống tay áo sờn rách", "Vong linh hiền lành đi lạc mùa tháng Bảy, chỉ lạnh chứ không mang ác ý.",
                new[] {
                    ("n1_c4_01", "Cô Mây", "Cậu chủ nhỏ... gió tháng Bảy lạnh quá. Áo tôi rách cả rồi, cậu bán cho tôi một bộ <color=#E8C56E><b>Quần Áo Giấy</b></color> được không?"),
                    ("n1_c4_02", "Cô Mây", "Tôi chỉ có đồng xu cũ này thôi... Mấy năm trước ông cụ nhà cậu vẫn thường hóa giúp người qua đường.")
                },
                "Tôi mất vì bệnh từ lâu rồi, không phải người trên chuyến đò năm xưa đâu. Nhưng đêm nay ngoài bến sông có nhiều tiếng gọi đáng sợ lắm...",
                "Ôi... tôi không làm hại ai đâu! Đừng xua đuổi tôi...",
                new List<DecisionAction> { DecisionAction.ServeOffering }, offQuanAo, false, true, 20, 10, null,
                "Cảm ơn cậu chủ nhỏ... Ấm quá. Đừng tin kẻ nào hỏi mượn chiếc đò giấy sau nửa đêm nhé...",
                "Cậu không muốn giúp tôi sao... Lạnh quá...", null, null));

            // 5. Ông Lão Đánh Cá (Khách lạ người sống - mua Đèn Hoa Đăng & Thẻ Đò)
            list.Add(CreateSimpleCustomer("N1_05_OngLao.asset", "n1_05", "Ông Sáu (Thợ lưới)", CustomerType.LivingNormal,
                "Da sạm nắng gió, áo nâu sờn vai, trên người có mùi cá khô chứ không phải mùi bùn thối.",
                sprWarm, sprWarm, shNormal, ShadowType.Normal, "Bóng người già hơi còng nhưng rõ nét trên vách.",
                "Tờ tiền giấy vuốt phẳng", "Tiền thật còn ấm hơi người.", sprItem,
                "Sợi chỉ đỏ buộc cổ tay", "Người đánh cá kiêng kỵ tháng Bảy, hay thả hoa đăng cầu bình an.",
                new[] {
                    ("n1_c5_01", "Ông Sáu", "Cậu bán cho lão mấy chiếc <color=#E8C56E><b>Đèn Hoa Đăng & Thẻ Đò</b></color>."),
                    ("n1_c5_02", "Ông Sáu", "Thằng út nhà lão sắp đi thuyền xa, đầu tháng Cô Hồn lão ra bờ sông thả đèn cầu sóng yên biển lặng.")
                },
                "Lão sống ở xóm chài hạ lưu. Đêm nào chèo qua đoạn Bến Cũ này nước cũng xoáy lạnh sống lưng nên phải thả đèn cho yên tâm.",
                "Ối chà, sao cậu lại vãi tro gạo vào mặt khách mua hàng thế này!",
                new List<DecisionAction> { DecisionAction.ServeOffering }, offHoaDang, false, true, 15, 5, null,
                "Lão cảm ơn cậu nhé. Đêm tháng Bảy đừng ra sát mép bến cũ làm gì.",
                "Không phải thứ lão cần rồi cậu ơi...", null, null));

            // 6. Kẻ Trùm Khăn Mưa (Ác linh giả dạng cấp thấp - mùi bùn tanh, hỏi vật cấm)
            list.Add(CreateSimpleCustomer("N1_06_KeTrumKhan.asset", "n1_06", "Kẻ Trùm Khăn Mưa", CustomerType.EvilSpirit,
                "Trùm khăn kín mặt, gấu áo nhỏ nước đen đặc mùi bùn sông tanh nồng, đứng sát khung cửa không chớp mắt.",
                sprEvil, sprEvilRev, shDistorted, ShadowType.DistortedOrNone, "Ánh đèn dầu rọi lên nhưng vách tường KHÔNG HỀ CÓ BÓNG!",
                "Mẩu gỗ mục mọc rong rêu", "Miếng gỗ ván thuyền đã ngâm nước bùn nhiều năm, lạnh buốt xương.", sprItem,
                "Bàn tay sưng trắng bệch", "Ngón tay trương nước sẫm màu như ngâm dưới đáy sông lâu ngày!",
                new[] {
                    ("n1_c6_01", "Kẻ Trùm Khăn Mưa", "Này... trong góc bàn kia có cái thuyền giấy đẹp quá. Ông già tiệm này hẹn bán nó cho ta..."),
                    ("n1_c6_02", "Kẻ Trùm Khăn Mưa", "Không cần tiền vàng gì hết, đưa ta cái thuyền giấy kia đi, trời lạnh lắm rồi...")
                },
                "Khò khè...! Đốt hương gì mà bỏng rát cả mắt ta! Ta chỉ muốn kéo một kẻ thế chỗ dưới sông thôi!",
                "Áaa! Tro gạo bỏng quá! Thằng nhóc ranh con!",
                new List<DecisionAction> { DecisionAction.Exorcise, DecisionAction.Refuse }, null, true, false, 20, 10, null,
                "Áaa!! Khói bùa cháy rát quá! Ta sẽ quay lại vào đêm mưa sau!",
                "Khà khà... ngươi đưa nhầm lễ rồi, nhận lấy hơi lạnh đáy sông đi!",
                "Hừ... cửa tiệm đóng chặt thế sao. Đừng hòng giữ nổi chiếc đò tới Rằm!",
                "Áaa!! Khói bùa cháy rát quá! Hắn tan vào màn mưa ngoài ngõ!"));

            // 7. Chị Lan (Khách lạ người sống - nói dối vặt vì ngại, cần Quần Áo Giấy)
            list.Add(CreateSimpleCustomer("N1_07_ChiLan.asset", "n1_07", "Chị Lan (Khách lạ)", CustomerType.LivingNormal,
                "Ăn mặc chỉnh tề, nhìn quanh đầy ngại ngùng như sợ người quen bắt gặp.",
                sprCool, sprCool, shNormal, ShadowType.Normal, "Bóng người phụ nữ đổ rõ nét và đều đặn trên vách.",
                "Chiếc ví vải nhỏ", "Ví vải sạch sẽ thơm mùi dầu gió, hoàn toàn bình thường.", sprItem,
                "Tấm ảnh cũ gấp nhỏ", "Chị lén đi cúng cho người yêu cũ đã mất nhiều năm nên ngại không muốn nói thật.",
                new[] {
                    ("n1_c7_01", "Chị Lan", "Em ơi, bán gấp cho chị một bộ lễ... à, loại <color=#E8C56E><b>Quần Áo Giấy</b></color> dành cho người đã khuất ấy."),
                    ("n1_c7_02", "Chị Lan", "Chị mua giùm hàng xóm thôi chứ nhà chị không có ai cần đâu, em gói nhanh giúp chị nhé.")
                },
                "Ừ thì... chị mua cúng cho một người bạn cũ mất sớm. Sợ chồng chị biết lại giận nên chị mới nói dối là mua giùm thôi.",
                "Trời đất ơi! Tự dưng em rắc tro gạo làm gì, chị đâu phải ma quỷ!",
                new List<DecisionAction> { DecisionAction.ServeOffering }, offQuanAo, false, true, 15, 5, null,
                "Cảm ơn em nhiều lắm. Em đừng kể với ai là thấy chị ghé đây nhé.",
                "Ơ đây đâu phải quần áo giấy... Thôi chị đi tiệm khác vậy.", null, null));

            // 8. Cô Gái Áo Hoa (Khách vãng lai mua Tiền Vàng & Nhang Đèn)
            list.Add(CreateSimpleCustomer("N1_08_CoGaiAoHoa.asset", "n1_08", "Cô Hạnh (Khách chợ đêm)", CustomerType.LivingNormal,
                "Xách giỏ hoa cúc vàng, má ửng hồng vì đi bộ nhanh, giọng nói ríu rít thân thiện.",
                sprWarm, sprWarm, shNormal, ShadowType.Normal, "Bóng cô gái cầm giỏ hoa hiện rõ trên vách.",
                "Bó hoa cúc vàng tươi", "Cánh hoa còn đọng sương đêm thơm mát, rất có sinh khí.", sprItem,
                "Tờ giấy ghi danh sách đồ cúng", "Ghi rõ: Hoa cúc, trái cây, 1 bộ Tiền Vàng & Nhang Đèn.",
                new[] {
                    ("n1_c8_01", "Cô Hạnh", "Hú hồn, tưởng tiệm đóng cửa rồi! Em đi chợ hoa về muộn quá."),
                    ("n1_c8_02", "Cô Hạnh", "Bán em một bộ <color=#E8C56E><b>Tiền Vàng & Nhang Đèn</b></color> để sáng mai mẹ em bày mâm cúng sớm nhé!")
                },
                "Ủa mùi nhang gì thơm lạ vậy anh? Em chỉ mua đồ cúng cho mẹ thôi, có giấu gì đâu hì hì.",
                "Á! Tro bay vào mắt em rồi! Anh làm gì kỳ cục vậy!",
                new List<DecisionAction> { DecisionAction.ServeOffering }, offTienVang, false, true, 15, 5, null,
                "Em cảm ơn anh chủ tiệm nhiều nhé! Chúc anh đêm nay bình an!",
                "Ơ cái này đâu phải tiền vàng nhang đèn đâu anh ơi...", null, null));

            // 9. Cụ Đồ Già (Vong linh thiện vãng lai - cần Đèn Hoa Đăng & Thẻ Đò)
            list.Add(CreateSimpleCustomer("N1_09_CuDoGia.asset", "n1_09", "Cụ Đồ Già", CustomerType.BenevolentSpirit,
                "Mặc áo dài the bạc trắng, râu tóc như sương, dáng đi lướt nhẹ không phát ra tiếng bước chân.",
                sprGoodSpirit, sprGoodSpirit, shFaint, ShadowType.FaintSpirit, "Bóng mờ ảo nhạt nhòa như nét mực loang — Vong linh thiện.",
                "Cây bút lông gãy ngòi", "Cán tre mát lạnh, vương mùi mực tàu cũ chứ không hề có sát khí.", sprItem,
                "Khăn xếp cũ màu giấy dó", "Một vị vong linh hiền hòa lạc đường đêm sương cần ánh đèn xuôi bến.",
                new[] {
                    ("n1_c9_01", "Cụ Đồ Già", "Lão chào cháu. Đêm nay sương bến sông dày quá, lão đi lạc mãi không tìm thấy đường xuôi về hạ lưu."),
                    ("n1_c9_02", "Cụ Đồ Già", "Cháu làm ơn hóa giúp lão một chiếc <color=#E8C56E><b>Đèn Hoa Đăng & Thẻ Đò</b></color> để lão soi lối qua đoạn nước xoáy được không?")
                },
                "Lão chỉ là kẻ qua đường ghé xin ngọn đèn soi lối. Mấy đêm nữa tới Rằm, oán khí ngoài Bến Cũ sẽ còn nặng hơn nhiều, cháu hãy giữ gìn Dương khí.",
                "Chao ôi... lão già này không làm hại cháu đâu, sao lại rắc tro gạo xua đuổi thế...",
                new List<DecisionAction> { DecisionAction.ServeOffering }, offHoaDang, false, true, 20, 10, null,
                "Đa tạ cháu nhỏ. Ánh hoa đăng sáng ấm quá... Cháu nhớ giữ vững tâm trước những lời đường mật những đêm sau.",
                "Cháu không hóa đèn cho lão sao... Sương mù dày quá...", null, null));

            // 10. Gã Áo Tơi (Ác linh giả dạng cuối Đêm 1 - đòi Chiếc Đò Không Người)
            list.Add(CreateSimpleCustomer("N1_10_GaAoToi.asset", "n1_10", "Gã Áo Tơi", CustomerType.EvilSpirit,
                "Đội nón lá sụp mặt, áo tơi ướt sũng nhỏ nước đen tanh nồng mùi bùn sông, gió lạnh thốc vào làm đèn dầu chao đảo.",
                sprEvil, sprEvilRev, shDistorted, ShadowType.DistortedOrNone, "Bóng trên vách vặn xoắn kỳ dị như rong rêu quấn lấy khung cửa!",
                "Mảnh dây thừng mục ướt", "Nước bùn đen rỉ ra làm ố mặt bàn gỗ, bốc mùi tanh lợm giọng.", sprItem,
                "Hốc mắt đen dưới vành nón", "Dưới vành nón không phải mặt người mà là hai hốc mắt đen đặc bùn sông!",
                new[] {
                    ("n1_c10_01", "Gã Áo Tơi", "Khà khà... gần sang canh rồi mà đèn dầu tiệm này vẫn sáng quá nhỉ. Ta nghe nói ông già nhà ngươi có đóng một Chiếc Đò Giấy Không Người."),
                    ("n1_c10_02", "Gã Áo Tơi", "Giao nó ra đây cho ta. Ta trả hậu hĩnh, đừng làm ta mất kiên nhẫn...")
                },
                "Hự...! Khói hương chết tiệt! Có kẻ sai ta tới thăm dò Chiếc Đò trước đêm Rằm! Giao ra mau không ta kéo ngươi xuống sông!",
                "Gừ... tro gạo! Đừng hòng đuổi được ta dễ thế!",
                new List<DecisionAction> { DecisionAction.Exorcise, DecisionAction.Refuse }, null, true, false, 25, 10, null,
                "Áaa!! Khói bùa thiêu rụi áo tơi của ta rồi! Ngươi cứ chờ đấy, đêm sau sẽ không yên đâu!",
                "Khà khà... thằng nhóc ngu ngốc! Làn hơi lạnh từ tay hắn quật thẳng vào ngực An!",
                "Hừ... cứng đầu lắm. Ta sẽ còn quay lại đòi chiếc đò vào những đêm tới...",
                "Áaa!! Khói bùa thiêu rụi áo tơi của ta rồi! Hắn gào lên rồi tan biến vào màn đêm!"));

            return list;
        }

        private static CustomerDataSO CreateSimpleCustomer(
            string fileName, string id, string name, CustomerType type, string appearanceNote,
            Sprite baseSpr, Sprite revSpr, Sprite shadowSpr, ShadowType shadowType, string shadowDesc,
            string itemName, string itemDesc, Sprite itemSpr,
            string clueTitle, string clueDesc,
            (string id, string speaker, string text)[] intro,
            string epKhaiText, string troGaoText,
            List<DecisionAction> correctActions, OfferingDataSO requiredOffering,
            bool troGaoExposes, bool troGaoScares, int reward, int bonus, LedgerEntrySO unlockLedger,
            string okText, string wrongText, string refuseText, string exorciseText)
        {
            var c = CreateOrLoadAsset<CustomerDataSO>($"{SoRoot}/Customers/{fileName}");
            c.customerId = id;
            c.displayName = name;
            c.customerType = type;
            c.appearanceNote = appearanceNote;
            c.baseSprite = baseSpr;
            c.revealedSprite = revSpr;
            c.shadowSprite = shadowSpr;
            c.shadowType = shadowType;
            c.shadowDescription = shadowDesc;
            c.counterItemName = itemName;
            c.counterItemDescription = itemDesc;
            c.counterItemSprite = itemSpr;
            c.hiddenClues = new List<HiddenClueData>
            {
                new HiddenClueData { clueId = id + "_clue", clueTitle = clueTitle, clueDescription = clueDesc }
            };

            c.introDialogues = new List<DialogueLineData>();
            foreach (var line in intro)
            {
                c.introDialogues.Add(new DialogueLineData { dialogueId = line.id, speakerName = line.speaker, text = line.text });
            }

            string shortSpeaker = name.Split('(')[0].Trim();
            c.epKhaiDialogues = new List<DialogueLineData>
            {
                new DialogueLineData { dialogueId = id + "_ep", speakerName = shortSpeaker, text = epKhaiText, useRevealedPortrait = type == CustomerType.EvilSpirit }
            };
            c.troGaoReactionDialogues = new List<DialogueLineData>
            {
                new DialogueLineData { dialogueId = id + "_tg", speakerName = shortSpeaker, text = troGaoText, useRevealedPortrait = troGaoExposes }
            };

            c.correctActions = correctActions;
            c.requiredOffering = requiredOffering;
            c.troGaoExposesCustomer = troGaoExposes;
            c.troGaoScaresCustomer = troGaoScares;
            c.huongHoaReward = reward;
            c.noTalismanBonus = bonus;
            c.wrongDecisionDuongKhiPenalty = 1;
            c.troGaoPenaltyHuongHoa = 15;
            c.unlockedLedgerEntryOnSuccess = unlockLedger;

            c.outcomeCorrectDialogues = new List<DialogueLineData>
            {
                new DialogueLineData { dialogueId = id + "_ok", speakerName = shortSpeaker, text = okText }
            };
            c.outcomeWrongDialogues = new List<DialogueLineData>
            {
                new DialogueLineData { dialogueId = id + "_fail", speakerName = shortSpeaker, text = wrongText, useRevealedPortrait = type == CustomerType.EvilSpirit }
            };
            c.outcomeRefuseDialogues = !string.IsNullOrEmpty(refuseText)
                ? new List<DialogueLineData> { new DialogueLineData { dialogueId = id + "_ref", speakerName = shortSpeaker, text = refuseText } }
                : new List<DialogueLineData>(c.outcomeWrongDialogues);
            c.outcomeExorciseDialogues = !string.IsNullOrEmpty(exorciseText)
                ? new List<DialogueLineData> { new DialogueLineData { dialogueId = id + "_exo", speakerName = shortSpeaker, text = exorciseText, useRevealedPortrait = true } }
                : new List<DialogueLineData>(c.outcomeWrongDialogues);

            EditorUtility.SetDirty(c);
            return c;
        }

        // ============================================================
        // DỰNG GAMEPLAY SCENE TỰ ĐỘNG (16:9 - 1920x1080)
        // ============================================================

        private static void BuildGameplayScene(GameDatabaseSO db, Sprite sprBoat, Sprite sprCandle)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // QUAN TRỌNG: Nạp font SAU KHI tạo Scene mới để tránh mất tham chiếu rơi về LiberationSans SDF
            TMP_FontAsset serifFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(SerifFontPath);
            TMP_FontAsset boldFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BoldFontPath) ?? serifFont;
            TMP_FontAsset uiFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiFontPath) ?? serifFont;

            // Camera 2D
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            Camera cam = camObj.AddComponent<Camera>();
            cam.orthographic = true;
            cam.backgroundColor = ColInkBlack;
            cam.clearFlags = CameraClearFlags.SolidColor;
            camObj.AddComponent<AudioListener>();
            camObj.transform.position = new Vector3(0, 0, -10);

            // EventSystem
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
            esObj.AddComponent<StandaloneInputModule>();

            // Core Managers
            GameObject coreObj = new GameObject("_CoreManagers");
            coreObj.AddComponent<StoryFlagManager>();
            GameManager gm = coreObj.AddComponent<GameManager>();
            SetPrivateField(gm, "database", db);

            GameObject audioObj = new GameObject("_AudioManager");
            audioObj.AddComponent<AudioManager>();

            // Gameplay Controllers
            GameObject gameplayObj = new GameObject("_GameplayControllers");
            EncounterController encounterCtrl = gameplayObj.AddComponent<EncounterController>();
            TalismanController talismanCtrl = gameplayObj.AddComponent<TalismanController>();
            NightFlowController nightFlowCtrl = gameplayObj.AddComponent<NightFlowController>();
            SetPrivateField(talismanCtrl, "encounterController", encounterCtrl);
            SetPrivateField(nightFlowCtrl, "fallbackDatabase", db);

            // Canvas 1920x1080
            GameObject canvasObj = new GameObject("GameplayCanvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObj.AddComponent<GraphicRaycaster>();

            // 1. Nền tiệm vàng mã & Ô cửa gỗ trung tâm + Mặt bàn quầy
            BuildCounterBackground(canvasObj.transform, boldFont, out Transform stageLayer);

            // 2. CustomerStageUI (Khách bấm được để xem lại thoại, bóng vách, vật phẩm bàn, Đò Giấy góc phải)
            CustomerStageUI stageUI = BuildCustomerStageUI(stageLayer, serifFont, boldFont, uiFont, sprBoat);

            // 3. Khay 6 Lá Bùa bên trái (TalismanTrayUI - Bước 3)
            BuildTalismanTrayUI(canvasObj.transform, boldFont, uiFont, talismanCtrl);

            // 4. DecisionPanelUI (bên phải phía trên hộp thoại)
            DecisionPanelUI decisionUI = BuildDecisionPanelUI(canvasObj.transform, boldFont, uiFont);

            // 5. DialogueUI (cạnh dưới)
            DialogueUI dialogueUI = BuildDialogueUI(canvasObj.transform, serifFont, boldFont, uiFont);

            // 6. LedgerUI (Sổ Hóa Vàng 3 tab - đã sửa sạch layout không trùng dòng)
            LedgerUI ledgerUI = BuildLedgerUI(canvasObj.transform, serifFont, boldFont, uiFont);

            // 7. NightSummaryUI (Tổng kết cuối đêm)
            NightSummaryUI nightSummaryUI = BuildNightSummaryUI(canvasObj.transform, serifFont, boldFont, uiFont);

            // 8. InterNightShopUI (Cửa hàng Hương Hỏa giữa đêm & hồi Dương Khí bằng Tịnh Quán - Bước 3)
            InterNightShopUI interNightShopUI = BuildInterNightShopUI(canvasObj.transform, serifFont, boldFont, uiFont, talismanCtrl);

            // 9. HUDController (Đã bỏ bộ đếm số lượng khách; ToastPanel nằm trên cùng)
            HUDController hudCtrl = BuildHUD(canvasObj.transform, boldFont, uiFont, sprCandle, ledgerUI);

            // 10. Hộp thoại xác nhận dùng chung khi bấm Menu giữa đêm (nằm trên cùng Canvas)
            ConfirmDialogUI confirmDialogUI = BuildConfirmDialogUI(canvasObj.transform, serifFont, boldFont, uiFont);
            SetPrivateField(hudCtrl, "confirmDialogUI", confirmDialogUI);

            // Kết nối tham chiếu
            SetPrivateField(encounterCtrl, "customerStageUI", stageUI);
            SetPrivateField(encounterCtrl, "dialogueUI", dialogueUI);
            SetPrivateField(encounterCtrl, "decisionPanelUI", decisionUI);

            SetPrivateField(nightFlowCtrl, "encounterController", encounterCtrl);
            SetPrivateField(nightFlowCtrl, "hudController", hudCtrl);
            SetPrivateField(nightFlowCtrl, "dialogueUI", dialogueUI);
            SetPrivateField(nightFlowCtrl, "customerStageUI", stageUI);
            SetPrivateField(nightFlowCtrl, "nightSummaryUI", nightSummaryUI);
            SetPrivateField(nightFlowCtrl, "interNightShopUI", interNightShopUI);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, GameplayScenePath);
            Debug.Log($"[Step2PrototypeSetupTool] Đã dựng và lưu thành công {GameplayScenePath} với font tiếng Việt chuẩn.");
        }

        private static void BuildCounterBackground(Transform parent, TMP_FontAsset boldFont, out Transform stageLayer)
        {
            RectTransform bg = CreatePanel("ShopBackground", parent, ColRiverMoss);
            StretchFull(bg);

            RectTransform wall = CreatePanel("InnerWall", bg, new Color(0.13f, 0.14f, 0.14f, 1f));
            wall.anchorMin = new Vector2(0.04f, 0.34f);
            wall.anchorMax = new Vector2(0.96f, 0.90f);
            wall.offsetMin = Vector2.zero;
            wall.offsetMax = Vector2.zero;

            RectTransform windowFrame = CreatePanel("WoodenWindowFrame", wall, ColWoodDark);
            windowFrame.anchorMin = new Vector2(0.24f, 0.04f);
            windowFrame.anchorMax = new Vector2(0.76f, 0.96f);
            windowFrame.offsetMin = Vector2.zero;
            windowFrame.offsetMax = Vector2.zero;

            RectTransform windowSky = CreatePanel("WindowNightSky", windowFrame, new Color(0.08f, 0.13f, 0.13f, 1f));
            windowSky.anchorMin = new Vector2(0.03f, 0.04f);
            windowSky.anchorMax = new Vector2(0.97f, 0.95f);
            windowSky.offsetMin = Vector2.zero;
            windowSky.offsetMax = Vector2.zero;

            GameObject stageObj = new GameObject("CustomerStageLayer", typeof(RectTransform));
            stageObj.transform.SetParent(parent, false);
            RectTransform stageRect = stageObj.GetComponent<RectTransform>();
            StretchFull(stageRect);
            stageLayer = stageRect;

            RectTransform counterDesk = CreatePanel("CounterDesk", stageLayer, new Color(0.25f, 0.17f, 0.11f, 1f));
            counterDesk.anchorMin = new Vector2(0f, 0f);
            counterDesk.anchorMax = new Vector2(1f, 0.36f);
            counterDesk.offsetMin = Vector2.zero;
            counterDesk.offsetMax = Vector2.zero;

            RectTransform deskRim = CreatePanel("CounterDeskRim", counterDesk, ColWoodDark);
            deskRim.anchorMin = new Vector2(0f, 0.92f);
            deskRim.anchorMax = new Vector2(1f, 1f);
            deskRim.offsetMin = Vector2.zero;
            deskRim.offsetMax = Vector2.zero;

            CreateText("DeskTitleWatermark", counterDesk, boldFont, "TIỆM VÀNG MÃ NGÃ BA", 20, new Color(1f, 1f, 1f, 0.08f), TextAlignmentOptions.Center,
                new Vector2(0.35f, 0.72f), new Vector2(0.65f, 0.90f));
        }

        private static CustomerStageUI BuildCustomerStageUI(
            Transform parent, TMP_FontAsset serifFont, TMP_FontAsset boldFont, TMP_FontAsset uiFont, Sprite sprBoat)
        {
            CustomerStageUI stageUI = parent.gameObject.AddComponent<CustomerStageUI>();

            // Bóng sau lưng bên phải nhân vật (bọc RectMask2D trùng lòng cửa sổ, đứng TRƯỚC CustomerRoot để nhân vật che phần lớn thân bóng)
            GameObject shadowMaskObj = new GameObject("WallShadowMask", typeof(RectTransform), typeof(RectMask2D));
            shadowMaskObj.transform.SetParent(parent, false);
            RectTransform shadowMaskRt = shadowMaskObj.GetComponent<RectTransform>();
            shadowMaskRt.anchorMin = new Vector2(0.345f, 0.442f);
            shadowMaskRt.anchorMax = new Vector2(0.654f, 0.794f);
            shadowMaskRt.offsetMin = Vector2.zero;
            shadowMaskRt.offsetMax = Vector2.zero;

            GameObject shadowObj = new GameObject("WallShadow", typeof(RectTransform), typeof(Image));
            shadowObj.transform.SetParent(shadowMaskRt, false);
            RectTransform shadowRt = shadowObj.GetComponent<RectTransform>();
            shadowRt.anchorMin = new Vector2(0.453f, 0.00f);
            shadowRt.anchorMax = new Vector2(0.948f, 1.00f);
            shadowRt.offsetMin = Vector2.zero;
            shadowRt.offsetMax = Vector2.zero;
            Image shadowImg = shadowObj.GetComponent<Image>();
            shadowImg.preserveAspect = true;
            shadowImg.raycastTarget = false;

            // Khung chân dung khách (có Button để bấm vào xem lại lời thoại)
            GameObject customerRoot = new GameObject("CustomerRoot", typeof(RectTransform));
            customerRoot.transform.SetParent(parent, false);
            RectTransform custRt = customerRoot.GetComponent<RectTransform>();
            custRt.anchorMin = new Vector2(0.36f, 0.36f);
            custRt.anchorMax = new Vector2(0.64f, 0.85f);
            custRt.offsetMin = Vector2.zero;
            custRt.offsetMax = Vector2.zero;

            GameObject portraitObj = new GameObject("CustomerPortrait", typeof(RectTransform), typeof(Image), typeof(Button));
            portraitObj.transform.SetParent(custRt, false);
            RectTransform portRt = portraitObj.GetComponent<RectTransform>();
            StretchFull(portRt);
            Image portImg = portraitObj.GetComponent<Image>();
            portImg.preserveAspect = true;
            Button portBtn = portraitObj.GetComponent<Button>();
            portBtn.targetGraphic = portImg;

            // Bảng tên khách (tắt raycastTarget để không chặn click vào chân dung khách xem lại thoại)
            RectTransform namePlate = CreatePanel("NamePlate", custRt, new Color(0.09f, 0.09f, 0.10f, 0.88f));
            namePlate.anchorMin = new Vector2(0.10f, 0.92f);
            namePlate.anchorMax = new Vector2(0.90f, 1.03f);
            namePlate.offsetMin = Vector2.zero;
            namePlate.offsetMax = Vector2.zero;
            TMP_Text nameText = CreateText("NameText", namePlate, boldFont, "Vị khách", 24, ColDoPaper, TextAlignmentOptions.Center, Vector2.zero, Vector2.one);
            DisableRaycastRecursive(namePlate.gameObject);

            // Gợi ý bấm vào khách xem lại lời thoại (tắt raycastTarget để bấm trực tiếp vào dòng gợi ý vẫn mở popup)
            RectTransform reviewHint = CreatePanel("ReviewDialogueHint", custRt, new Color(0.09f, 0.09f, 0.10f, 0.82f));
            reviewHint.anchorMin = new Vector2(0.08f, 0.02f);
            reviewHint.anchorMax = new Vector2(0.92f, 0.11f);
            reviewHint.offsetMin = Vector2.zero;
            reviewHint.offsetMax = Vector2.zero;
            CreateText("HintText", reviewHint, uiFont, "[Nhấn vào khách để xem lại lời thoại]", 16, ColWarmGold, TextAlignmentOptions.Center, Vector2.zero, Vector2.one);
            DisableRaycastRecursive(reviewHint.gameObject);

            TMP_Text statusBadge = CreateText("StatusBadge", custRt, boldFont, "ĐÃ VẠCH TRẦN", 22, ColVermilion, TextAlignmentOptions.Center,
                new Vector2(0.12f, 0.81f), new Vector2(0.88f, 0.90f));
            DisableRaycastRecursive(statusBadge.gameObject);

            // Banner kết quả Bùa Soi Bóng (tắt raycastTarget để không che click phía dưới)
            RectTransform shadowBanner = CreatePanel("ShadowNoteBanner", parent, new Color(0.10f, 0.10f, 0.12f, 0.92f));
            shadowBanner.anchorMin = new Vector2(0.26f, 0.84f);
            shadowBanner.anchorMax = new Vector2(0.74f, 0.90f);
            shadowBanner.offsetMin = Vector2.zero;
            shadowBanner.offsetMax = Vector2.zero;
            TMP_Text shadowNoteText = CreateText("ShadowNoteText", shadowBanner, uiFont, "", 19, ColWarmGold, TextAlignmentOptions.Center,
                new Vector2(0.03f, 0.05f), new Vector2(0.97f, 0.95f));
            DisableRaycastRecursive(shadowBanner.gameObject);

            // Vật phẩm trên mặt bàn
            Button itemBtn = CreateButton("CounterItemSlot", parent, new Color(0.14f, 0.10f, 0.08f, 0.90f), uiFont, "", 17, ColDoPaper,
                new Vector2(0.395f, 0.280f), new Vector2(0.605f, 0.382f));
            Image itemImg = itemBtn.GetComponent<Image>();
            itemImg.preserveAspect = false;
            TMP_Text itemLabel = itemBtn.GetComponentInChildren<TMP_Text>();
            RectTransform itemLblRt = itemLabel.GetComponent<RectTransform>();
            itemLblRt.anchorMin = new Vector2(0.05f, 0.10f);
            itemLblRt.anchorMax = new Vector2(0.95f, 0.90f);
            itemLblRt.offsetMin = Vector2.zero;
            itemLblRt.offsetMax = Vector2.zero;
            itemLabel.alignment = TextAlignmentOptions.Center;
            itemLabel.enableWordWrapping = true;
            itemLabel.enableAutoSizing = true;
            itemLabel.fontSizeMin = 13f;
            itemLabel.fontSizeMax = 18f;
            itemLabel.margin = new Vector4(6, 4, 6, 4);

            // Chiếc Đò Giấy ở góc phải mặt bàn
            RectTransform boatSlot = CreatePanel("FerryBoatSlot", parent, new Color(0.16f, 0.13f, 0.10f, 0.88f));
            boatSlot.anchorMin = new Vector2(0.77f, 0.275f);
            boatSlot.anchorMax = new Vector2(0.96f, 0.415f);
            boatSlot.offsetMin = Vector2.zero;
            boatSlot.offsetMax = Vector2.zero;

            GameObject boatImgObj = new GameObject("BoatImage", typeof(RectTransform), typeof(Image));
            boatImgObj.transform.SetParent(boatSlot, false);
            RectTransform boatImgRt = boatImgObj.GetComponent<RectTransform>();
            boatImgRt.anchorMin = new Vector2(0.08f, 0.22f);
            boatImgRt.anchorMax = new Vector2(0.92f, 0.98f);
            boatImgRt.offsetMin = Vector2.zero;
            boatImgRt.offsetMax = Vector2.zero;
            Image boatImg = boatImgObj.GetComponent<Image>();
            boatImg.sprite = sprBoat;
            boatImg.preserveAspect = true;

            TMP_Text boatStatusText = CreateText("BoatStatusText", boatSlot, uiFont, "Đò Giấy Không Người", 17, ColDoPaper, TextAlignmentOptions.Center,
                new Vector2(0.02f, 0.00f), new Vector2(0.98f, 0.22f));

            Vector2[] fourOrbCenters =
            {
                new Vector2(0.375f, 0.61f),
                new Vector2(0.465f, 0.67f),
                new Vector2(0.555f, 0.76f),
                new Vector2(0.640f, 0.71f)
            };
            const float orbW = 0.080f;
            const float orbH = 0.200f;
            var spiritLights = new List<GameObject>();
            for (int i = 0; i < fourOrbCenters.Length; i++)
            {
                RectTransform orb = CreatePanel($"SpiritOrb_{i + 1}", boatSlot, ColWarmGold);
                Vector2 c = fourOrbCenters[i];
                orb.anchorMin = new Vector2(c.x - orbW * 0.5f, c.y - orbH * 0.5f);
                orb.anchorMax = new Vector2(c.x + orbW * 0.5f, c.y + orbH * 0.5f);
                orb.offsetMin = Vector2.zero;
                orb.offsetMax = Vector2.zero;
                orb.gameObject.SetActive(false);
                spiritLights.Add(orb.gameObject);
            }

            // Popup xem chi tiết vật phẩm / xem lại toàn bộ lời thoại khách (có nền mờ chặn bấm xuyên + ảnh minh họa tùy chọn + ScrollRect)
            Transform canvasRoot = parent.parent != null ? parent.parent : parent;
            RectTransform inspectOverlay = CreatePanel("InspectPopupOverlay", canvasRoot, new Color(0f, 0f, 0f, 0.65f));
            StretchFull(inspectOverlay);
            RectTransform inspectPopup = CreatePanel("InspectPopup", inspectOverlay, new Color(0.09f, 0.08f, 0.08f, 0.96f));
            inspectPopup.anchorMin = new Vector2(0.24f, 0.20f);
            inspectPopup.anchorMax = new Vector2(0.76f, 0.84f);
            inspectPopup.offsetMin = Vector2.zero;
            inspectPopup.offsetMax = Vector2.zero;

            TMP_Text inspectTitle = CreateText("Title", inspectPopup, boldFont, "Chi tiết", 26, ColWarmGold, TextAlignmentOptions.Left,
                new Vector2(0.05f, 0.84f), new Vector2(0.83f, 0.96f));

            GameObject inspectIllusObj = new GameObject("InspectIllustration", typeof(RectTransform), typeof(Image));
            inspectIllusObj.transform.SetParent(inspectPopup, false);
            RectTransform inspectIllusRt = inspectIllusObj.GetComponent<RectTransform>();
            inspectIllusRt.anchorMin = new Vector2(0.08f, 0.47f);
            inspectIllusRt.anchorMax = new Vector2(0.92f, 0.81f);
            inspectIllusRt.offsetMin = Vector2.zero;
            inspectIllusRt.offsetMax = Vector2.zero;
            Image inspectIllusImg = inspectIllusObj.GetComponent<Image>();
            inspectIllusImg.color = Color.white;
            inspectIllusImg.preserveAspect = true;
            inspectIllusImg.raycastTarget = false;
            inspectIllusObj.SetActive(false);

            ScrollRect inspectScroll = CreateScrollableTextArea(
                "BodyScrollView",
                inspectPopup,
                serifFont,
                22,
                ColDoPaper,
                8f,
                new Vector2(0.05f, 0.06f),
                new Vector2(0.95f, 0.81f),
                out TMP_Text inspectBody);
            Button inspectClose = CreateButton("CloseBtn", inspectPopup, ColVermilion, uiFont, "Đóng (X)", 18, Color.white,
                new Vector2(0.84f, 0.85f), new Vector2(0.96f, 0.95f));
            DisableButtonNavigation(inspectClose);

            SetPrivateField(stageUI, "customerRoot", customerRoot);
            SetPrivateField(stageUI, "customerPortraitImage", portImg);
            SetPrivateField(stageUI, "customerPortraitButton", portBtn);
            SetPrivateField(stageUI, "customerNamePlateText", nameText);
            SetPrivateField(stageUI, "customerStatusBadgeText", statusBadge);
            SetPrivateField(stageUI, "reviewDialogueHintObject", reviewHint.gameObject);
            SetPrivateField(stageUI, "wallShadowImage", shadowImg);
            SetPrivateField(stageUI, "shadowNoteBanner", shadowBanner.gameObject);
            SetPrivateField(stageUI, "shadowNoteText", shadowNoteText);
            SetPrivateField(stageUI, "counterItemButton", itemBtn);
            SetPrivateField(stageUI, "counterItemImage", itemImg);
            SetPrivateField(stageUI, "counterItemLabelText", itemLabel);
            SetPrivateField(stageUI, "inspectPopupPanel", inspectOverlay.gameObject);
            SetPrivateField(stageUI, "inspectPopupTitle", inspectTitle);
            SetPrivateField(stageUI, "inspectPopupBody", inspectBody);
            SetPrivateField(stageUI, "inspectPopupIllustration", inspectIllusImg);
            SetPrivateField(stageUI, "inspectPopupScrollRect", inspectScroll);
            SetPrivateField(stageUI, "inspectPopupCloseButton", inspectClose);
            SetPrivateField(stageUI, "ferryBoatImage", boatImg);
            SetPrivateField(stageUI, "ferryBoatStatusText", boatStatusText);
            SetPrivateField(stageUI, "liberatedSpiritLights", spiritLights);

            return stageUI;
        }

        private static TalismanTrayUI BuildTalismanTrayUI(
            Transform parent, TMP_FontAsset boldFont, TMP_FontAsset uiFont, TalismanController talismanCtrl)
        {
            RectTransform tray = CreatePanel("TalismanTray_Left", parent, new Color(0.14f, 0.11f, 0.09f, 0.92f));
            tray.anchorMin = new Vector2(0.02f, 0.22f);
            tray.anchorMax = new Vector2(0.24f, 0.88f);
            tray.offsetMin = Vector2.zero;
            tray.offsetMax = Vector2.zero;

            TalismanTrayUI trayUI = tray.gameObject.AddComponent<TalismanTrayUI>();

            CreateText("TrayTitle", tray, boldFont, "KHAY LÁ BÙA", 23, ColWarmGold, TextAlignmentOptions.Center,
                new Vector2(0.04f, 0.925f), new Vector2(0.96f, 0.985f));

            TMP_Text hoThanStatus = CreateText("HoThanStatusText", tray, uiFont, "Dưới quầy: Bùa Hộ Thân ĐANG BẬT", 14, ColWarmGold,
                TextAlignmentOptions.Center, new Vector2(0.04f, 0.885f), new Vector2(0.96f, 0.925f));
            hoThanStatus.gameObject.SetActive(false);

            // Danh sách 6 ô bùa (VerticalLayoutGroup + LayoutElement tránh chồng chữ)
            GameObject listObj = new GameObject("TalismanSlotList", typeof(RectTransform), typeof(VerticalLayoutGroup));
            listObj.transform.SetParent(tray, false);
            RectTransform listRt = listObj.GetComponent<RectTransform>();
            listRt.anchorMin = new Vector2(0.04f, 0.34f);
            listRt.anchorMax = new Vector2(0.96f, 0.910f);
            listRt.offsetMin = Vector2.zero;
            listRt.offsetMax = Vector2.zero;

            VerticalLayoutGroup vlg = listObj.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(4, 4, 4, 4);
            vlg.spacing = 6f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Template 1 ô lá bùa
            RectTransform slotTplRt = CreatePanel("TalismanSlotTemplate", tray, new Color(0.24f, 0.18f, 0.13f, 0.96f));
            Button slotTemplate = slotTplRt.gameObject.AddComponent<Button>();
            slotTemplate.targetGraphic = slotTplRt.GetComponent<Image>();
            LayoutElement slotLe = slotTplRt.gameObject.AddComponent<LayoutElement>();
            slotLe.minHeight = 52f;
            slotLe.preferredHeight = 52f;

            CreateText("NameText", slotTplRt, boldFont, "Bùa Kính Chiếu", 17, ColDoPaper, TextAlignmentOptions.MidlineLeft,
                new Vector2(0.05f, 0.05f), new Vector2(0.64f, 0.95f));
            CreateText("CountText", slotTplRt, uiFont, "x2", 15, ColWarmGold, TextAlignmentOptions.MidlineRight,
                new Vector2(0.64f, 0.05f), new Vector2(0.95f, 0.95f));
            slotTplRt.gameObject.SetActive(false);

            // Khung mô tả chi tiết & Nút kích hoạt phía dưới khay
            RectTransform detailBox = CreatePanel("TalismanDetailBox", tray, new Color(0.10f, 0.08f, 0.07f, 0.95f));
            detailBox.anchorMin = new Vector2(0.04f, 0.02f);
            detailBox.anchorMax = new Vector2(0.96f, 0.325f);
            detailBox.offsetMin = Vector2.zero;
            detailBox.offsetMax = Vector2.zero;

            TMP_Text selectedName = CreateText("SelectedNameText", detailBox, boldFont, "Chọn 1 lá bùa", 18, ColWarmGold,
                TextAlignmentOptions.MidlineLeft, new Vector2(0.05f, 0.78f), new Vector2(0.95f, 0.97f));
            TMP_Text selectedDesc = CreateText("SelectedDescText", detailBox, uiFont, "", 14, ColDoPaper,
                TextAlignmentOptions.TopLeft, new Vector2(0.05f, 0.31f), new Vector2(0.95f, 0.77f));
            selectedDesc.lineSpacing = 3f;

            Button useBtn = CreateButton("UseTalismanBtn", detailBox, ColVermilion, boldFont, "Kích Hoạt Bùa", 18, Color.white,
                new Vector2(0.06f, 0.05f), new Vector2(0.94f, 0.28f));

            SetPrivateField(trayUI, "talismanController", talismanCtrl);
            SetPrivateField(trayUI, "slotContainer", listObj.transform);
            SetPrivateField(trayUI, "slotButtonTemplate", slotTemplate);
            SetPrivateField(trayUI, "selectedNameText", selectedName);
            SetPrivateField(trayUI, "selectedDescText", selectedDesc);
            SetPrivateField(trayUI, "hoThanStatusText", hoThanStatus);
            SetPrivateField(trayUI, "useSelectedButton", useBtn);
            SetPrivateField(trayUI, "useSelectedButtonLabel", useBtn.GetComponentInChildren<TMP_Text>());

            return trayUI;
        }

        private static InterNightShopUI BuildInterNightShopUI(
            Transform parent, TMP_FontAsset serifFont, TMP_FontAsset boldFont, TMP_FontAsset uiFont, TalismanController talismanCtrl)
        {
            RectTransform overlay = CreatePanel("InterNightShopOverlay", parent, new Color(0.04f, 0.05f, 0.05f, 0.90f));
            StretchFull(overlay);

            InterNightShopUI shopUI = overlay.gameObject.AddComponent<InterNightShopUI>();

            RectTransform card = CreatePanel("ShopCard", overlay, ColWoodDark);
            card.anchorMin = new Vector2(0.10f, 0.06f);
            card.anchorMax = new Vector2(0.90f, 0.89f);
            card.offsetMin = Vector2.zero;
            card.offsetMax = Vector2.zero;

            // Header chế tạo bùa (bỏ chữ cửa hàng, bỏ subtitle và bỏ Dương Khí vì HUD đã hiển thị)
            RectTransform header = CreatePanel("ShopHeader", card, new Color(0.11f, 0.09f, 0.08f, 0.96f));
            header.anchorMin = new Vector2(0.02f, 0.86f);
            header.anchorMax = new Vector2(0.98f, 0.98f);
            header.offsetMin = Vector2.zero;
            header.offsetMax = Vector2.zero;

            TMP_Text title = CreateText("ShopTitle", header, boldFont, "CHẾ TẠO BÙA", 28, ColWarmGold,
                TextAlignmentOptions.MidlineLeft, new Vector2(0.02f, 0.12f), new Vector2(0.70f, 0.88f));
            TMP_Text hhText = CreateText("ShopHuongHoa", header, boldFont, "Hương Hỏa: 0", 22, ColWarmGold,
                TextAlignmentOptions.MidlineRight, new Vector2(0.70f, 0.12f), new Vector2(0.98f, 0.88f));

            // Danh sách bùa bày bán
            RectTransform listPanel = CreatePanel("ShopListPanel", card, new Color(0.12f, 0.10f, 0.09f, 0.94f));
            listPanel.anchorMin = new Vector2(0.02f, 0.25f);
            listPanel.anchorMax = new Vector2(0.98f, 0.84f);
            listPanel.offsetMin = Vector2.zero;
            listPanel.offsetMax = Vector2.zero;

            GameObject listObj = new GameObject("ShopListContainer", typeof(RectTransform), typeof(VerticalLayoutGroup));
            listObj.transform.SetParent(listPanel, false);
            RectTransform listRt = listObj.GetComponent<RectTransform>();
            StretchFull(listRt);

            VerticalLayoutGroup vlg = listObj.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(14, 14, 10, 10);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Template 1 dòng sản phẩm bùa (có IconImage hiển thị Tal_01..06)
            RectTransform rowTpl = CreatePanel("ShopRowTemplate", listPanel, new Color(0.20f, 0.16f, 0.13f, 0.96f));
            LayoutElement rowLe = rowTpl.gameObject.AddComponent<LayoutElement>();
            rowLe.minHeight = 72f;
            rowLe.preferredHeight = 72f;

            GameObject shopIconObj = new GameObject("IconImage", typeof(RectTransform), typeof(Image));
            shopIconObj.transform.SetParent(rowTpl, false);
            RectTransform shopIconRt = shopIconObj.GetComponent<RectTransform>();
            shopIconRt.anchorMin = new Vector2(0.015f, 0.10f);
            shopIconRt.anchorMax = new Vector2(0.075f, 0.90f);
            shopIconRt.offsetMin = Vector2.zero;
            shopIconRt.offsetMax = Vector2.zero;
            Image shopIconImg = shopIconObj.GetComponent<Image>();
            shopIconImg.color = Color.white;
            shopIconImg.preserveAspect = true;
            shopIconImg.raycastTarget = false;

            CreateText("NameText", rowTpl, boldFont, "Bùa Kính Chiếu", 20, ColWarmGold, TextAlignmentOptions.MidlineLeft,
                new Vector2(0.085f, 0.10f), new Vector2(0.25f, 0.90f));
            CreateText("DescText", rowTpl, serifFont, "Mô tả tác dụng lá bùa.", 16, ColDoPaper, TextAlignmentOptions.MidlineLeft,
                new Vector2(0.26f, 0.08f), new Vector2(0.60f, 0.92f));
            CreateText("StockOwnedText", rowTpl, uiFont, "Trong túi: 0 • Còn lượt: 2/2", 16, ColDoPaper, TextAlignmentOptions.Center,
                new Vector2(0.61f, 0.10f), new Vector2(0.81f, 0.90f));
            CreateButton("BuyButton", rowTpl, ColVermilion, boldFont, "Chế tạo (15 HH)", 17, Color.white,
                new Vector2(0.82f, 0.14f), new Vector2(0.98f, 0.86f));
            rowTpl.gameObject.SetActive(false);

            // Thanh thanh tẩy bằng Bùa Tịnh Quán
            RectTransform tinhQuanBar = CreatePanel("TinhQuanBar", card, new Color(0.15f, 0.21f, 0.19f, 0.96f));
            tinhQuanBar.anchorMin = new Vector2(0.02f, 0.12f);
            tinhQuanBar.anchorMax = new Vector2(0.98f, 0.23f);
            tinhQuanBar.offsetMin = Vector2.zero;
            tinhQuanBar.offsetMax = Vector2.zero;

            TMP_Text tqInfo = CreateText("TinhQuanInfoText", tinhQuanBar, uiFont, "Bùa Tịnh Quán hiện có: 0", 18, ColDoPaper,
                TextAlignmentOptions.MidlineLeft, new Vector2(0.02f, 0.10f), new Vector2(0.68f, 0.90f));
            Button useTqBtn = CreateButton("UseTinhQuanBtn", tinhQuanBar, new Color(0.82f, 0.63f, 0.22f, 1f), boldFont,
                "Đốt Tịnh Quán (+1 Dương Khí)", 18, ColInkBlack, new Vector2(0.70f, 0.16f), new Vector2(0.98f, 0.84f));

            // Nút sang đêm tiếp theo
            Button continueBtn = CreateButton("ContinueNextNightBtn", card, ColVermilion, boldFont, "Hoàn Tất — Sang Đêm Tiếp Theo >>", 22, Color.white,
                new Vector2(0.28f, 0.02f), new Vector2(0.72f, 0.10f));

            SetPrivateField(shopUI, "talismanController", talismanCtrl);
            SetPrivateField(shopUI, "rootPanel", overlay.gameObject);
            SetPrivateField(shopUI, "titleText", title);
            SetPrivateField(shopUI, "huongHoaText", hhText);
            SetPrivateField(shopUI, "shopListContainer", listObj.transform);
            SetPrivateField(shopUI, "shopRowTemplate", rowTpl.gameObject);
            SetPrivateField(shopUI, "tinhQuanInfoText", tqInfo);
            SetPrivateField(shopUI, "useTinhQuanButton", useTqBtn);
            SetPrivateField(shopUI, "useTinhQuanButtonLabel", useTqBtn.GetComponentInChildren<TMP_Text>());
            SetPrivateField(shopUI, "continueButton", continueBtn);
            SetPrivateField(shopUI, "continueButtonLabel", continueBtn.GetComponentInChildren<TMP_Text>());

            return shopUI;
        }

        private static DecisionPanelUI BuildDecisionPanelUI(Transform parent, TMP_FontAsset boldFont, TMP_FontAsset uiFont)
        {
            RectTransform root = CreatePanel("DecisionPanel_Right", parent, new Color(0.14f, 0.11f, 0.09f, 0.92f));
            root.anchorMin = new Vector2(0.76f, 0.41f);
            root.anchorMax = new Vector2(0.98f, 0.88f);
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;

            DecisionPanelUI ui = root.gameObject.AddComponent<DecisionPanelUI>();

            CreateText("Title", root, boldFont, "CHỐT QUYẾT ĐỊNH", 23, ColWarmGold, TextAlignmentOptions.Center,
                new Vector2(0.05f, 0.89f), new Vector2(0.95f, 0.97f));

            TMP_Text obsText = CreateText("ObservationNote", root, uiFont, "", 17, ColDoPaper, TextAlignmentOptions.TopLeft,
                new Vector2(0.06f, 0.62f), new Vector2(0.94f, 0.88f));
            obsText.lineSpacing = 4f;

            Button btnServe = CreateButton("Btn_ServeOffering", root, new Color(0.24f, 0.42f, 0.28f, 1f), boldFont, "Giao Món Lễ", 21, Color.white,
                new Vector2(0.08f, 0.48f), new Vector2(0.92f, 0.59f));
            Button btnRefuse = CreateButton("Btn_Refuse", root, new Color(0.38f, 0.32f, 0.24f, 1f), boldFont, "Từ Chối / Tiễn Khách", 21, Color.white,
                new Vector2(0.08f, 0.35f), new Vector2(0.92f, 0.46f));
            Button btnExorcise = CreateButton("Btn_Exorcise", root, ColVermilion, boldFont, "Trấn Yểm Ác Linh", 21, Color.white,
                new Vector2(0.08f, 0.22f), new Vector2(0.92f, 0.33f));
            Button btnLiberate = CreateButton("Btn_Liberate", root, new Color(0.76f, 0.60f, 0.20f, 1f), boldFont, "Mời Lên Đò Siêu Thoát", 19, ColInkBlack,
                new Vector2(0.08f, 0.09f), new Vector2(0.92f, 0.20f));
            Button btnScapegoat = CreateButton("Btn_Scapegoat", root, new Color(0.45f, 0.10f, 0.14f, 1f), boldFont, "Giao Đò Làm Lễ", 20, Color.white,
                new Vector2(0.08f, 0.09f), new Vector2(0.92f, 0.20f));

            // Popup chọn món lễ vàng mã
            RectTransform picker = CreatePanel("OfferingPickerPopup", parent, new Color(0.11f, 0.09f, 0.08f, 0.96f));
            picker.anchorMin = new Vector2(0.29f, 0.26f);
            picker.anchorMax = new Vector2(0.71f, 0.78f);
            picker.offsetMin = Vector2.zero;
            picker.offsetMax = Vector2.zero;

            CreateText("PickerTitle", picker, boldFont, "CHỌN MÓN LỄ VÀNG MÃ GIAO KHÁCH", 23, ColWarmGold, TextAlignmentOptions.Center,
                new Vector2(0.05f, 0.85f), new Vector2(0.86f, 0.96f));
            Button closePicker = CreateButton("ClosePickerBtn", picker, ColVermilion, uiFont, "X", 22, Color.white,
                new Vector2(0.89f, 0.86f), new Vector2(0.96f, 0.95f));

            GameObject listContainer = new GameObject("OfferingList", typeof(RectTransform), typeof(VerticalLayoutGroup));
            listContainer.transform.SetParent(picker, false);
            RectTransform listRt = listContainer.GetComponent<RectTransform>();
            listRt.anchorMin = new Vector2(0.06f, 0.06f);
            listRt.anchorMax = new Vector2(0.94f, 0.82f);
            listRt.offsetMin = Vector2.zero;
            listRt.offsetMax = Vector2.zero;
            VerticalLayoutGroup vlg = listContainer.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(8, 8, 8, 8);
            vlg.spacing = 14f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            Button offeringBtnTemplate = CreateButton("OfferingBtnTemplate", picker, new Color(0.24f, 0.20f, 0.16f, 1f), uiFont, "Món lễ", 22, ColDoPaper,
                Vector2.zero, Vector2.one);
            LayoutElement ole = offeringBtnTemplate.gameObject.AddComponent<LayoutElement>();
            ole.minHeight = 68f;
            ole.preferredHeight = 68f;
            offeringBtnTemplate.gameObject.SetActive(false);

            SetPrivateField(ui, "rootPanel", root.gameObject);
            SetPrivateField(ui, "observationNoteText", obsText);
            SetPrivateField(ui, "serveOfferingButton", btnServe);
            SetPrivateField(ui, "refuseButton", btnRefuse);
            SetPrivateField(ui, "exorciseButton", btnExorcise);
            SetPrivateField(ui, "liberateButton", btnLiberate);
            SetPrivateField(ui, "scapegoatRitualButton", btnScapegoat);
            SetPrivateField(ui, "offeringPickerPanel", picker.gameObject);
            SetPrivateField(ui, "offeringListContainer", listContainer.transform);
            SetPrivateField(ui, "offeringButtonPrefab", offeringBtnTemplate);
            SetPrivateField(ui, "closeOfferingPickerButton", closePicker);

            return ui;
        }

        private static DialogueUI BuildDialogueUI(Transform parent, TMP_FontAsset serifFont, TMP_FontAsset boldFont, TMP_FontAsset uiFont)
        {
            RectTransform root = CreatePanel("DialogueBox_Bottom", parent, new Color(0.09f, 0.08f, 0.08f, 0.94f));
            root.anchorMin = new Vector2(0.06f, 0.02f);
            root.anchorMax = new Vector2(0.94f, 0.20f);
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;

            Button advanceBtn = root.gameObject.AddComponent<Button>();
            advanceBtn.transition = Selectable.Transition.None;
            DisableButtonNavigation(advanceBtn);

            DialogueUI ui = root.gameObject.AddComponent<DialogueUI>();

            RectTransform speakerBadge = CreatePanel("SpeakerBadge", root, ColVermilion);
            speakerBadge.anchorMin = new Vector2(0.02f, 0.90f);
            speakerBadge.anchorMax = new Vector2(0.30f, 1.18f);
            speakerBadge.offsetMin = Vector2.zero;
            speakerBadge.offsetMax = Vector2.zero;
            TMP_Text speakerText = CreateText("SpeakerText", speakerBadge, boldFont, "An", 23, ColDoPaper, TextAlignmentOptions.Center, Vector2.zero, Vector2.one);

            TMP_Text bodyText = CreateText("DialogueBodyText", root, serifFont, "", 26, ColDoPaper, TextAlignmentOptions.TopLeft,
                new Vector2(0.03f, 0.16f), new Vector2(0.97f, 0.85f));
            bodyText.lineSpacing = 6f;

            TMP_Text continuePrompt = CreateText("ContinuePrompt", root, uiFont, "[ Nhấn Chuột / Space để tiếp tục ▼ ]", 17, ColWarmGold, TextAlignmentOptions.Right,
                new Vector2(0.62f, 0.03f), new Vector2(0.97f, 0.18f));

            Button skipBtn = CreateButton("SkipSeenButton", root, new Color(0.26f, 0.22f, 0.16f, 0.95f), uiFont, "Tua nhanh (Đã đọc) >>", 17, ColWarmGold,
                new Vector2(0.76f, 0.90f), new Vector2(0.98f, 1.16f));
            DisableButtonNavigation(skipBtn);
            TMP_Text skipLabel = skipBtn.GetComponentInChildren<TMP_Text>();

            SetPrivateField(ui, "rootPanel", root.gameObject);
            SetPrivateField(ui, "speakerNameText", speakerText);
            SetPrivateField(ui, "speakerBadgeObject", speakerBadge.gameObject);
            SetPrivateField(ui, "bodyText", bodyText);
            SetPrivateField(ui, "continuePromptText", continuePrompt);
            SetPrivateField(ui, "advanceButton", advanceBtn);
            SetPrivateField(ui, "skipSeenButton", skipBtn);
            SetPrivateField(ui, "skipSeenButtonLabel", skipLabel);

            return ui;
        }

        private static LedgerUI BuildLedgerUI(Transform parent, TMP_FontAsset serifFont, TMP_FontAsset boldFont, TMP_FontAsset uiFont)
        {
            RectTransform overlay = CreatePanel("LedgerOverlay", parent, new Color(0f, 0f, 0f, 0.72f));
            StretchFull(overlay);

            LedgerUI ui = overlay.gameObject.AddComponent<LedgerUI>();

            RectTransform book = CreatePanel("SoHoaVangBook", overlay, ColDoPaper);
            book.anchorMin = new Vector2(0.11f, 0.08f);
            book.anchorMax = new Vector2(0.89f, 0.86f);
            book.offsetMin = Vector2.zero;
            book.offsetMax = Vector2.zero;

            RectTransform header = CreatePanel("BookHeader", book, ColWoodDark);
            header.anchorMin = new Vector2(0.052f, 0.912f);
            header.anchorMax = new Vector2(0.948f, 1.015f);
            header.offsetMin = Vector2.zero;
            header.offsetMax = Vector2.zero;

            CreateText("BookTitle", header, boldFont, "SỔ HÓA VÀNG", 26, ColDoPaper, TextAlignmentOptions.Left,
                new Vector2(0.02f, 0.10f), new Vector2(0.28f, 0.90f));
            Button closeBtn = CreateButton("CloseBookBtn", header, ColVermilion, boldFont, "Đóng Sổ (X)", 18, Color.white,
                new Vector2(0.83f, 0.16f), new Vector2(0.98f, 0.84f));

            Button tab1 = CreateButton("Tab_Rules", header, ColVermilion, uiFont, "Phong tục & Lễ", 17, Color.white,
                new Vector2(0.29f, 0.16f), new Vector2(0.46f, 0.84f));
            Button tab2 = CreateButton("Tab_Signs", header, ColWoodDark, uiFont, "Âm Dương", 17, Color.white,
                new Vector2(0.47f, 0.16f), new Vector2(0.62f, 0.84f));
            Button tab3 = CreateButton("Tab_Journal", header, ColWoodDark, uiFont, "Ghi chép & Vật chứng", 17, Color.white,
                new Vector2(0.63f, 0.16f), new Vector2(0.82f, 0.84f));

            // Trang trái: nằm gọn trong viền đỏ trang trái, có RectMask2D + ScrollRect tránh tràn khi mở nhiều mục
            RectTransform leftPage = CreatePanel("LeftPage", book, ColDoPaperDark);
            leftPage.anchorMin = new Vector2(0.125f, 0.195f);
            leftPage.anchorMax = new Vector2(0.448f, 0.805f);
            leftPage.offsetMin = Vector2.zero;
            leftPage.offsetMax = Vector2.zero;
            leftPage.gameObject.AddComponent<RectMask2D>();

            GameObject listObj = new GameObject("EntryList", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            listObj.transform.SetParent(leftPage, false);
            RectTransform listRt = listObj.GetComponent<RectTransform>();
            listRt.anchorMin = new Vector2(0f, 1f);
            listRt.anchorMax = new Vector2(1f, 1f);
            listRt.pivot = new Vector2(0.5f, 1f);
            listRt.offsetMin = Vector2.zero;
            listRt.offsetMax = Vector2.zero;
            VerticalLayoutGroup vlg = listObj.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(8, 8, 8, 8);
            vlg.spacing = 8f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            ContentSizeFitter listFitter = listObj.GetComponent<ContentSizeFitter>();
            listFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            listFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect leftScroll = leftPage.gameObject.AddComponent<ScrollRect>();
            leftScroll.content = listRt;
            leftScroll.viewport = leftPage;
            leftScroll.horizontal = false;
            leftScroll.vertical = true;
            leftScroll.movementType = ScrollRect.MovementType.Clamped;
            leftScroll.scrollSensitivity = 30f;

            Button entryTemplate = CreateButton("EntryBtnTemplate", leftPage, new Color(0.24f, 0.19f, 0.14f, 0.94f), uiFont, "Mục ghi chép", 17, ColDoPaper,
                Vector2.zero, Vector2.one);
            TMP_Text entryLabel = entryTemplate.GetComponentInChildren<TMP_Text>();
            entryLabel.alignment = TextAlignmentOptions.MidlineLeft;
            entryLabel.enableWordWrapping = true;
            entryLabel.enableAutoSizing = true;
            entryLabel.fontSizeMin = 13f;
            entryLabel.fontSizeMax = 17f;
            entryLabel.margin = new Vector4(10, 4, 8, 4);
            LayoutElement le = entryTemplate.gameObject.AddComponent<LayoutElement>();
            le.minHeight = 56f;
            le.preferredHeight = 56f;
            entryTemplate.gameObject.SetActive(false);

            // Trang phải: Nội dung chi tiết (nằm gọn trong viền đỏ trang phải, tách hẳn gáy sổ, có ScrollRect + RectMask2D)
            RectTransform rightPage = CreatePanel("RightPage", book, new Color(0.94f, 0.89f, 0.74f, 1f));
            rightPage.anchorMin = new Vector2(0.552f, 0.195f);
            rightPage.anchorMax = new Vector2(0.875f, 0.805f);
            rightPage.offsetMin = Vector2.zero;
            rightPage.offsetMax = Vector2.zero;

            TMP_Text detailTitle = CreateText("DetailTitle", rightPage, boldFont, "", 23, ColVermilion, TextAlignmentOptions.MidlineLeft,
                new Vector2(0.03f, 0.83f), new Vector2(0.97f, 0.98f));
            detailTitle.enableWordWrapping = true;
            detailTitle.enableAutoSizing = true;
            detailTitle.fontSizeMin = 17f;
            detailTitle.fontSizeMax = 23f;
            GameObject detailIllusObj = new GameObject("DetailIllustration", typeof(RectTransform), typeof(Image));
            detailIllusObj.transform.SetParent(rightPage, false);
            RectTransform detailIllusRt = detailIllusObj.GetComponent<RectTransform>();
            detailIllusRt.anchorMin = new Vector2(0.06f, 0.48f);
            detailIllusRt.anchorMax = new Vector2(0.94f, 0.81f);
            detailIllusRt.offsetMin = Vector2.zero;
            detailIllusRt.offsetMax = Vector2.zero;
            Image detailIllusImg = detailIllusObj.GetComponent<Image>();
            detailIllusImg.color = Color.white;
            detailIllusImg.preserveAspect = true;
            detailIllusImg.raycastTarget = false;
            detailIllusObj.SetActive(false);

            ScrollRect detailScroll = CreateScrollableTextArea(
                "DetailBodyScrollView",
                rightPage,
                serifFont,
                19,
                ColInkBlack,
                6f,
                new Vector2(0.03f, 0.03f),
                new Vector2(0.97f, 0.81f),
                out TMP_Text detailBody);

            SetPrivateField(ui, "rootPanel", overlay.gameObject);
            SetPrivateField(ui, "closeButton", closeBtn);
            SetPrivateField(ui, "tabCustomRulesButton", tab1);
            SetPrivateField(ui, "tabYinYangSignsButton", tab2);
            SetPrivateField(ui, "tabJournalButton", tab3);
            SetPrivateField(ui, "entryListContainer", listObj.transform);
            SetPrivateField(ui, "entryButtonPrefab", entryTemplate);
            SetPrivateField(ui, "detailTitleText", detailTitle);
            SetPrivateField(ui, "detailBodyText", detailBody);
            SetPrivateField(ui, "detailScrollRect", detailScroll);
            SetPrivateField(ui, "detailIllustration", detailIllusImg);

            return ui;
        }

        private static NightSummaryUI BuildNightSummaryUI(Transform parent, TMP_FontAsset serifFont, TMP_FontAsset boldFont, TMP_FontAsset uiFont)
        {
            RectTransform overlay = CreatePanel("NightSummaryOverlay", parent, new Color(0.04f, 0.05f, 0.05f, 0.88f));
            StretchFull(overlay);

            NightSummaryUI ui = overlay.gameObject.AddComponent<NightSummaryUI>();

            RectTransform card = CreatePanel("SummaryCard", overlay, ColWoodDark);
            card.anchorMin = new Vector2(0.25f, 0.22f);
            card.anchorMax = new Vector2(0.75f, 0.78f);
            card.offsetMin = Vector2.zero;
            card.offsetMax = Vector2.zero;

            TMP_Text title = CreateText("Title", card, boldFont, "KẾT THÚC ĐÊM", 32, ColWarmGold, TextAlignmentOptions.Center,
                new Vector2(0.06f, 0.78f), new Vector2(0.94f, 0.92f));
            TMP_Text stats = CreateText("StatsBody", card, serifFont, "", 25, ColDoPaper, TextAlignmentOptions.TopLeft,
                new Vector2(0.10f, 0.28f), new Vector2(0.90f, 0.72f));
            stats.lineSpacing = 10f;
            Button nextBtn = CreateButton("NextNightBtn", card, ColVermilion, boldFont, "Sang Đêm Tiếp Theo >>", 24, Color.white,
                new Vector2(0.24f, 0.08f), new Vector2(0.76f, 0.22f));

            SetPrivateField(ui, "rootPanel", overlay.gameObject);
            SetPrivateField(ui, "titleText", title);
            SetPrivateField(ui, "statsBodyText", stats);
            SetPrivateField(ui, "nextNightButton", nextBtn);
            SetPrivateField(ui, "nextNightButtonLabel", nextBtn.GetComponentInChildren<TMP_Text>());

            return ui;
        }

        private static HUDController BuildHUD(
            Transform parent, TMP_FontAsset boldFont, TMP_FontAsset uiFont, Sprite sprCandle, LedgerUI ledgerUI)
        {
            RectTransform topBar = CreatePanel("TopHUD", parent, new Color(0.08f, 0.08f, 0.09f, 0.92f));
            topBar.anchorMin = new Vector2(0f, 0.91f);
            topBar.anchorMax = new Vector2(1f, 1f);
            topBar.offsetMin = Vector2.zero;
            topBar.offsetMax = Vector2.zero;

            HUDController hud = topBar.gameObject.AddComponent<HUDController>();

            // 4 ngọn nến Dương Khí bên trái
            var candles = new List<Image>();
            for (int i = 0; i < 4; i++)
            {
                GameObject cObj = new GameObject($"Candle_{i + 1}", typeof(RectTransform), typeof(Image));
                cObj.transform.SetParent(topBar, false);
                RectTransform cRt = cObj.GetComponent<RectTransform>();
                float x = 0.02f + i * 0.028f;
                cRt.anchorMin = new Vector2(x, 0.16f);
                cRt.anchorMax = new Vector2(x + 0.022f, 0.84f);
                cRt.offsetMin = Vector2.zero;
                cRt.offsetMax = Vector2.zero;
                Image cImg = cObj.GetComponent<Image>();
                cImg.sprite = sprCandle;
                cImg.preserveAspect = true;
                candles.Add(cImg);
            }

            TMP_Text dkText = CreateText("DuongKhiText", topBar, uiFont, "Dương Khí: 4/4", 20, ColWarmGold, TextAlignmentOptions.Left,
                new Vector2(0.14f, 0.15f), new Vector2(0.25f, 0.85f));
            TMP_Text hhText = CreateText("HuongHoaText", topBar, uiFont, "Hương Hỏa: 15", 20, ColDoPaper, TextAlignmentOptions.Left,
                new Vector2(0.26f, 0.15f), new Vector2(0.37f, 0.85f));

            // Giữa: Đêm hiện tại (đã loại bỏ bộ đếm số lượng khách)
            TMP_Text dateText = CreateText("NightDateText", topBar, boldFont, "ĐÊM 1 • 11/7 Âm lịch", 24, ColWarmGold, TextAlignmentOptions.Center,
                new Vector2(0.37f, 0.48f), new Vector2(0.66f, 0.94f));
            TMP_Text titleText = CreateText("NightTitleText", topBar, uiFont, "Mở Cửa Tiệm", 18, ColDoPaper, TextAlignmentOptions.Center,
                new Vector2(0.37f, 0.06f), new Vector2(0.66f, 0.48f));

            // Nhãn Bùa Hộ Thân (ẩn mặc định theo thiết kế UI mới — dùng bùa dán dưới bàn & ô trong khay bùa)
            RectTransform shieldBadge = CreatePanel("HoThanBadge", topBar, new Color(0.60f, 0.42f, 0.12f, 1f));
            shieldBadge.anchorMin = new Vector2(0.71f, 0.20f);
            shieldBadge.anchorMax = new Vector2(0.81f, 0.80f);
            shieldBadge.offsetMin = Vector2.zero;
            shieldBadge.offsetMax = Vector2.zero;
            CreateText("ShieldTxt", shieldBadge, uiFont, "Hộ Thân: Bật", 16, Color.white, TextAlignmentOptions.Center, Vector2.zero, Vector2.one);
            shieldBadge.gameObject.SetActive(false);

            // Nút Sổ Hóa Vàng + chấm đỏ chưa đọc
            Button ledgerBtn = CreateButton("OpenLedgerBtn", topBar, ColWoodDark, boldFont, "Sổ Hóa Vàng", 20, ColDoPaper,
                new Vector2(0.82f, 0.15f), new Vector2(0.925f, 0.85f));
            RectTransform unreadDot = CreatePanel("UnreadDot", ledgerBtn.transform, ColVermilion);
            unreadDot.anchorMin = new Vector2(0.88f, 0.72f);
            unreadDot.anchorMax = new Vector2(0.98f, 0.98f);
            unreadDot.offsetMin = Vector2.zero;
            unreadDot.offsetMax = Vector2.zero;

            Button menuBtn = CreateButton("MenuBtn", topBar, new Color(0.24f, 0.24f, 0.26f, 1f), uiFont, "Menu", 19, Color.white,
                new Vector2(0.935f, 0.15f), new Vector2(0.988f, 0.85f));

            // Thanh Toast thông báo ngắn dưới TopHUD (tắt raycastTarget để không chặn tương tác phía dưới)
            RectTransform toastPanel = CreatePanel("ToastPanel", parent, new Color(0.12f, 0.08f, 0.07f, 0.94f));
            toastPanel.anchorMin = new Vector2(0.24f, 0.845f);
            toastPanel.anchorMax = new Vector2(0.76f, 0.905f);
            toastPanel.offsetMin = Vector2.zero;
            toastPanel.offsetMax = Vector2.zero;
            TMP_Text toastText = CreateText("ToastText", toastPanel, uiFont, "", 19, ColWarmGold, TextAlignmentOptions.Center,
                new Vector2(0.03f, 0.05f), new Vector2(0.97f, 0.95f));
            DisableRaycastRecursive(toastPanel.gameObject);

            SetPrivateField(hud, "candleIcons", candles);
            SetPrivateField(hud, "duongKhiValueText", dkText);
            SetPrivateField(hud, "huongHoaText", hhText);
            SetPrivateField(hud, "nightDateText", dateText);
            SetPrivateField(hud, "nightTitleText", titleText);
            SetPrivateField(hud, "hoThanBadgeObject", shieldBadge.gameObject);
            SetPrivateField(hud, "openLedgerButton", ledgerBtn);
            SetPrivateField(hud, "ledgerUnreadDot", unreadDot.gameObject);
            SetPrivateField(hud, "mainMenuButton", menuBtn);
            SetPrivateField(hud, "toastPanel", toastPanel.gameObject);
            SetPrivateField(hud, "toastText", toastText);
            SetPrivateField(hud, "ledgerUI", ledgerUI);

            return hud;
        }

        // ============================================================
        // HỘP THOẠI XÁC NHẬN DÙNG CHUNG & HÀM TIỆN ÍCH DỰNG UI
        // ============================================================

        private static ConfirmDialogUI BuildConfirmDialogUI(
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

        private static ScrollRect CreateScrollableTextArea(
            string name,
            Transform parent,
            TMP_FontAsset font,
            float fontSize,
            Color color,
            float lineSpacing,
            Vector2 anchorMin,
            Vector2 anchorMax,
            out TMP_Text bodyText)
        {
            GameObject scrollObj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            scrollObj.transform.SetParent(parent, false);
            RectTransform scrollRt = scrollObj.GetComponent<RectTransform>();
            scrollRt.anchorMin = anchorMin;
            scrollRt.anchorMax = anchorMax;
            scrollRt.offsetMin = Vector2.zero;
            scrollRt.offsetMax = Vector2.zero;

            Image scrollBg = scrollObj.GetComponent<Image>();
            scrollBg.color = new Color(0f, 0f, 0f, 0.01f);

            GameObject viewportObj = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            viewportObj.transform.SetParent(scrollRt, false);
            RectTransform viewportRt = viewportObj.GetComponent<RectTransform>();
            StretchFull(viewportRt);

            GameObject contentObj = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentObj.transform.SetParent(viewportRt, false);
            RectTransform contentRt = contentObj.GetComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0f, 1f);
            contentRt.anchorMax = new Vector2(1f, 1f);
            contentRt.pivot = new Vector2(0.5f, 1f);
            contentRt.offsetMin = Vector2.zero;
            contentRt.offsetMax = Vector2.zero;

            VerticalLayoutGroup vlg = contentObj.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(4, 10, 4, 12);
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            ContentSizeFitter fitter = contentObj.GetComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            bodyText = CreateText("Body", contentRt, font, "", fontSize, color, TextAlignmentOptions.TopLeft,
                Vector2.zero, Vector2.one);
            bodyText.lineSpacing = lineSpacing;
            bodyText.raycastTarget = false;

            ScrollRect sr = scrollObj.GetComponent<ScrollRect>();
            sr.content = contentRt;
            sr.viewport = viewportRt;
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 35f;

            return sr;
        }

        private static void DisableRaycastRecursive(GameObject root)
        {
            if (root == null) return;
            foreach (Graphic g in root.GetComponentsInChildren<Graphic>(true))
            {
                g.raycastTarget = false;
            }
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

        private static Sprite CreatePlaceholderSprite(string fileName, int width, int height, Color baseColor, Color borderColor)
        {
            string fullPath = $"{PlaceholderArtDir}/{fileName}";
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            int border = 8;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    bool isBorder = x < border || x >= width - border || y < border || y >= height - border;
                    float grad = (float)y / height;
                    Color c = isBorder ? borderColor : Color.Lerp(baseColor * 0.82f, baseColor * 1.12f, grad);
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
            Image img = obj.GetComponent<Image>();
            img.color = color;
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

                // Ghi trực tiếp vào SerializedObject để đảm bảo Scene lưu đúng GUID font tiếng Việt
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
                Debug.LogWarning($"[Step2PrototypeSetupTool] Không tìm thấy field '{fieldName}' trên {target.GetType().Name}");
            }
        }
    }
}
#endif
