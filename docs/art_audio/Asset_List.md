# ASSET LIST — NGÃ BA HÓA VÀNG (ART & AUDIO)

> **Mục đích:** Danh mục sản xuất thực chiến cho Bước 6 (Art 2D), Bước 7 (Shader/VFX) và Bước 8 (BGM/Ambience/SFX) ngay sau khi hoàn tất Bước 4–5.  
> **Đối chiếu kỹ thuật:** Khớp 100% cấu trúc thư mục `UnityProject/Assets/_Game/`, các `ScriptableObject` và khóa âm thanh trong `AudioManager.cs`.  
> **Độ ưu tiên:** **P0** (Bắt buộc để chơi đủ vòng lặp & 5 Ending) · **P1** (Hoàn thiện thẩm mỹ & UX) · **P2** (Polish tăng cảm xúc).

---

## 1. BẢN ĐỒ THƯ MỤC ĐÍCH (UNITY)

| Loại Asset | Thư mục đích trong `UnityProject/Assets/_Game/` | Quy ước tiền tố file |
| :--- | :--- | :--- |
| Nền quầy hàng, Menu | `Art/Backgrounds/` | `BG_` |
| Thành phần UI, HUD, Sổ, Khay | `Art/UI/` | `UI_` |
| 6 Lá Bùa | `Art/Talismans/` | `Tal_` |
| Món lễ, Chiếc Đò Giấy, Vật phẩm bàn, Vật chứng | `Art/Items/` | `Item_`, `Boat_` |
| Chân dung khách & Bóng trên vách | `Art/Characters/` | `Char_`, `Shadow_` |
| 5 CG Ending & Gallery Thumbnails | `Art/CG_Endings/` | `CG_E1_` .. `CG_E5_` |
| Texture Shader / Particle VFX | `Art/Materials/` | `FX_` |
| Nhạc nền / Môi trường / Hiệu ứng | `Audio/BGM/`, `Audio/Ambience/`, `Audio/SFX/` | `BGM_`, `AMB_`, `SFX_` |

---

## 2. UI QUẦY HÀNG, CÁC MÀN HÌNH & HIỆU ỨNG 2D

### 2.1. Lớp nền Quầy Hàng & Main Menu (`Art/Backgrounds/`)

| # | Tên file | Kích thước | Ưu tiên | Vai trò / Gắn vào thành phần Unity |
| :-: | :--- | :---: | :-: | :--- |
| 1 | `BG_Shop_NightSky.png` | `1920x1080` | **P0** | Cảnh bến sông đêm sương mù nhìn qua ô cửa (`WindowNightSky`). Đổi tint theo 5 đêm. |
| 2 | `BG_Shop_InnerWall.png` | `1920x1080` | **P0** | Vách tường gỗ/vôi cũ trong tiệm, chừa mảng phẳng bên phải ô cửa để đổ `WallShadow`. |
| 3 | `BG_Shop_WindowFrame.png` | `1920x1080` | **P0** | Khung cửa gỗ có cánh mở + dây giấy vàng mã treo góc (PNG alpha đục rỗng ô cửa). |
| 4 | `BG_Shop_CounterDesk.png` | `1920x1080` | **P0** | Mặt bàn quầy gỗ cổ (`Y: 0..0.36`, PNG alpha bờ mép trên) để đặt vật phẩm & Đò Giấy. |
| 5 | `BG_Shop_OilLamp.png` | `256x384` | **P1** | Cây đèn dầu đặt góc trái bàn — tâm điểm cho `URP 2D Point Light` rung nhẹ. |
| 6 | `BG_MainMenu.png` | `1920x1080` | **P0** | Toàn cảnh mặt tiền Tiệm Vàng Mã Ngã Ba sát bến sông đêm sương mù (`MainMenuScene`). |

### 2.2. Giao diện HUD, Hộp thoại, Sổ Hóa Vàng, Khay Bùa & Menu (`Art/UI/`)

