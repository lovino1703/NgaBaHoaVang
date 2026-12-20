# ASSET LIST — NGÃ BA HÓA VÀNG (ART & AUDIO)

> **Mục đích:** Danh mục sản xuất thực chiến cho Bước 6 (Art 2D), Bước 7 (Shader/VFX) và Bước 8 (BGM/Ambience/SFX).  
> **Cập nhật quan trọng (Chính sách 1 Khách = 1 Bộ Ảnh Độc Bản):** Đã **gỡ bỏ hoàn toàn cơ chế dùng chung `Char_Evil_*` và `Char_Arch_*`** để chống meta-gaming nhớ mặt Ác linh và bảo đảm hình ảnh khớp 100% lời thoại từng khách. Giữ nguyên toàn bộ ảnh **Đợt 1**, **Đợt 2A** và **Đợt 2B** đã tạo; tách riêng 1-1 toàn bộ 37 khách lẻ còn lại theo `customerId` (`Đợt 3`, `Đợt 4`, `Đợt 5`).  
> **Độ ưu tiên:** **P0** (Bắt buộc để chơi đủ vòng lặp & 5 Ending) · **P1** (Hoàn thiện thẩm mỹ & UX) · **P2** (Polish tăng cảm xúc).

---

## 1. BẢN ĐỒ THƯ MỤC ĐÍCH (UNITY)

| Loại Asset | Thư mục đích trong `UnityProject/Assets/_Game/` | Quy ước tiền tố file |
| :--- | :--- | :--- |
| Nền quầy hàng, Menu | `Art/Backgrounds/` | `BG_` |
| Thành phần UI, HUD, Sổ, Khay | `Art/UI/` | `UI_` |
| 6 Lá Bùa | `Art/Talismans/` | `Tal_` |
| Món lễ, Chiếc Đò Giấy, Vật phẩm bàn, Vật chứng | `Art/Items/` | `Item_`, `Boat_` |
| Chân dung khách (1-1 theo `customerId`) & Bóng vách | `Art/Characters/` | `Char_`, `Shadow_` |
| 16 CG Ending & Gallery Thumbnails | `Art/CG_Endings/` | `CG_End01_` .. `CG_End05_` |
| Texture Shader / Particle VFX | `Art/Materials/` | `FX_` |
| Nhạc nền / Môi trường / Hiệu ứng | `Audio/BGM/`, `Audio/Ambience/`, `Audio/SFX/` | `BGM_`, `AMB_`, `SFX_` |

---

## 2. UI QUẦY HÀNG, CÁC MÀN HÌNH & HIỆU ỨNG 2D *(Đợt 1 — Giữ nguyên)*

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
| 4 | `UI_Icon_HuongHoa.png` | `128x128` | **P0** | Biểu tượng nén nhang/tiền Hương Hỏa trên HUD & màn Chế tạo bùa. |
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
| 6 | `Item_Story_CrimeEvidence.png` | `512x512` | **P1** | Chứng cứ tội phạm 15 năm trước (dao bấm khắc "Hào" + mặt dây chuyền mẹ Đêm 4). |
| 7 | `Item_Story_LiberationRecipe.png` | `512x512` | **P1** | Tờ giấy chép dở công thức cải biến **Chiếc Đò Siêu Thoát** (Đêm 4 → đầu Đêm 5). |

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

## 3. BỘ 6 LÁ BÙA (`Art/Talismans/`) *(Đợt 1 — Giữ nguyên)*

Khớp chính xác 6 enum `TalismanType` đã chốt trong `GameEnums.cs`:

