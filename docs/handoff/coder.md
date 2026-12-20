# CODER HANDOFF — NGÃ BA HÓA VÀNG

## (1) Đã hoàn thành & các file / Editor tool đã tạo/sửa

Đã hoàn tất trọn vẹn **Bước 1–5** (đã chạy Importer và kiểm thử Đêm 1–5 + 5 Ending): **Bước 1** (Cấu trúc, TMP Font tiếng Việt, Core/Data), **Bước 2** (Vòng lặp lượt khách & `GameplayScene.unity`), **Bước 3** (6 Lá Bùa & Chế tạo bùa giữa hai đêm), **Bước 4** (Importer Markdown → SO cho toàn bộ 5 Đêm / 50 khách / 14 trang Sổ Hóa Vàng / 5 Ending 16 slide CG), và **Bước 5** (`MainMenuScene.unity`, `EndingScene.unity`, Chọn Đêm, Ending Gallery 5/5, Build Settings).

* **Font & Scenes:**
  * 3 TMP Font tiếng Việt (`VietnameseSerif_SDF`, `VietnameseSerifBold_SDF`, `VietnameseUI_SDF`) trong `Assets/_Game/Art/Fonts/`.
  * 3 Scene hoàn chỉnh đã đăng ký trong Build Settings: `MainMenuScene.unity` (0), `GameplayScene.unity` (1), `EndingScene.unity` (2).
* **Tài nguyên ScriptableObject đã nạp & đồng bộ trong `Assets/_Game/ScriptableObjects/`:**
  * **5 `NightConfigSO`** (`NightConfig_01..05`), **50 `CustomerDataSO`** (`N1_01..N5_10`; đã xóa sạch 3 file prototype thừa `N1_02_ChuBay`, `N1_03_CoMay`, `N1_04_GaAoToi`), **14 `LedgerEntrySO`** (`Ledger_01..06`, `Ledger_08..15`), **6 `TalismanDataSO`**, **5 `OfferingDataSO`**, **5 `EndingDataSO`** (`Ending_01..05`, tổng **16 slide CG**) — tất cả đã gắn đầy đủ vào `GameDatabase.asset`.