| # | Tên file | Kích thước | Ưu tiên | Vai trò / Script sử dụng |
| :-: | :--- | :---: | :-: | :--- |
| 1 | `UI_HUD_TopBar.png` | `512x128` *(9-slice)* | **P0** | Thanh trạng thái trên cùng (`HUDController`). |
| 2 | `UI_Icon_Candle_Lit.png` | `96x144` | **P0** | 1 điểm Dương Khí còn sáng (`HUDController.candleIcons`). |
| 3 | `UI_Icon_Candle_Out.png` | `96x144` | **P0** | 1 điểm Dương Khí đã tắt (bấc khói mảnh). |
| 4 | `UI_Icon_HuongHoa.png` | `128x128` | **P0** | Biểu tượng nén nhang/tiền Hương Hỏa trên HUD & Shop. |
| 5 | `UI_Badge_HoThan.png` | `128x128` | **P0** | Ấn triện báo Bùa Hộ Thân đang kích hoạt (`hoThanBadgeObject`). |
| 6 | `UI_Icon_LedgerBtn.png` | `128x128` | **P1** | Icon cuốn Sổ Hóa Vàng trên nút mở sổ (`openLedgerButton`). |
| 7 | `UI_Dot_Unread.png` | `64x64` | **P1** | Chấm mực đỏ son báo trang mới chưa đọc (`ledgerUnreadDot`). |
| 8 | `UI_Dialogue_Box.png` | `512x256` *(9-slice)* | **P0** | Khung hộp thoại cạnh dưới (`DialogueUI`, nền đen mực viền gỗ/vàng mảnh). |
| 9 | `UI_Dialogue_SpeakerTag.png` | `256x96` *(9-slice)* | **P0** | Nhãn tên người nói đỏ son (`speakerBadgeObject`). |
| 10 | `UI_Panel_DarkWood.png` | `512x512` *(9-slice)* | **P0** | Khung gỗ tối dùng chung cho `DecisionPanelUI`, `InspectPopup`, `NightSummaryUI`, `OfferingPickerPopup`, `InterNightShopUI`. |
| 11 | `UI_Btn_Standard.png` | `256x96` *(9-slice)* | **P0** | Nút chuẩn (Giao lễ / Từ chối / Menu / Đóng). |
| 12 | `UI_Btn_Vermilion.png` | `256x96` *(9-slice)* | **P0** | Nút nhấn đỏ son (Trấn yểm / Xác nhận nguy hiểm). |
| 13 | `UI_Btn_Gold.png` | `256x96` *(9-slice)* | **P1** | Nút vàng ấm cho hành động **Mời Lên Đò Siêu Thoát** (Đêm 5). |
| 14 | `UI_Toast_Banner.png` | `512x96` *(9-slice)* | **P1** | Thanh thông báo ngắn dưới TopHUD (`toastPanel`, `shadowNoteBanner`). |
| 15 | `UI_Tray_WoodBox.png` | `512x512` *(9-slice)* | **P0** | Khung hộp bùa gỗ bên trái (`TalismanTray_Left`). |
| 16 | `UI_Talisman_Slot.png` | `256x256` *(9-slice)* | **P0** | Ô chứa từng lá bùa + viền highlight khi chọn/hover. |
| 17 | `UI_Talisman_Lock.png` | `128x128` | **P1** | Biểu tượng dây niêm phong/ổ khóa cho bùa chưa mở theo đêm. |
| 18 | `UI_Ledger_BookSpread.png` | `1920x1080` *(hoặc `1536x864`)* | **P0** | Cuốn Sổ Hóa Vàng mở đôi 2 trang giấy dó cũ (`LedgerUI.SoHoaVangBook`). |
| 19 | `UI_Ledger_Tab.png` | `256x96` *(9-slice)* | **P1** | Thẻ giấy đánh dấu 3 tab Sổ Hóa Vàng (`Phong tục`, `Âm Dương`, `Ghi chép`). |
| 20 | `UI_Menu_TitleLogo.png` | `1024x384` | **P0** | Logo thư pháp mực tàu **"NGÃ BA HÓA VÀNG"** kèm ấn triện vuông đỏ son. |
| 21 | `UI_Gallery_LockedCard.png` | `640x360` | **P1** | Khung giấy dó bị phủ mực đen cho Ending chưa mở trong Ending Gallery 5/5. |