| # | Enum / SO | Tên file | Kích thước | `burnGlowColor` | Họa tiết nhận diện nhanh (Silhouette) | Ưu tiên |
| :-: | :--- | :--- | :---: | :---: | :--- | :-: |
| 1 | `KinhChieu` | `Tal_01_KinhChieu.png` | `256x512` | `#E8C56E` | Lá bùa vàng cũ vẽ **gương tròn bát quái / con mắt soi** nét son, viền nét mực tàu. | **P0** |
| 2 | `SoiBong` | `Tal_02_SoiBong.png` | `256x512` | `#D99B38` | Lá bùa vẽ **ngọn đèn dầu tỏa tia & nửa bóng đen** đối xứng dọc. | **P0** |
| 3 | `EpKhai` | `Tal_03_EpKhai.png` | `256x512` | `#B83227` | *Hương Dẫn Hồn:* Lá bùa **đỏ sẫm hơn**, vẽ nén nhang & vòng khói xoáy trói giữ. | **P0** |
| 4 | `TroGao` | `Tal_04_TroGao.png` | `256x512` | `#C2AD80` | Gói giấy dó buộc chỉ đỏ, hé lộ **hạt gạo trắng & tro xám** bên trong. | **P0** |
| 5 | `HoThan` | `Tal_05_HoThan.png` | `256x512` | `#F2C94C` | Bùa hộ mệnh chữ phù dày kín nét vàng–đỏ, đóng ấn triện vuông giữa lá. | **P0** |
| 5b | *(State)* | `Tal_05_HoThan_UnderDesk.png` | `256x128` | `#F2C94C` | Phiên bản góc lá bùa dán hé dưới mép quầy khi đã kích hoạt phòng thủ. | **P1** |
| 6 | `TinhQuan` | `Tal_06_TinhQuan.png` | `256x512` | `#8FA8A1` | Lá bùa thanh tẩy nền sáng dịu, vẽ **ngọn lửa tĩnh & làn khói xanh rêu nhạt** (chỉ dùng giữa 2 đêm). | **P0** |

---

## 4. CHIẾC ĐÒ GIẤY (`Art/Items/`) *(Đợt 1 — Giữ nguyên)*

Khớp trực tiếp với `CustomerStageUI.cs` (`ferryBoatImage`, `liberatedSpiritLights` cho `4` Oán linh Đêm 5) và `Offering_05_DoKhongNguoi.asset`:

| # | Tên file | Kích thước | Ưu tiên | Trạng thái & Mô tả trực quan |
| :-: | :--- | :---: | :-: | :--- |
| 1 | `Boat_01_Unmanned.png` | `640x360` | **P0** | **Chiếc Đò Giấy Không Người (Đêm 1–4):** Đặt ở góc phải mặt bàn; giấy dó vàng cũ gấp thủ công, khoang đò trống rỗng, mũi đò có 1 chấm ấn đỏ của ông nội. |
| 2 | `Boat_02_Liberation.png` | `640x360` | **P0** | **Chiếc Đò Siêu Thoát (Đêm 5, khi `HasCraftedOffering == true`):** Gắn thêm **Đèn Hoa Đăng phát sáng vàng ấm** ở mũi đò và **Thẻ Đò giấy đỏ** trên mạn thuyền. |
| 3 | `Boat_03_SpiritLight.png` | `128x128` | **P0** | **Đốm sáng / Hình nhân giấy phát sáng ấm (`#E8C56E`):** Bật dần từng điểm trên khoang đò mỗi khi siêu thoát 1 trong 4 Oán linh Bến Cũ (`liberatedSpiritLights[0..3]`). |
| 4 | `Boat_04_Icon_UI.png` | `256x256` | **P0** | Icon vuông gọn của Chiếc Đò cho `Offering_05_DoKhongNguoi.icon` (sự kiện Đêm 4 & thông báo chế tạo đầu Đêm 5). |

---

## 5. 16 TRANH CG CHO 5 ENDING & GALLERY (`Art/CG_Endings/`)

Khớp 100% tên file và kịch bản đã chốt trong `docs/story/Endings.md` & `Step4StoryImportTool.cs` (**16 tranh CG `1920x1080`**; 5 Thumbnail Gallery `640x360` cắt trực tiếp từ khung đánh dấu **`[Thumb]`**):