* **Tầng Data (`Assets/_Game/Scripts/Data/` – 11 file):** `GameEnums.cs`, `DialogueLineData.cs`, `HiddenClueData.cs`, `OfferingDataSO.cs`, `TalismanDataSO.cs`, `LedgerEntrySO.cs` *(có `epKhaiBonusContent`)*, `CustomerDataSO.cs` *(có `outcomeUnexposedSpecialDialogues`, `requiresExposeToLiberate`)*, `NightConfigSO.cs` *(có `craftedBoatIntroDialogues`, `scapegoatRitualIntroDialogues`)*, `EndingDataSO.cs`, `EndingSlideData.cs`, `GameDatabaseSO.cs`.
* **Tầng Core (`Assets/_Game/Scripts/Core/` – 7 file):** `GameEvents.cs`, `RunSaveData.cs`, `MetaSaveData.cs`, `SaveSystem.cs`, `StoryFlagManager.cs` *(mặc định `totalFerrySpirits = 4`)*, `AudioManager.cs`, `GameManager.cs` *(có `PreviewEndingFromGallery` xem lại Ending không mất save Continue)*.
* **Tầng Gameplay (`Assets/_Game/Scripts/Gameplay/` – 3 file):** `EncounterController.cs`, `NightFlowController.cs`, `TalismanController.cs`.
* **Tầng UI (`Assets/_Game/Scripts/UI/` – 13 file):** `DialogueUI.cs`, `HUDController.cs`, `LedgerUI.cs`, `CustomerStageUI.cs`, `DecisionPanelUI.cs`, `NightSummaryUI.cs`, `TalismanTrayUI.cs`, `InterNightShopUI.cs`, `ConfirmDialogUI.cs`, `MainMenuController.cs`, `NightSelectUI.cs`, `EndingGalleryUI.cs`, `EndingSceneController.cs`.
* **Editor Tools (`Assets/_Game/Scripts/Editor/` – 6 file):**
  1. `VietnameseFontSetupTool.cs` — menu `NgaBaHoaVang/1. Tao TMP Font Tieng Viet`.
  2. `Step2PrototypeSetupTool.cs` — menu `NgaBaHoaVang/2. Dung Prototype Dem 1 & GameplayScene` và `3. Cap nhat Buoc 3 (Khay Bua & Cua Hang)` (dựng `GameplayScene.unity`, 6 `TalismanDataSO`, 5 `OfferingDataSO`, `Ledger_01..05`).
  3. `Step4StoryImportTool.cs` — menu `NgaBaHoaVang/4. Nap Kich Ban Dem 1-5 & 5 Ending (SO tu docs/story)` (parse trực tiếp `docs/story/Night1..5_Customers.md` và `Endings.md` → cập nhật đè tại chỗ toàn bộ 50 `CustomerDataSO`, 14 `LedgerEntrySO`, 5 `NightConfigSO` kèm dẫn chuyện theo cờ Đêm 5, 5 `EndingDataSO` 16 slide CG và đồng bộ vào `GameDatabase.asset`).
  4. `Step5MenuAndEndingSetupTool.cs` — menu `NgaBaHoaVang/5. Dung MainMenuScene & EndingScene (Buoc 5)` (sinh placeholder CG, dựng `MainMenuScene.unity` & `EndingScene.unity`, đăng ký cả 3 scene vào Build Settings).
  5. `ArtAutoBindTool.cs` — menu chính **`NgaBaHoaVang/6. Import & Auto-Bind Art 2D`** (và 2 menu phụ dưới `Tools/Ngã Ba Hóa Vàng/`): cấu hình batch `TextureImporter` (`2048`/`1024` + pivot Bottom Center cho `Char_*`/`512` + 3 texture shader `FX_*` Default), bind đủ 50 `CustomerDataSO` chuẩn 1-1 độc bản + 6 `Shadow_*` + 6 `TalismanDataSO` + 5 `OfferingDataSO` + 5 `EndingDataSO` (16 CG + 5 Thumb) + minh họa `Ledger_10`/`Ledger_12`, đồng thời sắp xếp đúng thứ tự Layer & tọa độ cho `GameplayScene` (`InnerWall` → `WindowNightSky` → `WallShadowMask` [`RectMask2D` trong lòng cửa sổ `X:0.345..0.654, Y:0.442..0.794`] + `WallShadow` sau lưng bên phải nhân vật → `CustomerRoot` che phần lớn thân bóng → `WoodenWindowFrame` → `CounterDesk` `X:-0.035..1.035, Y:0..1` → `OilLamp` `Y:0.305..0.505` + `HoThanUnderDesk` + `CounterItemSlot` `preserveAspect=false` căn giữa chữ + `FerryBoatSlot` `Y:0.275..0.415` kèm 4 `SpiritOrb` khớp thân/mui đò → `DecisionPanel_Right` đáy `Y=0.41`, ẩn `HoThanBadge` & `HoThanStatusText`, `UI_Icon_Candle_Lit/Out`, căn `SoHoaVangBook` `BookHeader` + `LeftPage`/`RightPage` lọt đúng viền đỏ `UI_Ledger_BookSpread` → `PaperGrainOverlay` dùng shader Multiply `UI_PaperGrainMultiply.shader`) và `MainMenuScene` (`BG_MainMenu` + `InnerFrame` trong suốt + `UI_Menu_TitleLogo` + tắt `PaperGrainOverlay`).
  6. `AudioAutoBindTool.cs` — menu `Tools/Ngã Ba Hóa Vàng/Auto-Bind Audio Assets` (cấu hình AudioImporter cho `BGM/` Streaming, `Ambience/` CompressedInMemory, `SFX/` DecompressOnLoad PCM + bind vào 5 `NightConfigSO`, 5 `EndingDataSO`, `AudioManager.sfxLibrary` 16 key và `MainMenuController.mainMenuBgm`).

---

## (2) Quyết định kỹ thuật, logic gameplay, SO & nhánh đặc biệt đã chốt