### 2.3. 4 Món Lễ Vàng Mã & 3 Vật Chứng Cốt Truyện (`Art/Items/`)

| # | Tên file | Kích thước | Ưu tiên | ScriptableObject / Thời điểm dùng |
| :-: | :--- | :---: | :-: | :--- |
| 1 | `Item_Offer_TienVang.png` | `256x256` | **P0** | `Offering_01_TienVang.icon` — Xấp tiền vàng mã & bó nhang đèn. |
| 2 | `Item_Offer_QuanAoGiay.png` | `256x256` | **P0** | `Offering_02_QuanAoGiay.icon` — Bộ quần áo giấy (áo binh) gấp ngay ngắn. |
| 3 | `Item_Offer_NguaNhaGiay.png` | `256x256` | **P0** | `Offering_03_NguaNhaGiay.icon` — Ngựa giấy & hình nhân giấy đỏ/vàng. |
| 4 | `Item_Offer_HoaDangTheDo.png` | `256x256` | **P0** | `Offering_04_HoaDangTheDo.icon` — Đèn hoa đăng sen giấy & thẻ đò nhỏ. |
| 5 | `Item_Story_DiaryPage.png` | `512x512` | **P1** | Trang nhật ký bị xé của ông nội (thưởng khách đặc biệt Đêm 3 — Sổ/Popup). |
| 6 | `Item_Story_CrimeEvidence.png` | `512x512` | **P1** | Chứng cứ tội phạm 15 năm trước (thu từ thủ phạm Đêm 4 khi dùng Ép Khai). |
| 7 | `Item_Story_LiberationRecipe.png` | `512x512` | **P1** | Bản vẽ công thức cải biến **Chiếc Đò Siêu Thoát** (Đêm 4 → đầu Đêm 5). |

### 2.4. Texture Shader & VFX 2D (Bước 7 — `Art/Materials/`)

| # | Tên file | Kích thước | Ưu tiên | Mục đích kỹ thuật |
| :-: | :--- | :---: | :-: | :--- |
| 1 | `FX_PaperGrain_Tile.png` | `512x512` | **P0** | Seamless vân giấy dó phủ toàn màn hình (đồng bộ Art AI). |
| 2 | `FX_BurnDissolve_Noise.png` | `512x512` | **P0** | Seamless noise cho Shader Graph đốt cháy 6 lá bùa (`Dissolve`). |
| 3 | `FX_KinhChieu_Mask.png` | `512x512` | **P0** | Mask tròn nét cọ cho hiệu ứng quét soi Bùa Kính Chiếu (`Mask Reveal`). |
| 4 | `FX_RainDrop_Streak.png` | `64x256` | **P1** | Sprite hạt mưa rơi ngoài ô cửa sổ (`ParticleSystem`). |
| 5 | `FX_Fog_Cloud.png` | `512x256` | **P1** | Mảng sương sông trôi chậm ngang bến (`WindowNightSky`). |
| 6 | `FX_TroGao_Particle.png` | `128x128` | **P1** | Hạt gạo trắng & bụi tro vung ngang quầy khi dùng Bùa Tro Gạo. |
| 7 | `FX_IncenseSmoke_Wisp.png` | `256x256` | **P2** | Làn khói hương mỏng cho Bùa Ép Khai & Bùa Tịnh Quán. |

---

## 3. BỘ 6 LÁ BÙA (`Art/Talismans/`)

Khớp chính xác 6 enum `TalismanType` đã chốt trong `GameEnums.cs` & `docs/handoff/coder.md`:

| # | Enum / SO | Tên file | Kích thước | `burnGlowColor` | Họa tiết nhận diện nhanh (Silhouette) | Ưu tiên |
| :-: | :--- | :--- | :---: | :---: | :--- | :-: |
| 1 | `KinhChieu` | `Tal_01_KinhChieu.png` | `256x512` | `#E8C56E` | Lá bùa vàng cũ vẽ **gương tròn bát quái / con mắt soi** nét son, viền nét mực tàu. | **P0** |
| 2 | `SoiBong` | `Tal_02_SoiBong.png` | `256x512` | `#D99B38` | Lá bùa vẽ **ngọn đèn dầu tỏa tia & nửa bóng đen** đối xứng dọc. | **P0** |
| 3 | `EpKhai` | `Tal_03_EpKhai.png` | `256x512` | `#B83227` | *Hương Dẫn Hồn:* Lá bùa **đỏ sẫm hơn**, vẽ nén nhang & vòng khói xoáy trói giữ. | **P0** |
| 4 | `TroGao` | `Tal_04_TroGao.png` | `256x512` | `#C2AD80` | Gói giấy dó buộc chỉ đỏ, hé lộ **hạt gạo trắng & tro xám** bên trong. | **P0** |
| 5 | `HoThan` | `Tal_05_HoThan.png` | `256x512` | `#F2C94C` | Bùa hộ mệnh chữ phù dày kín nét vàng–đỏ, đóng ấn triện vuông giữa lá. | **P0** |
| 5b | *(State)* | `Tal_05_HoThan_UnderDesk.png` | `256x128` | `#F2C94C` | Phiên bản góc lá bùa dán hé dưới mép quầy khi đã kích hoạt phòng thủ. | **P1** |
| 6 | `TinhQuan` | `Tal_06_TinhQuan.png` | `256x512` | `#8FA8A1` | Lá bùa thanh tẩy nền sáng dịu, vẽ **ngọn lửa tĩnh & làn khói xanh rêu nhạt** (chỉ dùng ở Cửa hàng cuối đêm). | **P0** |

---

## 4. CHIẾC ĐÒ GIẤY (`Art/Items/`)

Khớp trực tiếp với `CustomerStageUI.cs` (`ferryBoatImage`, `liberatedSpiritLights`) và `Offering_05_DoKhongNguoi.asset`:

| # | Tên file | Kích thước | Ưu tiên | Trạng thái & Mô tả trực quan |
| :-: | :--- | :---: | :-: | :--- |
| 1 | `Boat_01_Unmanned.png` | `640x360` | **P0** | **Chiếc Đò Giấy Không Người (Đêm 1–4):** Đặt ở góc phải mặt bàn; giấy dó vàng cũ gấp thủ công, khoang đò trống rỗng, mũi đò có 1 chấm ấn đỏ của ông nội, dáng vẻ tĩnh lặng, hơi lạnh. |
| 2 | `Boat_02_Liberation.png` | `640x360` | **P0** | **Chiếc Đò Siêu Thoát (Đêm 5, khi `HasCraftedOffering == true`):** Cùng dáng đò nhưng được gắn thêm **Đèn Hoa Đăng phát sáng vàng ấm** ở mũi đò và **Thẻ Đò giấy đỏ** trên mạn thuyền. |
| 3 | `Boat_03_SpiritLight.png` | `128x128` | **P0** | **Đốm sáng / Hình nhân giấy nhỏ phát sáng ấm (`#E8C56E`):** Bật dần từng điểm trên khoang đò mỗi khi siêu thoát 1 Oán linh Bến Cũ (`liberatedSpiritLights[0..N]`). *(Có thể tạo thêm `Boat_03_SpiritLight_B.png` ở mức P2 cho đa dạng dáng ngồi).* |
| 4 | `Boat_04_Icon_UI.png` | `256x256` | **P0** | Icon vuông gọn của Chiếc Đò cho `Offering_05_DoKhongNguoi.icon` (chỉ dùng cho giao diện sự kiện Đêm 4 & thông báo chế tạo đầu Đêm 5). |

---

## 5. 5 CG ENDING & GALLERY (`Art/CG_Endings/`)

Tổng **12 tranh CG `1920x1080`** (2–3 slide/Ending — gọn, giàu điện ảnh, vừa sức Solo Dev). **5 Thumbnail Gallery (`640x360`)** cắt/resize trực tiếp từ slide đánh dấu **`[Thumb]`** để không tốn công vẽ thêm.

