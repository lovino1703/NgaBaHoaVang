# 5 KẾT THÚC (ENDING MATRIX & CG SLIDESHOW)

> **Tài liệu Kịch bản Kết thúc & Mô tả Khung Tranh CG (Narrative & Art Brief)**  
> **Dự án:** Ngã Ba Hóa Vàng  
> **Khớp trực tiếp:** `EndingDataSO.cs`, `EndingSlideData.cs`, `StoryFlagManager.EvaluateEnding()`, `docs/GDD.md` (Mục 3 & 5.2), `docs/handoff/writer.md`  
> **Phong cách CG chung:** Tranh màu nước tối pha nét mực tàu / khắc gỗ dân gian Việt Nam cách điệu (4 tông chủ đạo: Vàng giấy dó cũ `#E6D5A9`, Đỏ son `#B83227`, Đen mực tàu `#181A1B`, Xanh rêu sương sông `#25332F`; riêng True Ending mở sáng dần về sắc vàng nắng mai ấm áp).

---

## BẢNG TỔNG HỢP 5 KẾT THÚC

| # | Asset (`EndingDataSO`) | `EndingType` | Nhóm | Tên Ending | Điều kiện kích hoạt (`StoryFlagManager`) | Số Slide CG |
| :-: | :--- | :--- | :--- | :--- | :--- | :-: |
| 1 | `Ending_01_DoKhongNguoi.asset` | `DoKhongNguoi` | Bad Ending 1 | **Đò Không Người** | `DuongKhi <= 0` tại bất kỳ đêm nào | 3 |
| 2 | `Ending_02_KeTheMang.asset` | `KeTheMang` | Bad Ending 2 | **Kẻ Thế Mạng** | `DidScapegoatRitual == true` VÀ `DuongKhi > 0` khi hết Đêm 5 | 3 |
| 3 | `Ending_03_VongLapChuaTron.asset` | `VongLapChuaTron` | Normal Ending 1 | **Vòng Lặp Chưa Trọn** | `DidScapegoatRitual == false` VÀ `HasCraftedOffering == false` VÀ sống hết Đêm 5 | 3 |
| 4 | `Ending_04_CongLyChuaDu.asset` | `CongLyChuaDu` | Normal Ending 2 | **Công Lý Chưa Đủ** | `HasEvidence == true` VÀ `HasCraftedOffering == true` VÀ `LiberatedCount < 4` VÀ sống hết Đêm 5 | 3 |
| 5 | `Ending_05_ChuyenDoBinhYen.asset` | `ChuyenDoBinhYen` | True Ending | **Chuyến Đò Bình Yên** | `HasEvidence == true` VÀ `HasCraftedOffering == true` VÀ `LiberatedCount == 4` (đủ 100%) | 4 |

---

## ENDING 1 — ĐÒ KHÔNG NGƯỜI *(Bad Ending 1)*

- **Asset:** `Ending_01_DoKhongNguoi.asset` | **`endingType`:** `DoKhongNguoi` | **`categoryLabel`:** `Bad Ending 1`
- **Điều kiện kích hoạt:** `DuongKhi <= 0` tại bất kỳ đêm nào (Đêm 1–5).
- **Gợi ý khi khóa (`lockedGalleryHint`):** "Ngọn hồn đăng trên quầy chỉ chịu đựng được vài lần âm khí xâm nhập..."
- **Tóm tắt Gallery (`unlockedSummary`):** "Tôi cạn kiệt Dương Khí và bị cuốn vào màn sương mù ngoài Bến Cũ. Sáng hôm sau tiệm vẫn mở cửa, nhưng người đứng sau quầy đã không còn là người sống."
- **Âm thanh đề xuất (`endingBgm`):** Tiếng nước sông vỗ bờ trầm lạnh, gió lùa khe cửa và một hồi chuông nhỏ tắt lịm.

### Danh sách Slide CG & Lời dẫn chuyện (`slides`)