* **Môi trường & Quy tắc chung:** Unity `2022.3.16f1` (URP 2D + TMP); toàn bộ code/asset đặt trong `Assets/_Game/`; 1 class/file trùng tên; không hardcode thoại/thông số khách; luôn nạp lại `TMP_FontAsset` sau `NewScene` và ghi `m_fontAsset`/`m_sharedMaterial` qua `SerializedObject`.
* **6 Lá Bùa (`TalismanType`) & Cân bằng kinh tế (đã chỉnh theo QA Report):**
  * Giá Hương Hỏa chế tạo: `SoiBong` = **20**, `KinhChieu` = **35**, `TroGao` = **40** *(phạt rắc nhầm `-15 HH`)*, `EpKhai` = **60**, `TinhQuan` = **65**, `HoThan` = **80**.
  * **Mô tả `Bùa Ép Khai`:** Chỉ ghi `"Mở khóa Đêm 1."` (không nhắc giữ lá cho Đêm 4 để người chơi tự khám phá).
  * **Chế tạo bùa giữa hai đêm (`InterNightShopUI.cs`):** Không dùng chữ `"Cửa hàng Hương Hỏa"`, bỏ mô tả phụ và bỏ lặp Dương Khí trong panel, nút dùng nhãn `"Chế tạo (XX HH)"`. Số lượt chế tạo mỗi đêm theo chốt QA `5A`: `KinhChieu` (**`1–3`**), `SoiBong`/`TroGao`/`EpKhai` (**`1–2`**), `TinhQuan` (**`1`** nếu `DuongKhi <= 2`, ngược lại `0–1`), `HoThan` (**`1`** nếu `HasDiaryPage` và chưa có/chưa dán, ngược lại `0–1`); kết quả roll được lưu trong `RunSave.json` theo đêm để chống thoát ra Menu roll lại. Có thanh đốt `TinhQuan` hồi `+1 Dương Khí` (tự khóa khi Dương Khí đầy `4/4`).
  * **Điều kiện mở khóa `Bùa Hộ Thân` (`HoThan`):** **CHỈ mở khóa** (trên cả khay bùa lẫn giao diện chế tạo) khi `StoryFlagManager.HasDiaryPage == true` (vạch trần & xử lý đúng Khách Đặc Biệt Đêm 3 `n3_08`).
* **Quy tắc thưởng / phạt & HUD:**
  * Mỗi đêm 10 khách; **không** hiện bộ đếm khách còn lại trên HUD; bấm vào chân dung khách trong pha `InspectAndDecide` để xem lại toàn bộ thoại đã nghe.
  * **Trấn yểm đúng (`Exorcise`)** ác linh thưởng thêm **`+10 Hương Hỏa`** so với Từ chối (`Refuse`), cộng dồn với `noTalismanBonus` nếu không dùng bùa.
  * `PickOutcomeDialoguesForAction` ưu tiên đúng nhánh `outcomeRefuseDialogues` / `outcomeExorciseDialogues` cho cả nhánh Đúng lẫn Sai.
* **Sổ Hóa Vàng (`LedgerEntrySO` & `LedgerUI`):**
  * Đã gỡ hoàn toàn `Ledger_07_DayNeoBiCat` khỏi cả kịch bản, asset lẫn code importer.
  * Đã đồng bộ **ngôi thứ nhất (`tôi`)** xuyên suốt toàn bộ Sổ Hóa Vàng (kể cả `Ledger_05_LoiDonBenCu.asset` & `Step2PrototypeSetupTool.cs`), chỉ giữ `"An"` khi là lời người khác gọi (như `Ledger_04` lời ông nội).
  * Hỗ trợ nội dung phụ theo điều kiện Ép Khai (`LedgerEntrySO.epKhaiBonusContent` → lưu thêm khóa `{entryId}_epkhai` trong `StoryFlagManager`, áp dụng cho `Ledger_08_KyUcDemBao` Đêm 2 và `Ledger_11_LoiCanhBaoDemApRam` Đêm 4).