| Ending (`EndingType`) | Slide | Tên file (`1920x1080`) | Mô tả khung hình bám sát GDD | Ưu tiên |
| :--- | :---: | :--- | :--- | :-: |
| **1. Đò Không Người** *(Bad 1 — `DuongKhi <= 0`)* | 1 | `CG_E1_01_MistEngulfs.png` | 4 ngọn nến trên quầy tắt lịm; sương mù xanh rêu dày đặc tràn qua ô cửa cuốn lấy bóng An. | **P0** |
| | 2 | `CG_E1_02_EmptyShopkeeper.png` **`[Thumb]`** | Sáng hôm sau nhìn từ ngoài ngõ: tiệm vẫn mở đèn leo lét, sau ô cửa là bóng chủ tiệm mới bất động, không có bóng đổ. | **P0** |
| **2. Kẻ Thế Mạng** *(Bad 2 — Lễ thế mạng Đêm 4)* | 1 | `CG_E2_01_CursedMark.png` | Cuối Đêm 5, ấn mực đỏ lễ thế mạng bùng sáng lạnh lẽo trên tay An; mặt bàn phủ bùn sông đen. | **P0** |
| | 2 | `CG_E2_02_VengefulSpirits.png` **`[Thumb]`** | Các oán linh Bến Cũ từ sương mù đồng loạt ập vào ô cửa gỗ, ánh đèn dầu vỡ tan trong bóng tối. | **P0** |
| **3. Vòng Lặp Chưa Trọn** *(Normal 1 — Không chế Đò)* | 1 | `CG_E3_01_QuietAlley.png` | Sáng 16/7 yên ắng, ngõ phố sau mưa bình yên trở lại nhưng bến sông phía xa vẫn phủ sương mù xám. | **P0** |
| | 2 | `CG_E3_02_LedgerCountdown.png` **`[Thumb]`** | Cận cảnh cuốn Sổ Hóa Vàng đặt trên quầy trống; dòng chữ mực đỏ tự hiện lại số ngày đếm ngược cho tháng Bảy năm sau. | **P0** |
| **4. Công Lý Chưa Đủ** *(Normal 2 — Siêu thoát thiếu)* | 1 | `CG_E4_01_JusticeServed.png` | Kẻ thủ phạm năm xưa bị công an áp giải rời khỏi ngõ nhỏ dưới trời sáng mờ; xấp chứng cứ Đêm 4 nằm trên bàn. | **P0** |
| | 2 | `CG_E4_02_HalfLitBoat.png` **`[Thumb]`** | Trên quầy là Chiếc Đò Siêu Thoát còn khuyết chỗ trống, bên cạnh trang Sổ Hóa Vàng vẫn hiện dòng đếm ngược. | **P0** |
| | 3 | `CG_E4_03_VowNextYear.png` | An đứng nhìn ra Bến Cũ còn vài đốm sáng mờ xa xăm, tay nắm chặt lá bùa hứa năm sau sẽ đưa hết họ về. | **P1** |
| **5. Chuyến Đò Bình Yên** *(True Ending — 100%)* | 1 | `CG_E5_01_DawnCleared.png` | Oán khí tan sạch trên bến sông; tờ báo/hồ sơ vụ án khép lại cùng ánh nắng sớm đầu tiên rọi vào tiệm. | **P0** |
| | 2 | `CG_E5_02_GrandpaFarewell.png` | Rạng sáng 16/7, bóng ông nội mỉm cười thanh thản từ biệt An nơi đầu ngõ rồi tan nhẹ vào nắng sớm vàng ấm. | **P0** |
| | 3 | `CG_E5_03_PeacefulFerry.png` **`[Thumb]`** | **Cảnh kết biểu tượng:** Chiếc đò gỗ/giấy trôi êm đềm trên dòng sông sáng trong, chở toàn bộ nạn nhân năm xưa (có cả bố mẹ An) đang trò chuyện vui vẻ, bình yên như thuở sinh thời. | **P0** |

---

## 6. KHUNG SẢN XUẤT CHÂN DUNG KHÁCH, BÓNG & VẬT PHẨM (SAU BƯỚC 4)

> Kịch bản chi tiết Đêm 3–5 hoàn thiện ở Bước 4 (tổng 5 đêm × 10 lượt khách). Để Solo Dev làm kịp ở Bước 6 mà vẫn đẹp và rõ manh mối:

- **Chân dung khách (`Art/Characters/`, `720x960`):**
  - Đặt tên chuẩn: `Char_N{1..5}_{01..10}_{TenKhongDau}_Base.png` và `_Revealed.png`.
  - **Tối ưu khối lượng:** Khách cốt truyện (Chú Bảy xuất hiện nhiều đêm, Khách đặc biệt Đêm 3, Kẻ thủ phạm Đêm 4, các Oán linh Bến Cũ Đêm 5) vẽ riêng 100% + có ảnh `Revealed` khác biệt rõ. Khách vãng lai bình thường không có trạng thái biến dạng dùng chung `baseSprite` cho cả 2 slot (chỉ cần tạo `Revealed` cho Ác linh, Kẻ giả dạng, Oán linh và người có vết ẩn cần soi).
- **Bóng trên vách (`Art/Characters/Shadows/`, `520x840`):**
  - Tạo sẵn **1 bộ 6 bóng dùng chung** (P0) cho phần lớn khách: `Shadow_Normal_Male.png`, `Shadow_Normal_Female.png`, `Shadow_Normal_Elder.png`, `Shadow_Faint_Spirit.png`, `Shadow_Distorted_Tall.png`, `Shadow_Distorted_Hunched.png` (riêng Ác linh "không bóng" để `shadowSprite = null` đúng logic `CustomerStageUI.cs`).
- **Vật phẩm đặt quầy (`Art/Items/Counter/`, `512x384`):**
  - Đặt tên: `Item_N{1..5}_{01..10}_{TenVatPham}.png` (và `_Revealed.png` nếu Kính Chiếu làm thay đổi hình dáng vật phẩm, vd: tờ tiền hóa lá bèo mục). Có thể tái dùng các vật phẩm đời thường lặp lại (tiền lẻ ướt mưa, vé đò, gói trà...).

---

## 7. DANH SÁCH ÂM THANH (BGM / AMBIENCE / SFX)

> Khớp trực tiếp kiến trúc 3 kênh của `AudioManager.cs` (`bgmSource`, `ambienceSource`, `sfxSource` + `sfxLibrary`).

### Thông số kỹ thuật xuất file chuẩn Unity
- **BGM & Ambience:** `.ogg` (Vorbis, Quality `70%`), Stereo `44.1 kHz`, **seamless loop**, loudness mục tiêu `-16` đến `-18 LUFS` (nhường chỗ cho SFX và trải nghiệm đọc thoại). Load Type: `Streaming` (BGM) / `Compressed In Memory` (Ambience).
- **SFX:** `.wav` `44.1 kHz 16-bit`, cắt sạch khoảng lặng đầu file (`< 5ms`), peak `-3 dBFS`. Load Type: `Decompress On Load`.

### 7.1. BGM — Nhạc nền (`Audio/BGM/`)

| # | Tên file | Độ dài loop | Dùng tại (`NightConfigSO` / Scene) | Màu sắc âm nhạc & Nhạc cụ | Ưu tiên |
| :-: | :--- | :---: | :--- | :--- | :-: |
| 1 | `BGM_MainMenu.ogg` | `1:30–2:00` | `MainMenuScene` | Tĩnh lặng, huyền bí; tiếng đàn tranh gảy thưa + nền pad trầm ấm. | **P0** |
| 2 | `BGM_Night_Calm.ogg` | `2:00–2:30` | Đêm 1 & Đêm 2 | Nhịp chậm đời thường pha u tịch; đàn nguyệt/đàn bầu nhẹ, không dồn dập. | **P0** |
| 3 | `BGM_Night_Tense.ogg` | `2:00–2:30` | Đêm 3 | Nghi hoặc tăng dần; tiếng mõ/phách gỗ xa xa + âm trầm kéo dài. | **P0** |
| 4 | `BGM_Night_Climax.ogg` | `2:00–2:30` | Đêm 4 & Đêm 5 | Cao trào tâm linh; **đàn bầu & sáo trúc trầm bi ai**, nhịp tim chậm căng thẳng. | **P0** |
| 5 | `BGM_Ending_Dark.ogg` | `1:00–1:30` | Bad Ending 1 & 2 | Lạnh lẽo, rờn rợn, nốt trầm nghẹt (tuyệt đối không tiếng hét chói tai). | **P0** |
| 6 | `BGM_Ending_Bittersweet.ogg` | `1:00–1:30` | Normal Ending 1 & 2 | Man mác, còn dang dở; sáo trúc đơn độc trên hợp âm thứ nhẹ. | **P1** |
| 7 | `BGM_Ending_True.ogg` | `1:30–2:00` | True Ending (*Chuyến Đò Bình Yên*) | Ấm áp, trong trẻo, giải tỏa; đàn tranh + sáo trúc dịu dàng bình minh. | **P0** |