| Ending (`EndingDataSO`) | Slide | Tên file (`1920x1080`) | Nội dung khung hình | Ưu tiên |
| :--- | :---: | :--- | :--- | :-: |
| **1. Đò Không Người** *(Bad 1)* | 1 | `CG_End01_01_TatNen.png` | Ngọn nến Dương Khí cuối cùng tắt phụt, sương xanh rêu tràn qua khe cửa gỗ. | **P0** |
| | 2 | `CG_End01_02_BuocRaSuong.png` | Góc sau lưng An bước ra bậc đá Bến Cũ chìm trong sương, mũi đò trống dưới mép nước. | **P0** |
| | 3 | `CG_End01_03_ChuTiemMoi.png` **`[Thumb]`** | Sáng hôm sau cửa tiệm vẫn mở hé, bóng chủ tiệm giống An đứng bất động, mắt trống rỗng. | **P0** |
| **2. Kẻ Thế Mạng** *(Bad 2)* | 1 | `CG_End02_01_DauAnCoTay.png` | Cận cảnh cổ tay An hiện ấn đỏ đen loang lổ; góc bàn mất chiếc đò, phủ đầy bùn bèo mục. | **P0** |
| | 2 | `CG_End02_02_OanLinhVayKin.png` | Từ trong tiệm nhìn ra ô cửa rung bần bật, hàng loạt oán linh Bến Cũ vây kín ngoài sương đỏ đen. | **P0** |
| | 3 | `CG_End02_03_CuaBatTung.png` **`[Thumb]`** | Hai cánh cửa gỗ bật tung, đèn dầu rơi vỡ tắt lịm, vệt mực đỏ loang trên mặt bàn tối. | **P0** |
| **3. Vòng Lặp Chưa Trọn** *(Normal 1)* | 1 | `CG_End03_01_Sang16YenTinh.png` | Sáng 16/7 yên ắng, Chiếc Đò Không Người nằm im lìm không đốm sáng trên góc bàn. | **P0** |
| | 2 | `CG_End03_02_BenCuVangLang.png` | An tựa khung cửa ôm cuốn Sổ Hóa Vàng nhìn ra Bến Cũ còn mấy bóng sương tan chậm. | **P0** |
| | 3 | `CG_End03_03_DongChuMoi.png` **`[Thumb]`** | Cận cảnh trang cuối Sổ Hóa Vàng tự thấm lên dòng chữ mực đỏ đếm ngược cho năm sau. | **P0** |
| **4. Công Lý Chưa Đủ** *(Normal 2)* | 1 | `CG_End04_01_BatGiuThuPham.png` | Sáng 16/7: vật chứng (dao bấm "Hào", mặt dây chuyền mẹ) trên bàn; Ông Ba Hào bị còng tay giải đi. | **P0** |
| | 2 | `CG_End04_02_DoKhuyetDomSang.png` **`[Thumb]`** | Chiếc Đò Siêu Thoát sáng dịu trên bàn nhưng vẫn còn chỗ trống khuyết mất đốm sáng. | **P0** |
| | 3 | `CG_End04_03_LoiHuaNamSau.png` | An bọc kỹ Chiếc Đò bằng giấy dó sạch bên cuốn Sổ, ánh mắt kiên định hướng ra Bến Cũ. | **P1** |
| **5. Chuyến Đò Bình Yên** *(True Ending)* | 1 | `CG_End05_01_BonDomSangTanSuong.png` | Đò Siêu Thoát bừng sáng đủ 4 đốm vàng ấm; màn sương 15 năm ngoài ô cửa tan vào ánh bình minh. | **P0** |
| | 2 | `CG_End05_02_CongLyDuocThucThi.png` | Bình minh đầu làng: Ông Ba Hào bị giải đi; An cầm sợi dây bạc đã nối mặt dây chuyền bên Chú Bảy. | **P0** |
| | 3 | `CG_End05_03_LoiTuBietOngNoi.png` | Bóng ông nội áo vải nâu mỉm cười thanh thản từ biệt An trong nắng sớm; chữ đỏ Sổ Hóa Vàng phai hết. | **P0** |
| | 4 | `CG_End05_04_ChuyenDoBinhYen.png` **`[Thumb]`** | **Cảnh kết biểu tượng:** Chiếc đò trôi êm trong nắng mai chở Ông Tư, Cô Ba và bố mẹ An sum vầy vẫy chào An trên bến. | **P0** |