1. **Slide 1 — `CG_End01_01_TatNen.png`**
   - **Mô tả khung tranh CG:** Cận cảnh mặt bàn gỗ tối trong tiệm vàng mã. Ngọn nến Dương Khí cuối cùng vừa tắt phụt, một dải khói trắng mảnh uốn lượn hòa vào màn sương xanh rêu tràn qua khe cửa gỗ; cuốn Sổ Hóa Vàng mở dở rung nhẹ trong gió lạnh.
   - **Lời dẫn chuyện (`narrationText`):** *"Ngọn nến cuối cùng trên quầy vụt tắt. Làn khói lạnh quấn quanh khung cửa gỗ, hơi sương xanh rêu từ bến sông tràn vào ngập kín gian tiệm nhỏ."*

2. **Slide 2 — `CG_End01_02_BuocRaSuong.png`**
   - **Mô tả khung tranh CG:** Góc nhìn từ phía sau lưng An bước ra khỏi hiên tiệm hướng về phía bậc đá Bến Cũ chìm trong sương mù dày đặc. Dưới mép nước thấp thoáng mũi một chiếc đò gỗ trống không đung đưa theo dòng chảy đen sẫm.
   - **Lời dẫn chuyện (`narrationText`):** *"Tiếng mái chèo khua nước đều đều vọng lên ngay ngoài ngõ. Tôi bước ra khỏi bậc cửa như bị thôi miên, rồi bóng dáng mình dần tan hòa vào màn sương lạnh nơi Bến Cũ."*

3. **Slide 3 — `CG_End01_03_ChuTiemMoi.png`**
   - **Mô tả khung tranh CG:** Sáng sớm xám bạc ở ngã ba cuối ngõ. Cánh cửa gỗ tiệm vàng mã vẫn mở hé, đèn dầu bên trong cháy một quầng sáng xanh nhợt. Qua ô cửa, bóng người đứng lặng sau quầy giống hệt An nhưng đôi mắt trống rỗng, dưới vạt áo rỉ giọt nước bùn đen.
   - **Lời dẫn chuyện (`narrationText`):** *"Sáng hôm sau, người trong ngõ thấy tiệm vàng mã Ngã Ba vẫn mở cửa đón khách — nhưng người lặng lẽ đứng sau quầy đã không còn hơi ấm người sống nữa."*

---

## ENDING 2 — KẺ THẾ MẠNG *(Bad Ending 2)*

- **Asset:** `Ending_02_KeTheMang.asset` | **`endingType`:** `KeTheMang` | **`categoryLabel`:** `Bad Ending 2`
- **Điều kiện kích hoạt:** `DidScapegoatRitual == true` (đồng ý giao Chiếc Đò Không Người làm lễ thế mạng cho Ông Ba Hào ở Đêm 4) VÀ `DuongKhi > 0` khi hết Đêm 5.
- **Gợi ý khi khóa (`lockedGalleryHint`):** "Lời dặn mực đỏ ở trang cuối Sổ Hóa Vàng tuyệt đối không phải để xem nhẹ vào Đêm 4."
- **Tóm tắt Gallery (`unlockedSummary`):** "Vì đồng ý giao Chiếc Đò Giấy Không Người cho Ông Ba Hào làm lễ thế mạng ở Đêm 4, sát khí vụ chìm đò 15 năm trước bám chặt lấy tôi. Cuối Đêm Rằm, các oán linh Bến Cũ đồng loạt ập tới."
- **Âm thanh đề xuất (`endingBgm`):** Tiếng trống canh dồn dập hòa tiếng đàn bầu trầm uất, tiếng gió rít mạnh rồi tắt ngấm.

### Danh sách Slide CG & Lời dẫn chuyện (`slides`)