### 7.2. Ambience — Âm thanh môi trường (`Audio/Ambience/`)

| # | Tên file | Độ dài loop | Dùng tại | Nội dung âm thanh | Ưu tiên |
| :-: | :--- | :---: | :--- | :--- | :-: |
| 1 | `AMB_Night_LightRain.ogg` | `1:00` | Đêm 1 | Mưa lất phất mái hiên, côn trùng đêm quê, tiếng nước sông vỗ nhẹ xa xa. | **P0** |
| 2 | `AMB_Night_HeavyRainRiver.ogg` | `1:00` | Đêm 2 & Đêm 3 | Mưa nặng hạt, gió lùa khe cửa gỗ, sóng sông vỗ bờ rõ hơn. | **P0** |
| 3 | `AMB_Night_StormClimax.ogg` | `1:00` | Đêm 4 & Đêm 5 | Mưa gió đêm bão, sấm rền xa, tiếng gỗ cửa kẽo kẹt nhẹ. | **P0** |
| 4 | `AMB_Dawn_PeacefulRiver.ogg` | `1:00` | Normal & True Ending (sáng 16/7) | Nước sông chảy êm, gió sớm mát lành, vài tiếng chim sớm xa xa. | **P1** |

### 7.3. SFX — Hiệu ứng âm thanh (`Audio/SFX/`)

> **Lưu ý:** Cột `Key trong AudioManager` là chuỗi truyền vào `AudioManager.Instance.PlaySfx(key)`. Các dòng có nhãn **`[ĐÃ GỌI TRONG CODE]`** bắt buộc phải đăng ký đúng tên key.