* **Nhánh đặc biệt Đêm 3 – Đêm 5 & 5 Ending:**
  * **Đêm 3 (`isNight3SpecialGuest` – `n3_08`):** Chỉ mở `HasDiaryPage = true`, `Ledger_10_TrangNhatKyOngNoi` và thưởng `+1 HoThan` khi `IsExposed == true` (bằng `EpKhai` hoặc `TroGao`); dùng `Kính Chiếu` không đổi sang `revealedSprite` và kèm gợi ý vàng nhắc dùng `Ép Khai`/`Tro Gạo`; nếu đuổi/trấn yểm khi chưa vạch trần thì phát `outcomeUnexposedSpecialDialogues`.
  * **Đêm 4 (`isNight4Culprit` – `n4_10` Ông Ba Hào):** `Chiếc Đò Giấy Không Người` (`isUnmannedBoat`) ẩn ở mọi lượt khách thường; **chỉ** hiện trong `DecisionPanelUI` (nút Đồng ý làm lễ + bảng chọn món lễ, không ghi `(CẤM GIAO)`) khi gặp thủ phạm lúc `!IsExposed`. Dùng `Kính Chiếu` không đổi sprite nguyên hình và kèm gợi ý vàng nhắc dùng `Ép Khai`. Ngay khi dùng `EpKhai`: đặt `IsExposed = true`, `HasEvidence = true`, mở khóa luôn `Ledger_12_ChungCuVaCongThuc`, đóng bảng chọn lễ và ẩn hoàn toàn nút Đồng ý + Giao Món Lễ. Khi chọn `AcceptScapegoatRitual`: trì hoãn ẩn chiếc đò trên góc bàn tới đúng câu dẫn `n4_c10_scape_03`, sau đó giữ góc bàn trống (`"Góc bàn trống (Đã giao Đò)"`) suốt Đêm 5. Từ chối khi `!IsExposed` phát `outcomeUnexposedSpecialDialogues` và không trừ oan Dương Khí.
  * **Đêm 5 (`isNight5FerrySpirit` – 4 Oán linh: `n5_02`, `n5_05`, `n5_08`, `n5_10`):** Đầu Đêm 5 tự đếm `TotalFerrySpirits = 4`, phát `nightIntroDialogues` + đoạn dẫn theo cờ (`CanCraftLiberationBoat()` — tự bỏ cụm `"trang nhật ký ông nội, "` nếu `!HasDiaryPage` theo chốt `1A`, hoặc `DidScapegoatRitual`). Sau khi hết thoại đầu đêm (nếu đủ điều kiện), mới bật `HasCraftedOffering = true`, phát `liberate_chime`, lưu Checkpoint và mở Popup công bố chế tạo thành công trước khi đón Khách #1. Cả 4 Oán linh Bến Cũ dùng bóng **`ShadowType.FaintSpirit`** (`Shadow_Faint_Spirit.png`, `Step4StoryImportTool` tự đồng bộ `shadowSprite` khi `shadowType` thay đổi để không lệch sang bóng méo mó). `gentleDeparture` miễn `-1 Dương Khí` khi `Refuse` Oán linh lúc `!HasCraftedOffering || !IsExposed` (chốt `4A`). `CustomerStageUI` chỉ hiện nhãn **`Đò Siêu Thoát`** kèm 4 đốm sáng mở rộng tự động.
  * **QA Polish Đợt 1 & Đợt 2 (Mục 5 & 6 `QA_Report.md`):** Gom ghi `MetaSave.json` qua `FlushMetaIfDirty()`, chống null-crash JSON, bảo vệ Checkpoint Đêm 5 nhánh tốt khỏi bị ghi đè khi chơi lại nhánh Lễ Thế Mạng, lưu Checkpoint ngay đầu Đêm 5 (`hasCraftedOffering = false`) để không mất tiến độ Cửa hàng 4→5 khi thoát giữa thoại đầu Đêm 5 (`R2-H1`), áp lại sàn bảo hiểm `TinhQuan`/`HoThan` khi nạp cache Shop (`R2-M3`), chặn `Space/Enter` tua thoại xuyên qua `LedgerUI`/`ConfirmDialogUI`/`InspectPopup` (`R2-M2`), tách `InspectPopupOverlay` lên `GameplayCanvas` kèm ảnh `Item_Story_LiberationRecipe` cho Popup chế tạo Đò Đêm 5 & thêm `DetailIllustration` trên `LedgerUI/RightPage` cho `Ledger_10`/`Ledger_12` (`R2-H2`), chuẩn hóa Sibling Order `GameplayCanvas` (`R2-H3`), chỉ giữ 1 lớp `PaperGrainVignetteOverlay`, chuyển `OilLampFlicker2D` chạy trực tiếp trên `OilLampGlow_UI` (tắt `_Lighting2D` thừa, nối `TriggerFlare()` khi dùng Bùa Soi Bóng), hợp nhất 3 texture `FX_*` về `Art/Materials/` (`R2-M1`), gỡ sạch placeholder `PH_CounterItem.png` & xóa `GeneratedPlaceholders/` + `Tal_05_HoThan_UnderDesk.png` (`R2-M4`/`R2-L4`), hạ `GameSubtitle` MainMenu `Y:0.64..0.71` (`R2-L1`) và thêm `IconImage` `Tal_01..06` cho `InterNightShopUI` (`R2-L2`). *(Giữ nguyên `ProjectSettings.asset` theo yêu cầu người dùng).*
  * **5 Ending (`StoryFlagManager.EvaluateEnding` & `docs/story/Endings.md`):** `DoKhongNguoi` (`DuongKhi <= 0`), `KeTheMang` (`DidScapegoatRitual`), `VongLapChuaTron` (sống sót Đ5, không Đò Siêu Thoát), `CongLyChuaDu` (`HasEvidence && HasCraftedOffering && Liberated < 4`), `ChuyenDoBinhYen` (`HasEvidence && HasCraftedOffering && Liberated >= 4` — **4 slide CG**; Ending 1–4 gồm 3 slide CG). Toàn bộ `narrationText` và `unlockedSummary` đã thống nhất **ngôi thứ nhất (`tôi`)**.
  * **MainMenu & Night Select:** Nút chọn từng đêm dùng chữ `"Chơi"`; Chọn Đêm mở sau khi đạt ít nhất 1 Ending (`SaveSystem.IsNightSelectUnlocked()`).