1. **Slide 1 — `CG_End02_01_DauAnCoTay.png`**
   - **Mô tả khung tranh CG:** Cận cảnh cổ tay An đặt trên mặt quầy gỗ tối — một vệt ấn đỏ đen loang lổ như mực máu quấn chặt quanh cổ tay. Góc bàn nơi từng đặt Chiếc Đò Giấy giờ trống trơn, phủ đầy bùn nước đen và lá bèo mục.
   - **Lời dẫn chuyện (`narrationText`):** *"Khi tiếng trống canh cuối Đêm Rằm vừa dứt, vệt ấn đỏ đen trên cổ tay tôi bỗng nóng rát như lửa đốt. Mùi bùn sông tanh nồng bất ngờ bủa vây kín bốn vách tiệm."*

2. **Slide 2 — `CG_End02_02_OanLinhVayKin.png`**
   - **Mô tả khung tranh CG:** Góc nhìn từ trong tiệm nhìn ra ô cửa gỗ rung bần bật. Ngoài màn sương đỏ sẫm và đen mực, hàng loạt bóng người ướt sũng từ Bến Cũ ùa sát tới khung cửa, đôi mắt trắng đục ngập tràn oán hận hướng thẳng vào dấu ấn trên cổ tay An.
   - **Lời dẫn chuyện (`narrationText`):** *"Lễ thế mạng của Ông Ba Hào đã chuyển trọn nghiệp quả mười lăm năm trước sang vai tôi. Giữa cơn giận dữ của dòng xoáy năm xưa, các oán linh Bến Cũ không còn nhận ra tôi là đứa trẻ năm nào nữa."*

3. **Slide 3 — `CG_End02_03_CuaBatTung.png`**
   - **Mô tả khung tranh CG:** Hai cánh cửa gỗ bật tung ra sau trong cơn gió lốc mang đầy nước bùn đen và tàn tro vàng mã. Cây đèn dầu trên quầy rơi nghiêng vỡ tắt, chỉ còn vệt màu đỏ son loang dài trên nền gỗ tối.
   - **Lời dẫn chuyện (`narrationText`):** *"Then cửa gỗ gãy vụn trong cơn gió lạnh buốt. Ngọn đèn dầu vụt tắt giữa tiếng gào khóc vọng lên từ đáy sông — còn kẻ thủ phạm năm xưa đã ung dung rời khỏi làng từ lúc nào."*

---

## ENDING 3 — VÒNG LẶP CHƯA TRỌN *(Normal Ending 1)*

- **Asset:** `Ending_03_VongLapChuaTron.asset` | **`endingType`:** `VongLapChuaTron` | **`categoryLabel`:** `Normal Ending 1`
- **Điều kiện kích hoạt:** `DidScapegoatRitual == false` VÀ `HasCraftedOffering == false` (từ chối Ông Ba Hào ở Đêm 4 khi chưa vạch trần bằng Bùa Ép Khai) VÀ sống sót hết Đêm 5.
- **Gợi ý khi khóa (`lockedGalleryHint`):** "Sống sót qua Đêm Rằm và giữ được chiếc đò, nhưng tội ác năm xưa vẫn chìm trong màn sương."
- **Tóm tắt Gallery (`unlockedSummary`):** "Sáng 16/7, ngõ phố yên bình trở lại. Tôi sống sót qua 5 đêm và giữ được Chiếc Đò Không Người, nhưng ông nội vẫn bặt vô âm tín và cuốn Sổ Hóa Vàng lại hiện dòng chữ đếm ngược cho năm sau."
- **Âm thanh đề xuất (`endingBgm`):** Sáo trúc trầm buồn, tiếng chim sớm đầu ngõ xen tiếng nước sông chảy đều đều.

### Danh sách Slide CG & Lời dẫn chuyện (`slides`)

1. **Slide 1 — `CG_End03_01_Sang16YenTinh.png`**
   - **Mô tả khung tranh CG:** Ánh sáng buổi sớm ngày 16/7 hắt nhẹ qua khung cửa gỗ tiệm vàng mã. Trên góc bàn, Chiếc Đò Giấy Không Người vẫn nằm nguyên vẹn nhưng im lìm, không một đốm sáng; ngoài ngõ sương sông dần tan để lộ mặt đường ướt mưa.
   - **Lời dẫn chuyện (`narrationText`):** *"Ánh nắng sớm ngày 16 tháng Bảy rọi qua khe cửa gỗ. Sương mù ngoài Bến Cũ dần rút xuống mặt sông, tiếng rao sáng quen thuộc lại vang lên ngoài đầu ngõ."*