---

## 6. BỘ CHÂN DUNG 50 KHÁCH (CHUẨN 1-1 ĐỘC BẢN), BÓNG VÁCH & VẬT PHẨM QUẦY

> **Quy tắc mới (BẮT BUỘC):**
> 1. **Bỏ hoàn toàn dùng chung `Char_Evil_*` và `Char_Arch_*`:** Tổng cộng **47 nhân vật độc bản / 69 file PNG** phủ đủ **50 lượt khách** (chỉ duy nhất **Chú Bảy thật** dùng chung 1 file `Char_Core_ChuBay_Base.png` cho 4 lần xuất hiện ở Đ1, Đ3, Đ4, Đ5 vì là cùng 1 người).
> 2. **Nguyên tắc chống meta-gaming cho ảnh `Base` Đợt 3–5:** Mọi ảnh `Base` — kể cả `EvilSpirit` và `BenevolentSpirit` — đều vẽ như **người sống bình thường** (da dẻ tự nhiên, trang phục đời thường, không sương khói/aura/dị dạng). Mọi dấu hiệu rùng rợn hoặc hoảng loạn thú tội chỉ lộ ra ở file `_Revealed.png`.

### 6.1. Tổng hợp 5 Đợt Chân Dung (`Art/Characters/`, `720x960`, tỉ lệ `3:4`)

#### A. Đợt 2A — Nhân vật cốt truyện Đêm 1–4 *(ĐÃ TẠO — GIỮ NGUYÊN: 6 nhân vật / 10 ảnh)*

| `customerId` | Nhân vật | File `baseSprite` *(Giữ nguyên)* | File `revealedSprite` *(Giữ nguyên)* | Ghi chú |
| :--- | :--- | :--- | :--- | :--- |
| `n1_03`, `n3_03`, `n4_04`, `n5_03` | **Chú Bảy (Thật)** | `Char_Core_ChuBay_Base.png` | *(dùng `Base`)* | Cùng 1 nhân vật xuất hiện 4 đêm. |
| `n2_04` | **"Chú Bảy" (Giả)** | `Char_N2_04_ChuBayGia_Base.png` | `Char_N2_04_ChuBayGia_Revealed.png` | Twist Đêm 2 (`EvilSpirit`). |
| `n2_05` | **Ông Cả Lân** | `Char_N2_05_OngCaLan_Base.png` | `Char_N2_05_OngCaLan_Revealed.png` | **CHỈ dùng riêng cho `n2_05`** (không gán `n4_03`). |
| `n2_09` | **Ông Năm Chèo** | `Char_N2_09_OngNamCheo_Base.png` | *(dùng `Base`)* | Vong nhân chứng Đêm 2 (`Ledger_08`). |
| `n3_08` | **"Ông Nội" (Giả)** | `Char_N3_08_BongGiaOngNoi_Base.png` | `Char_N3_08_BongGiaOngNoi_Revealed.png` | Khách Đặc Biệt Đêm 3 (`isNight3SpecialGuest`). |
| `n4_10` | **Ông Ba Hào** | `Char_N4_10_OngBaHao_Base.png` | `Char_N4_10_OngBaHao_Revealed.png` | Thủ phạm 15 năm trước (`isNight4Culprit`). |

#### B. Đợt 2B — 4 Linh Hồn Đò Đêm 5 *(ĐÃ TẠO — GIỮ NGUYÊN: 4 nhân vật / 8 ảnh)*