* **Quy ước định dạng `Step4StoryImportTool.cs` đối với `docs/story/*.md`:**
  * **Highlight thoại:** Gỡ toàn bộ thẻ `<color>`/`<b>` thừa và **chỉ in đậm vàng** (`<color=#E8C56E><b>...</b></color>`) 4 món lễ mua bán, cộng ngoại lệ `Chiếc Đò Giấy Không Người` duy nhất trên lời thoại Thủ phạm Đêm 4 (`isNight4Culprit`).
  * **Tên nhân vật giả dạng:** Tự xóa chú thích `*(Ác linh giả dạng)*`, `*(Khách Đặc Biệt)*` và dấu ngoặc kép `"` ở `displayName`/`speakerName`.
  * **Cấu trúc Markdown:** Dò theo từ khóa `nightIntroDialogues`, `LedgerEntrySO`, 2 dòng blockquote đầu Đêm 5 (`HasCraftedOffering == true` / `DidScapegoatRitual == true`), mẫu `*(Nếu đã dùng Bùa Ép Khai ..., biết thêm <chi tiết>).*` cho `epKhaiBonusContent`, và cấu trúc `## ENDING X — ...` trong `Endings.md`.

---

## (3) Tồn đọng & Lưu ý vận hành cho phiên sau

* **Không còn lỗi tồn đọng ở Bước 1–5:** Toàn bộ logic 5 Đêm, 50 khách, 14 trang Sổ Hóa Vàng và 5 Ending (16 slide CG) đã nạp và chạy ổn định.
* **2 lưu ý vận hành quan trọng:**
  1. Nếu chạy lại menu `2.`/`3.` (`Step2PrototypeSetupTool`), `4.` (`Step4StoryImportTool`) hoặc `5.` (`Step5MenuAndEndingSetupTool`), chỉ cần bấm lại 1 nút **`NgaBaHoaVang -> 6. Import & Auto-Bind Art 2D`** để khôi phục sạch 100% Art 2D, Layer và `PaperGrainOverlay` trên cả SO lẫn Scene.
  2. **Bảo toàn Art & Audio khi re-import:** `Step4StoryImportTool` chỉ ghi đè sprite khách nếu đang là placeholder trong `Assets/_Game/Art/UI/GeneratedPlaceholders/` (art thật được giữ nguyên), và luôn giữ nguyên `cgSprite`, `galleryThumbnail`, `endingBgm` của 5 `EndingDataSO`.
* **Các giai đoạn còn lại trong lộ trình:**
  * **Bước 6:** Tích hợp Art 2D đồng nhất 4 tông màu GDD (chân dung gốc/vạch trần, bóng, vật phẩm quầy, background quầy hàng, icon bùa, 16 khung CG Ending theo Art Brief trong `docs/story/Endings.md`).
  * **Bước 7:** Hiệu ứng hình ảnh URP 2D Lights (đèn dầu rung theo thời gian thực), Shader Graph 2D (đốt cháy lá bùa Dissolve, soi Kính Chiếu Mask reveal), Paper Grain Overlay & thời tiết mưa/sương theo `rainIntensity`.
  * **Bước 8:** Hệ thống âm thanh BGM, Ambience mưa/sông và bộ SFX (`wood_knock`, `talisman_use`, `talisman_burn`, `rice_scatter`, `liberate_chime`, `ui_click`, lật sổ...).
  * **Bước 9–10:** Playtest cân bằng & polish cuối, đóng gói bản Build Windows hoàn chỉnh.

---

## (4) Bước tiếp theo cần làm ngay

1. Chuyển sang **Bước 6 (Tích hợp Art 2D & 16 CG Ending):** Khi có bộ asset Art 2D (đặt trong `Assets/_Game/Art/`), có thể viết thêm Editor tool tự động gắn sprite vào 50 `CustomerDataSO`, 6 `TalismanDataSO`, 5 `OfferingDataSO` và 16 slide của 5 `EndingDataSO` theo quy ước tên file.
2. Song song hoặc kế tiếp triển khai **Bước 7 (URP 2D Lights, Shader cháy bùa / Kính Chiếu, Paper Grain)** và **Bước 8 (Audio BGM/Ambience/SFX)** trực tiếp trên `GameplayScene` / `MainMenuScene` / `EndingScene`.