2. **Slide 2 — `CG_End03_02_BenCuVangLang.png`**
   - **Mô tả khung tranh CG:** An đứng tựa khung cửa nhìn về phía Bến Cũ lặng gió, tay ôm chặt cuốn Sổ Hóa Vàng cũ. Nơi mép nước mờ xa vẫn còn lờ mờ mấy bóng sương bạc cúi đầu tan biến chậm rãi.
   - **Lời dẫn chuyện (`narrationText`):** *"Tôi đã trụ vững qua năm đêm thử thách và giữ được Chiếc Đò Không Người khỏi tay kẻ gian. Thế nhưng những linh hồn oan ức năm xưa vẫn chỉ có thể lặng lẽ rời đi trong nước mắt, còn ông nội vẫn bặt vô âm tín."*

3. **Slide 3 — `CG_End03_03_DongChuMoi.png`**
   - **Mô tả khung tranh CG:** Cận cảnh trang cuối cuốn Sổ Hóa Vàng đặt trên mặt quầy gỗ. Trên nền giấy dó vàng cũ, một hàng nét chữ mực đỏ son mới vừa thấm lên rõ rệt.
   - **Lời dẫn chuyện (`narrationText`):** *"Khi tôi khép cuốn Sổ Hóa Vàng lại, ở trang cuối bỗng rỉ ra hàng chữ mực đỏ mới: 'Nợ Bến Cũ chưa dứt. Hẹn mùa Rằm tháng Bảy sang năm...'"*

---

## ENDING 4 — CÔNG LÝ CHƯA ĐỦ *(Normal Ending 2)*

- **Asset:** `Ending_04_CongLyChuaDu.asset` | **`endingType`:** `CongLyChuaDu` | **`categoryLabel`:** `Normal Ending 2`
- **Điều kiện kích hoạt:** `HasEvidence == true` VÀ `HasCraftedOffering == true` VÀ `LiberatedFerrySpiritsCount < 4` (bỏ sót ít nhất 1 trong 4 Oán linh Bến Cũ ở Đêm 5) VÀ sống sót hết Đêm 5.
- **Gợi ý khi khóa (`lockedGalleryHint`):** "Vạch trần được kẻ thủ phạm Đêm 4 và dựng thành Đò Siêu Thoát, nhưng chuyến đò Đêm Rằm vẫn còn người bị bỏ lại."
- **Tóm tắt Gallery (`unlockedSummary`):** "Tôi mang vật chứng Đêm 4 báo công an khiến Ông Ba Hào phải trả giá trước pháp luật. Tuy nhiên vì chưa siêu thoát trọn vẹn mọi Oán linh Bến Cũ, tôi cất kỹ chiếc đò và tự hứa mùa Rằm năm sau sẽ đón nốt những người còn sót lại."
- **Âm thanh đề xuất (`endingBgm`):** Âm sắc đàn bầu pha sáo trúc vừa lắng đọng vừa còn chút ray rứt, khép lại bằng nhịp trầm kiên định.

### Danh sách Slide CG & Lời dẫn chuyện (`slides`)

1. **Slide 1 — `CG_End04_01_BatGiuThuPham.png`**
   - **Mô tả khung tranh CG:** Sáng 16/7 tại trụ sở công an xã / đầu cầu làng trong tông vàng giấy dó và xám sáng. Trên bàn đặt gọn vật chứng: con dao bấm gỉ khắc tên "Hào", chiếc mặt dây chuyền bạc cũ của mẹ An và tập giấy ghi chép; phía xa Ông Ba Hào cúi gằm mặt với đôi tay bị còng, cổ tay phải vẫn quấn dải băng trắng.
   - **Lời dẫn chuyện (`narrationText`):** *"Rạng sáng 16 tháng Bảy, tôi đem con dao bấm khắc tên 'Hào', chiếc mặt dây chuyền bạc của mẹ và tập ghi chép thu được ở Đêm 4 trình báo công an. Tội ác cướp tiền và cắt dây đò mười lăm năm trước cuối cùng cũng bị phơi bày."*