| `customerId` | Nhân vật | File `baseSprite` *(Giữ nguyên)* | File `revealedSprite` *(Giữ nguyên)* | Ghi chú |
| :--- | :--- | :--- | :--- | :--- |
| `n5_02` | **Cô Ba Hàng Vải** | `Char_N5_02_CoBaHangVai_Base.png` | `Char_N5_02_CoBaHangVai_Revealed.png` | Oán linh Bến Cũ #1/4 (`FerrySpirit`). |
| `n5_05` | **Ông Tư Lái Đò** | `Char_N5_05_OngTuLaiDo_Base.png` | `Char_N5_05_OngTuLaiDo_Revealed.png` | Oán linh Bến Cũ #2/4 (`Ledger_14`). |
| `n5_08` | **Người Đàn Ông Áo Mưa Cũ (Bố An)** | `Char_N5_08_BoCuaAn_Base.png` | `Char_N5_08_BoCuaAn_Revealed.png` | Oán linh Bến Cũ #3/4 (`FerrySpirit`). |
| `n5_10` | **Người Phụ Nữ Tìm Con (Mẹ An)** | `Char_N5_10_MeCuaAn_Base.png` | `Char_N5_10_MeCuaAn_Revealed.png` | Oán linh Bến Cũ #4/4 (`Ledger_15`). |

#### C. Đợt 3 — 16 Khách Lẻ Độc Bản Đêm 1 & Đêm 2 *(MỚI — 21 ảnh)*

| Đêm | `customerId` | Tên khách | Loại khách | File `baseSprite` | File `revealedSprite` |
| :-: | :--- | :--- | :--- | :--- | :--- |
| **Đ1** | `n1_01` | Bà Tư | `LivingNormal` | `Char_n1_01_Base.png` | *(dùng `Base`)* |
| **Đ1** | `n1_02` | Anh Minh (Lái xe đêm) | `LivingNormal` | `Char_n1_02_Base.png` | *(dùng `Base`)* |
| **Đ1** | `n1_04` | Cô Mây | `BenevolentSpirit` | `Char_n1_04_Base.png` | *(dùng `Base`)* |
| **Đ1** | `n1_05` | Ông Sáu (Thợ lưới) | `LivingNormal` | `Char_n1_05_Base.png` | *(dùng `Base`)* |
| **Đ1** | `n1_06` | Kẻ Trùm Khăn Mưa | `EvilSpirit` | `Char_n1_06_Base.png` | `Char_n1_06_Revealed.png` |
| **Đ1** | `n1_07` | Chị Lan | `LivingNormal` | `Char_n1_07_Base.png` | *(dùng `Base`)* |
| **Đ1** | `n1_08` | Cô Hạnh (Chợ đêm) | `LivingNormal` | `Char_n1_08_Base.png` | *(dùng `Base`)* |
| **Đ1** | `n1_09` | Cụ Đồ Già | `BenevolentSpirit` | `Char_n1_09_Base.png` | *(dùng `Base`)* |
| **Đ1** | `n1_10` | Gã Áo Tơi | `EvilSpirit` | `Char_n1_10_Base.png` | `Char_n1_10_Revealed.png` |
| **Đ2** | `n2_01` | Bà Hợi (Bán rau) | `LivingNormal` | `Char_n2_01_Base.png` | *(dùng `Base`)* |
| **Đ2** | `n2_02` | Cô Gái Che Ô Giấy | `EvilSpirit` | `Char_n2_02_Base.png` | `Char_n2_02_Revealed.png` |
| **Đ2** | `n2_03` | Anh Thiện (Lái đò) | `LivingNormal` | `Char_n2_03_Base.png` | *(dùng `Base`)* |
| **Đ2** | `n2_06` | Bé Tí | `BenevolentSpirit` | `Char_n2_06_Base.png` | *(dùng `Base`)* |
| **Đ2** | `n2_07` | Gã Hành Khách Lỡ Đò | `EvilSpirit` | `Char_n2_07_Base.png` | `Char_n2_07_Revealed.png` |
| **Đ2** | `n2_08` | Bà Lành | `LivingNormal` | `Char_n2_08_Base.png` | *(dùng `Base`)* |
| **Đ2** | `n2_10` | Khách Áo Vải Nâu | `EvilSpirit` | `Char_n2_10_Base.png` | `Char_n2_10_Revealed.png` |

#### D. Đợt 4 — 8 Khách Lẻ Độc Bản Đêm 3 *(MỚI — 11 ảnh)*