| # | Key trong `AudioManager` | Tên file | Trạng thái code | Mô tả âm thanh & Thời điểm phát | Ưu tiên |
| :-: | :--- | :--- | :---: | :--- | :-: |
| 1 | `wood_knock` | `SFX_WoodKnock.wav` | **`[ĐÃ GỌI TRONG CODE]`** | 2–3 tiếng gõ cửa gỗ trầm khi khách mới tới (`EncounterController`). | **P0** |
| 2 | `ui_click` | `SFX_UiClick.wav` | **`[ĐÃ GỌI TRONG CODE]`** | Tiếng gõ gỗ/giấy dịu tai khi bấm nút, mở popup, qua câu thoại. | **P0** |
| 3 | `page_flip` | `SFX_PageFlip.wav` | **`[ĐÃ GỌI TRONG CODE]`** | Tiếng lật trang giấy dó sột soạt khi mở/chuyển tab Sổ Hóa Vàng (`LedgerUI`). | **P0** |
| 4 | `talisman_burn` | `SFX_TalismanBurn.wav` | **`[ĐÃ GỌI TRONG CODE]`** | Tiếng bùa giấy bốc cháy xèo nhanh (khi dùng bùa & khi Hộ Thân tự cháy). | **P0** |
| 5 | `liberate_chime` | `SFX_LiberateChime.wav` | **`[ĐÃ GỌI TRONG CODE]`** | Tiếng chuông gió / khánh đồng ngân thanh thoát khi siêu thoát 1 Oán linh Đêm 5. | **P0** |
| 6 | `talisman_kinhchieu` | `SFX_Talisman_KinhChieu.wav` | Bước 3 / 8 | Tiếng ngân thủy tinh trầm + luồng gió nhẹ khi quét Kính Chiếu. | **P0** |
| 7 | `talisman_soibong` | `SFX_Talisman_SoiBong.wav` | Bước 3 / 8 | Tiếng bấc đèn dầu bùng sáng phụt nhẹ + âm trầm đổ bóng lên vách. | **P0** |
| 8 | `talisman_epkhai` | `SFX_Talisman_EpKhai.wav` | Bước 3 / 8 | Tiếng châm hương xèo + âm trầm rung nhẹ ép khách khai thật. | **P0** |
| 9 | `talisman_trogao` | `SFX_Talisman_TroGao.wav` | Bước 3 / 8 | Tiếng rắc hạt gạo & tro lạo xạo trên mặt bàn gỗ. | **P0** |
| 10 | `talisman_hothan_set` | `SFX_Talisman_HoThanSet.wav` | Bước 3 / 8 | Tiếng miết giấy bùa dán xuống gầm quầy + ấn gỗ nhẹ. | **P1** |
| 11 | `talisman_tinhquan` | `SFX_Talisman_TinhQuan.wav` | Bước 3 / 8 | Tiếng chuông đồng trầm ấm + hơi khói thanh tẩy hồi +1 Dương Khí. | **P1** |
| 12 | `offer_serve` | `SFX_OfferServe.wav` | Bước 8 | Tiếng sột soạt đặt gói vàng mã lên bàn giao khách. | **P0** |
| 13 | `exorcise_banish` | `SFX_ExorciseBanish.wav` | Bước 8 | Tiếng vỗ ấn lệnh dứt khoát + luồng gió rít ngắn xua ác linh. | **P0** |
| 14 | `duongkhi_loss` | `SFX_DuongKhiLoss.wav` | Bước 8 | Tiếng nến tắt phụt + tiếng gió lạnh lướt qua khi mất -1 Dương Khí. | **P0** |
| 15 | `spirit_scared` | `SFX_SpiritScared.wav` | Bước 8 | Tiếng thở hắt / giật mình lùi bước khi rắc nhầm Tro Gạo lên khách thiện. | **P1** |
| 16 | `clue_unlock` | `SFX_ClueUnlock.wav` | Bước 8 | Tiếng bút lông chấm mực quẹt nhẹ khi ghi thêm trang mới vào Sổ Hóa Vàng. | **P1** |
| 17 | `shop_buy` | `SFX_ShopBuy.wav` | Bước 3 / 8 | Tiếng nén hương / đồng xu chạm nhẹ khi mua bùa ở Cửa hàng cuối đêm. | **P1** |
| 18 | `boat_craft` | `SFX_BoatCraft.wav` | Bước 4 / 8 | Tiếng gấp giấy + tiếng khánh ấm khi hoàn thành **Chiếc Đò Siêu Thoát** đầu Đêm 5. | **P1** |
| 19 | `customer_leave` | `SFX_CustomerLeave.wav` | Bước 8 | Tiếng bước chân gỗ/đất ẩm rời khỏi cửa tiệm. | **P2** |
| 20 | `dialogue_blip` | `SFX_DialogueBlip.wav` | Bước 8 | Tiếng gõ bút mực cực nhỏ khi chữ thoại chạy *(tùy chọn, bật âm lượng 0.25)*. | **P2** |

---

## 8. THỨ TỰ SẢN XUẤT NHANH NGAY SAU BƯỚC 4–5

1. **Đợt 1 (Khung xương — Bước 6A):** 4 lớp nền quầy hàng (`BG_Shop_*`), `UI_Dialogue_Box`, `UI_Panel_DarkWood`, `UI_Ledger_BookSpread`, nến Dương Khí, **6 Lá Bùa**, **4 Món lễ**, **Chiếc Đò Giấy (Không Người + Siêu Thoát + Đốm sáng)**. → *Thay sạch placeholder trong `GameplayScene`.*
2. **Đợt 2 (Nội dung 5 Đêm & 5 Ending — Bước 6B):** Chân dung & vật phẩm khách theo bảng tổng hợp từ Bước 4 + bộ 6 bóng dùng chung + **12 CG Ending** (`MainMenu` & `EndingScene`).
3. **Đợt 3 (Shader, Lighting & Audio — Bước 7–8):** 3 texture shader P0 (`PaperGrain`, `BurnDissolve`, `KinhChieuMask`) + URP 2D Lights → nạp 7 BGM, 4 Ambience, 14 SFX P0 vào `AudioManager` và `NightConfigSO`.