2. **Slide 2 — `CG_End04_02_DoKhuyetDomSang.png`**
   - **Mô tả khung tranh CG:** Trở về tiệm vàng mã lúc nắng lên. Trên góc bàn, Chiếc Đò Siêu Thoát phát ánh sáng vàng dịu nhưng vẫn còn chỗ trống khuyết mất đốm sáng; gương mặt An nhìn chiếc đò thoáng nét trầm tư day dứt.
   - **Lời dẫn chuyện (`narrationText`):** *"Ông Ba Hào đã phải trả giá trước pháp luật, nỗi oan của lão lái đò năm xưa được gột sạch. Nhưng nhìn Chiếc Đò Siêu Thoát vẫn còn khuyết chỗ trên góc bàn, lòng tôi chẳng thể nào nhẹ hẳn."*

3. **Slide 3 — `CG_End04_03_LoiHuaNamSau.png`**
   - **Mô tả khung tranh CG:** An cẩn thận bọc Chiếc Đò Siêu Thoát bằng tờ giấy dó sạch đặt bên cạnh cuốn Sổ Hóa Vàng còn mờ hàng chữ hẹn mực đỏ, ánh mắt kiên định nhìn ra phía Bến Cũ đang yên gió.
   - **Lời dẫn chuyện (`narrationText`):** *"Ông nội vẫn chưa trở về, và trang cuối Sổ Hóa Vàng vẫn âm ỉ lời đếm ngược. Tôi cất kỹ chiếc đò bên cuốn sổ, tự nhủ mùa Rằm năm sau nhất định sẽ đưa nốt những người còn sót lại qua sông."*

---

## ENDING 5 — CHUYẾN ĐÒ BÌNH YÊN *(True Ending)*

- **Asset:** `Ending_05_ChuyenDoBinhYen.asset` | **`endingType`:** `ChuyenDoBinhYen` | **`categoryLabel`:** `True Ending`
- **Điều kiện kích hoạt:** `HasEvidence == true` VÀ `HasCraftedOffering == true` VÀ `LiberatedFerrySpiritsCount == 4` (siêu thoát đủ 100% cả 4/4 Oán linh Bến Cũ ở Đêm 5).
- **Gợi ý khi khóa (`lockedGalleryHint`):** "Phơi bày tội ác Đêm 4, hoàn thành Chiếc Đò Siêu Thoát và không bỏ sót bất kỳ Oán linh Bến Cũ nào trong Đêm Rằm."
- **Tóm tắt Gallery (`unlockedSummary`):** "Oán khí tan biến hoàn toàn, Ông Ba Hào sa lưới pháp luật. Lúc bình minh 16/7, ông nội gửi lời từ biệt thanh thản khi chuyến đò bình yên chở toàn bộ các nạn nhân năm xưa — gồm cả bố mẹ tôi — xuôi dòng trong nắng sớm."
- **Âm thanh đề xuất (`endingBgm`):** Tiếng chuông gió/khánh ngân trong trẻo, chuyển dần sang giai điệu sáo trúc & đàn bầu ấm áp, trong sáng trên nền tiếng nước sông êm đềm và tiếng chim sớm.

### Danh sách Slide CG & Lời dẫn chuyện (`slides`)

1. **Slide 1 — `CG_End05_01_BonDomSangTanSuong.png`**
   - **Mô tả khung tranh CG:** Cận cảnh Chiếc Đò Siêu Thoát đặt trên góc bàn gỗ bừng sáng rực rỡ với đủ 4 đốm sáng vàng ấm (kèm Đèn Hoa Đăng và Thẻ Đò đỏ son). Qua ô cửa mở rộng, màn sương xanh rêu bao phủ Bến Cũ suốt 15 năm đang tan loãng dần thành ánh bình minh vàng giấy dó dịu dàng.
   - **Lời dẫn chuyện (`narrationText`):** *"Khi đốm sáng thứ tư đáp xuống Chiếc Đò Siêu Thoát, màn sương xanh rêu nặng nề bao phủ Bến Cũ suốt mười lăm năm bỗng tan biến trong tiếng chuông gió thanh thoát."*