| Đêm | `customerId` | Tên khách | Loại khách | File `baseSprite` | File `revealedSprite` |
| :-: | :--- | :--- | :--- | :--- | :--- |
| **Đ3** | `n3_01` | Anh Đạt (Thợ điện) | `LivingNormal` | `Char_n3_01_Base.png` | *(dùng `Base`)* |
| **Đ3** | `n3_02` | Chị Thơm (Buôn hương) | `GuiltyLiar` | `Char_n3_02_Base.png` | `Char_n3_02_Revealed.png` |
| **Đ3** | `n3_04` | Cô Sợi (Thợ may) | `BenevolentSpirit` | `Char_n3_04_Base.png` | *(dùng `Base`)* |
| **Đ3** | `n3_05` | Bà Cụ Khăn Mỏ Quạ | `EvilSpirit` | `Char_n3_05_Base.png` | `Char_n3_05_Revealed.png` |
| **Đ3** | `n3_06` | Ông Tám (Huyện bên) | `LivingNormal` | `Char_n3_06_Base.png` | *(dùng `Base`)* |
| **Đ3** | `n3_07` | Chú Tư Kéo Nhị | `BenevolentSpirit` | `Char_n3_07_Base.png` | *(dùng `Base`)* |
| **Đ3** | `n3_09` | Cô Nguyệt | `LivingNormal` | `Char_n3_09_Base.png` | *(dùng `Base`)* |
| **Đ3** | `n3_10` | Kẻ Đội Nón Cũ | `EvilSpirit` | `Char_n3_10_Base.png` | `Char_n3_10_Revealed.png` |

#### E. Đợt 5 — 13 Khách Lẻ Độc Bản Đêm 4 & Đêm 5 *(MỚI — 19 ảnh)*

| Đêm | `customerId` | Tên khách | Loại khách | File `baseSprite` | File `revealedSprite` |
| :-: | :--- | :--- | :--- | :--- | :--- |
| **Đ4** | `n4_01` | Anh Quân (Về quê Rằm) | `LivingNormal` | `Char_n4_01_Base.png` | *(dùng `Base`)* |
| **Đ4** | `n4_02` | Người Phụ Nữ Bế Gói Vải | `EvilSpirit` | `Char_n4_02_Base.png` | `Char_n4_02_Revealed.png` |
| **Đ4** | `n4_03` | Ông Hai Phán (Thầy bói) | `GuiltyLiar` | `Char_n4_03_Base.png` | `Char_n4_03_Revealed.png` |
| **Đ4** | `n4_05` | Bà Sáu Bến Mới | `LivingNormal` | `Char_n4_05_Base.png` | *(dùng `Base`)* |
| **Đ4** | `n4_06` | Gã Thương Lái Áo Đen | `EvilSpirit` | `Char_n4_06_Base.png` | `Char_n4_06_Revealed.png` |
| **Đ4** | `n4_07` | Cụ Bà Lạc Cháu | `BenevolentSpirit` | `Char_n4_07_Base.png` | *(dùng `Base`)* |
| **Đ4** | `n4_08` | Chị Hoa | `LivingNormal` | `Char_n4_08_Base.png` | *(dùng `Base`)* |
| **Đ4** | `n4_09` | Kẻ Kéo Lưới Đêm | `EvilSpirit` | `Char_n4_09_Base.png` | `Char_n4_09_Revealed.png` |
| **Đ5** | `n5_01` | Bà Năm Xóm Chợ | `LivingNormal` | `Char_n5_01_Base.png` | *(dùng `Base`)* |
| **Đ5** | `n5_04` | Cô Giáo Thảo | `BenevolentSpirit` | `Char_n5_04_Base.png` | *(dùng `Base`)* |
| **Đ5** | `n5_06` | Anh Hải (Lái xe đêm) | `LivingNormal` | `Char_n5_06_Base.png` | *(dùng `Base`)* |
| **Đ5** | `n5_07` | Kẻ Đeo Đá Cổ | `EvilSpirit` | `Char_n5_07_Base.png` | `Char_n5_07_Revealed.png` |
| **Đ5** | `n5_09` | Bóng Rêu Quấn Mặt | `EvilSpirit` | `Char_n5_09_Base.png` | `Char_n5_09_Revealed.png` |

### 6.2. Bóng trên vách & Vật phẩm đặt quầy
- **Bóng trên vách (`Art/Characters/`, `520x840` — Đợt 1 giữ nguyên):** 6 bóng dùng chung theo `ShadowType`: `Shadow_Normal_Male.png`, `Shadow_Normal_Female.png`, `Shadow_Normal_Elder.png`, `Shadow_Faint_Spirit.png`, `Shadow_Distorted_Tall.png`, `Shadow_Distorted_Tendrils.png` (riêng Ác linh không bóng để `shadowSprite = null`).
- **Vật phẩm đặt quầy (`Art/Items/Counter/`, `512x384` — P1/P2):** Đặt tên `Item_{customerId}.png` (và `Item_{customerId}_Revealed.png` nếu Kính Chiếu làm thay đổi vật phẩm trên quầy).

---

## 7. HANDOFF CHO CODER — QUY TẮC MAPPING 1-1 CHO `ArtAutoBindTool`

> Mục tiêu: Chỉnh `ArtAutoBindTool` để tự động bind sạch 50 `CustomerDataSO` mà **giữ nguyên toàn bộ file Đợt 2A & Đợt 2B** và **tự nhận ngay từng đợt mới (Đợt 3 → 4 → 5)** khi thả ảnh vào `Assets/_Game/Art/Characters/`.

1. **Xóa hoàn toàn nhánh dùng chung cũ:**
   - Gỡ bỏ mọi mapping `Char_Evil_*`, `Char_Arch_*` và gỡ ngoại lệ cũ gán `n4_03` → `Char_N2_05_OngCaLan`.
   - Nếu một `customerId` chưa có file ảnh trong `Assets/_Game/Art/Characters/` (ví dụ đang vẽ tới Đợt 3, chưa vẽ Đợt 4–5), chỉ `Debug.LogWarning` và **giữ nguyên placeholder**, tuyệt đối không gán chéo mặt khách khác.
2. **Thứ tự dò tìm sprite cho mỗi `CustomerDataSO` (dựa trên `customer.customerId`, không phân biệt hoa thường):**
   - **Bước 1 — Ngoại lệ duy nhất (Chú Bảy thật xuất hiện 4 đêm):**
     - Nếu `customerId` ∈ `{ "n1_03", "n3_03", "n4_04", "n5_03" }` → load `Char_Core_ChuBay_Base.png` cho cả `baseSprite` và `revealedSprite`.
   - **Bước 2 — Khớp tự động 1-1 theo `customerId` (bắt gọn cả 9 nhân vật Đợt 2A/2B còn lại lẫn toàn bộ 37 khách lẻ Đợt 3–5!):**
     - Quét thư mục `Assets/_Game/Art/Characters/` (case-insensitive):
       - **`baseSprite`:** Ưu tiên tìm chính xác `Char_{customerId}_Base.png` (vd: `Char_n1_02_Base.png`); nếu chưa thấy thì khớp tiền tố `Char_{customerId}_*_Base.png` (tự động bắt luôn Đợt 2A/2B như `Char_N2_04_ChuBayGia_Base.png`, `Char_N5_10_MeCuaAn_Base.png`!).
       - **`revealedSprite`:** Ưu tiên tìm `Char_{customerId}_Revealed.png`, sau đó khớp `Char_{customerId}_*_Revealed.png`. Nếu không có file `_Revealed.png` (nhóm `LivingNormal` / `BenevolentSpirit`) → tự động gán `revealedSprite = baseSprite`.
3. **Mapping các nhóm Art khác (giữ nguyên):**
   - **6 Lá Bùa:** `Tal_01_KinhChieu` .. `Tal_06_TinhQuan` → `TalismanDataSO.icon`.
   - **5 Món Lễ & Đò Giấy:** `Item_Offer_*` + `Boat_04_Icon_UI` → `OfferingDataSO.icon`; `Boat_01_Unmanned` / `Boat_02_Liberation` / `Boat_03_SpiritLight` → `CustomerStageUI`.
   - **16 CG Ending:** Khớp trực tiếp `CG_End01_01..CG_End05_04` theo thứ tự slide của `Ending_01..05`; gán 5 khung `[Thumb]` vào `galleryThumbnail`.