2. **Slide 2 — `CG_End05_02_CongLyDuocThucThi.png`**
   - **Mô tả khung tranh CG:** Bình minh sáng trong nơi đầu làng. Ông Ba Hào cúi đầu bị công an áp giải đi ngang ngã ba, để lại phía sau là xóm nhỏ yên bình; trên tay An nâng niu sợi dây bạc đã nối lại trọn vẹn với chiếc mặt dây chuyền bạc cũ của mẹ, cạnh Chú Bảy đứng mỉm cười nhẹ nhõm.
   - **Lời dẫn chuyện (`narrationText`):** *"Sáng 16 tháng Bảy, con dao bấm khắc tên 'Hào' cùng chiếc mặt dây chuyền của mẹ đã giúp công an bắt giữ Ông Ba Hào. Nỗi oan mười lăm năm của chuyến đò Bến Cũ cuối cùng cũng được gột sạch hoàn toàn."*

3. **Slide 3 — `CG_End05_03_LoiTuBietOngNoi.png`**
   - **Mô tả khung tranh CG:** Nắng sớm rọi thành vệt vàng ấm ngang gian tiệm Ngã Ba. Giữa làn khói nhang thơm dịu cuối cùng, bóng dáng hiền từ của ông nội trong chiếc áo vải nâu quen thuộc hiện lên mờ nhẹ, mỉm cười an lòng đặt tay như vỗ nhẹ vai An; trên trang cuối cuốn Sổ Hóa Vàng, dòng chữ đếm ngược mực đỏ mờ dần rồi biến mất hoàn toàn.
   - **Lời dẫn chuyện (`narrationText`):** *"Giữa nắng sớm ấm áp trong gian tiệm, bóng dáng hiền từ của ông nội khẽ hiện ra mỉm cười thanh thản: 'Con làm tốt lắm, An ạ. Món nợ năm xưa đã trọn, từ nay sống thật bình yên nhé.' Dòng chữ mực đỏ ở trang cuối Sổ Hóa Vàng từ từ phai hết."*

4. **Slide 4 — `CG_End05_04_ChuyenDoBinhYen.png`** *(Khung tranh kết đắt giá nhất)*
   - **Mô tả khung tranh CG:** Toàn cảnh dòng sông quê rộng mở lấp lánh ánh nắng mai vàng ấm, hoàn toàn sạch bóng sương lạnh (bảng màu mở sáng rực rỡ từ sắc vàng giấy dó sang ánh bình minh). Một chiếc đò gỗ mộc bình yên chầm chậm trôi xuôi dòng nước êm ả. Trên đò sum vầy đầy đủ những người năm xưa trong trang phục sạch sẽ tươm tất như thuở bình thường: **Ông Tư Lái Đò** mỉm cười khua mái chèo thong thả, **Cô Ba Hàng Vải** đang trò chuyện rôm rả bên gánh vải mới, và giữa khoang đò **bố mẹ ruột của An** nắm tay nhau cười hạnh phúc, khẽ vẫy tay ngoái nhìn về phía An đang đứng mỉm cười trên bậc đá Bến Cũ nắng ấm.
   - **Lời dẫn chuyện (`narrationText`):** *"Ngoài mặt sông lấp lánh nắng mai, một chuyến đò bình yên chầm chậm trôi xuôi dòng — chở theo ông Tư lái đò, cô Ba hàng vải, và cả bố mẹ tôi đang trò chuyện sum vầy, mỉm cười hạnh phúc như thuở bình thường. Tiệm vàng mã cuối ngõ từ nay đã thực sự đón được một buổi sáng bình yên."*