---

## 8. DANH SÁCH ÂM THANH (TÓM LƯỢC — CHI TIẾT XEM `Audio_Cue_Sheet.md`)

Xem đầy đủ prompt sinh nhạc/Foley, thông số LUFS và hướng dẫn gắn vào `NightConfigSO` / `EndingDataSO` / `AudioManager.sfxLibrary` tại [Audio_Cue_Sheet.md](file:///f:/NgaBaHoaVang/NgaBaHoaVang/docs/art_audio/Audio_Cue_Sheet.md):
- **BGM (`Audio/BGM/`, `.ogg`):** 9 track (`BGM_00_MainMenu`, `BGM_01_NightCalm`, `BGM_02_NightTense`, `BGM_03_NightApRam`, `BGM_04_NightFullMoon`, `BGM_End01_DarkMist`, `BGM_End02_CursedDrum`, `BGM_End03_Bittersweet`, `BGM_End05_PeacefulFerry`).
- **Ambience (`Audio/Ambience/`, `.ogg`, chuẩn hóa `-14 LUFS`):** 4 track (`AMB_01_LightRainNight`, `AMB_02_HeavyRainRiver`, `AMB_03_StormApRam`, `AMB_04_FullMoonMist`).
- **SFX (`Audio/SFX/`, `.wav`):** 7 key **P0 đã gọi sẵn trong C#** (`wood_knock`, `ui_click`, `page_flip`, `talisman_use`, `talisman_burn`, `rice_scatter`, `liberate_chime`) + 9 key **P1** mở rộng Bước 8 (`offer_serve`, `exorcise_banish`, `duongkhi_loss`, `lamp_flare`, `clue_unlock`, `shop_craft`, `boat_craft`, `evidence_drop`, `scapegoat_curse`).

---

## 9. LỘ TRÌNH SẢN XUẤT THEO ĐỢT (CẬP NHẬT)

1. **Đợt 1 *(Đã tạo — Giữ nguyên)*:** Background quầy hàng 6 lớp, 6 Lá Bùa, Chiếc Đò Giấy (Thường + Siêu Thoát + SpiritLight), 4 Món lễ, 6 Bóng vách.
2. **Đợt 2A *(Đã tạo — Giữ nguyên)*:** 6 nhân vật cốt truyện Đêm 1–4 (`Chú Bảy thật`, `Chú Bảy giả`, `Ông Cả Lân`, `Ông Năm Chèo`, `Ông Nội giả`, `Ông Ba Hào` — 10 ảnh).
3. **Đợt 2B *(Đã tạo — Giữ nguyên)*:** 4 Linh hồn đò Đêm 5 (`Cô Ba Hàng Vải`, `Ông Tư Lái Đò`, `Bố An`, `Mẹ An` — 8 ảnh).
4. **Đợt 3 *(Tiếp theo)*:** 16 khách lẻ Đêm 1 & Đêm 2 (**21 ảnh** — `Char_n1_*`, `Char_n2_*`).
5. **Đợt 4:** 8 khách lẻ Đêm 3 (**11 ảnh** — `Char_n3_*`).
6. **Đợt 5:** 13 khách lẻ Đêm 4 & Đêm 5 (**19 ảnh** — `Char_n4_*`, `Char_n5_*`).
7. **Đợt 6:** 16 tranh CG Ending (`CG_End01_01` .. `CG_End05_04`) + UI 9-slice & Nến Dương Khí.
8. **Đợt 7 (Bước 7–8):** 3 Texture Shader P0 (`FX_PaperGrain_Tile`, `FX_BurnDissolve_Noise`, `FX_KinhChieu_Mask`) + URP 2D Lights + trọn bộ Audio trong `Audio_Cue_Sheet.md`.
