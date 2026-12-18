# WRITER HANDOFF — NGÃ BA HÓA VÀNG

> Tài liệu ghi nhớ nguyên tắc cốt lõi cho **Narrative & Puzzle Designer**, dùng làm chuẩn xuyên suốt toàn bộ **Đêm 1 – Đêm 5** và **5 Kết thúc (Ending)**.  
> *Lưu ý phạm vi:* Writer chỉ tạo/sửa file trong `docs/story/` và `docs/handoff/writer.md`; **không sửa code C# trong `UnityProject/Assets/_Game/`**.

---

## 1. QUY TẮC LORE BẤT BIẾN (ÁP DỤNG XUYÊN SUỐT ĐÊM 1–5)

1. **Bí mật về "Chiếc Đò Giấy Không Người" (QUY TẮC BẮT BUỘC):**
   - **Các vong lành (`BenevolentSpirit`), ác linh (`EvilSpirit`) và oán linh Bến Cũ (`FerrySpirit`) KHÔNG ĐƯỢC BIẾT rõ chi tiết về "Chiếc Đò Giấy Không Người" là gì hay công dụng cụ thể của nó.**
   - Họ chỉ có thể **cảm nhận mơ hồ** một nguồn năng lượng / âm khí / vía rất mạnh hoặc lạ thường phát ra từ món đồ đặt trong góc bàn tối (ví dụ: *"góc bàn có thứ gì nặng vía lạ lắm"*, *"hơi lạnh tỏa ra từ góc kia hút người quá"*).
   - **Ai được biết?** Chỉ có **Ông nội** (người tự tay dán và để lại dòng dặn mực đỏ), **An** (qua dòng mực đỏ của ông nội), và **Kẻ Thủ Phạm sống sót năm xưa ở Đêm 4** (từng chứng kiến ông nội làm Lễ Thế Mạng 15 năm trước). Kể cả tay sai người sống do thủ phạm thuê dò la ở Đêm 2 (**Ông Cả Lân**) cũng chỉ được dặn qua loa đi xem *"món đồ giấy cổ ông cụ hay cất góc bàn"* còn không — tuyệt đối không làm lộ tên hay công dụng của Chiếc Đò trước Đêm 4.
2. **Chiếc Đò Giấy Không Người trong Gameplay:**
   - Ẩn hoàn toàn khỏi danh sách **Giao Món Lễ** ở Đêm 1, 2, 3 và 5.
   - Chỉ hiện lựa chọn giao/mượn vào **Đêm 4** khi Kẻ Thủ Phạm hỏi mượn (và chưa bị vạch trần bằng `Bùa Ép Khai`). Không ghi chữ `(CẤM GIAO)` lên nút chọn.
3. **Chân tướng 15 năm trước (Core Lore):**
   - Chuyến đò đêm bão Rằm tháng Bảy 15 năm trước bị lật tại **Bến Cũ** do **kẻ thủ phạm** cố tình dùng dao cứa đứt dây neo / xô người khác xuống sông để tự thoát thân (bị dây quật để lại **vết sẹo rách dài trên cổ tay**).
   - **An** là đứa bé sống sót duy nhất được ông nội cứu lên (bố/mẹ An là nạn nhân tử nạn trên chuyến đò ấy). Ông nội đã thắp 7 ngọn nến đỏ thực hiện **Lễ Thế Mạng** kéo An khỏi cửa tử -> hậu quả là An **mất sạch ký ức** về vụ việc, còn ông nội phải gánh nợ âm dương và biến mất khi hạn sắp cạn.
   - Chỉ **nạn nhân trực tiếp của bi kịch năm xưa (An)** mới đủ tư cách làm **Lễ Siêu Thoát** (cải biến Chiếc Đò Không Người thành **Chiếc Đò Siêu Thoát** ở đầu Đêm 5 sau khi thu được công thức ở Đêm 4).
   - Không để ác linh Đêm 1–2 biết trước hay nói toạc về *"Lễ Thế Mạng"* trước khi người chơi tìm thấy **Trang Nhật Ký Bị Xé của ông nội** ở Đêm 3.

---

## 2. QUY ƯỚC THIẾT KẾ CẤU TRÚC & CƠ CHẾ

- **Quy mô mỗi đêm:** **10 vị khách/đêm**, không hiển thị bộ đếm số khách còn lại trên HUD.
- **Tỷ lệ khách:** Phần lớn là **khách lạ / khách vãng lai / vong thiện / kẻ nói dối / ác linh**; **người quen đầu ngõ (`RegularCustomer`) chỉ chiếm số ít** (1/10 mỗi đêm, nhân vật neo chính là **Chú Bảy**).
- **4 Món Lễ thường ngày (`OfferingDataSO`):**
  1. `tien_vang` — **Tiền Vàng & Nhang Đèn**: cúng gia tiên, cúng rằm, cúng cô hồn thông thường.
  2. `quan_ao_giay` — **Quần Áo Giấy (Áo Binh)**: dành cho vong thiện thiếu áo hoặc lễ Vu Lan / cúng người khuất.
  3. `ngua_nha_giay` — **Ngựa & Hình Nhân Giấy**: cúng tạ lễ, cúng giải hạn, cầu bình an đi đường xa.
  4. `hoa_dang_the_do` — **Đèn Hoa Đăng & Thẻ Đò**: thả bến sông cầu siêu, soi đường cho người/vong đi sông nước.
- **6 Lá Bùa (`TalismanType`) & Lịch mở khóa:**
  1. `KinhChieu` (Đêm 1): Soi vùng mờ trên người hoặc vật phẩm trên quầy (`HiddenClueData`).
  2. `SoiBong` (Đêm 1): Soi bóng lên vách (`Normal` / `FaintSpirit` / `DistortedOrNone`).
  3. `EpKhai` (Đêm 1): Đốt hương dẫn hồn buộc khai thật (`IsExposed = true`; bắt buộc giữ ít nhất 1 lá cho Thủ phạm Đêm 4).
  4. `TroGao` (Đêm 2): Rắc ngang quầy thử phản ứng — làm lộ sơ hở Ác linh/Oán linh (`troGaoExposesCustomer = true`, `IsExposed = true`), nhưng phạt **-10 Hương Hỏa** nếu dùng nhầm lên Người sống (kể cả `GuiltyLiar`) hoặc Vong thiện (`troGaoScaresCustomer = true`).
  5. `HoThan` (Đêm 3 — thưởng Khách Đặc Biệt): Dán sẵn dưới quầy, không dùng trực tiếp lên khách; tự cháy chặn 1 lần mất `-1 Dương Khí` khi đoán sai.
  6. `TinhQuan` (Cửa hàng cuối đêm từ Đêm 2): `isInterNightOnly = true`, chỉ dùng giữa 2 đêm để hồi `+1 Dương Khí`, không dùng lên khách.
- **Phân biệt hành động đúng giữa `GuiltyLiar` vs `EvilSpirit`:**
  - `GuiltyLiar` (Người sống mang tội / nói dối): Bóng `Normal`, không bị `TroGao` đốt bỏng -> **chỉ được `Refuse` (Từ chối)**, **CẤM `Exorcise` (Trấn yểm)** vì đánh bùa lên người sống bị phản phệ `-1 Dương Khí`.
  - `EvilSpirit` (Ác linh / Kẻ giả dạng): Bóng `DistortedOrNone`, lộ sơ hở với `TroGao` -> xử lý đúng bằng **`Exorcise` hoặc `Refuse`**.

---

## 3. CHUẨN FORMAT KỊCH BẢN & VĂN PHONG TIẾNG VIỆT

Mỗi file `docs/story/NightX_Customers.md` bắt buộc có đủ:
1. **Tổng quan đêm:** `NightConfig` metadata, cơ cấu 10 khách, trạng thái 6 lá bùa, `nightIntroDialogues`, danh sách `LedgerEntrySO` mới.
2. **Bảng tổng hợp nhanh 10 khách.**
3. **Hồ sơ chi tiết từng vị khách** gồm đủ:
   - Định danh, ngoại hình, vật phẩm trên quầy, **Suy luận không cần bùa**, **Manh mối ẩn (`HiddenClueData`)**, và **Xem lại thoại (Điểm nhấn đối chiếu)**.
   - Bảng phản ứng đầy đủ với **tất cả 6 lá bùa**.
   - Lời thoại có sẵn `dialogueId` và Rich Text màu TMP (`#E8C56E` vàng ấm cho món lễ/gợi ý, `#B83227` đỏ son cho nguy hiểm/manh mối chính), đủ **mọi nhánh**: `Intro`, `Ép Khai`, `Tro Gạo`, và **4 nhánh Kết quả riêng biệt** (`Giao đúng`, `Giao sai món lễ`, `Từ chối / Tiễn khách`, `Trấn yểm` — thêm `Siêu thoát` ở Đêm 5 và `Đồng ý làm lễ thế mạng` ở Thủ phạm Đêm 4).
4. **Chuẩn văn phong:**
   - Tiếng Việt tự nhiên, mộc mạc, đúng khẩu khí nhân vật dân gian/đời thường (xưng hô theo tuổi tác/nghề nghiệp: *bác/cháu, chú/mày, lão/cháu, chú em*...); không dùng từ khóa chỉ số game trong lời nhân vật (*không* để nhân vật nói chữ *"Dương khí"*), bỏ lối dịch máy hay thoại sáo rỗng.
   - **Tách hoàn toàn lời dẫn chuyện** (mô tả hành động, hiệu ứng, biến cố ngôi thứ 3) thành dòng `DialogueLineData` riêng với `speakerName = ""` (*in nghiêng*), tuyệt đối không nhét chung vào câu thoại nhân vật nói ra.

---

## 4. TIẾN ĐỘ & CHUỖI MANH MỐI ĐÃ DUYỆT

- **Đêm 1 (`docs/story/Night1_Customers.md`) — ĐÃ DUYỆT:**
  - `Ledger_01..04` (mở sẵn) + `Ledger_05_LoiDonBenCu.asset` (Chú Bảy `n1_03` nhắc vụ chìm đò 15 năm trước & ông nội đóng bến).
  - Các vong/ác linh (`n1_04`, `n1_06`, `n1_09`, `n1_10`) chỉ cảm nhận mơ hồ khí lạ/nặng vía từ góc bàn.
- **Đêm 2 (`docs/story/Night2_Customers.md`) — ĐÃ DUYỆT:**
  - `Ledger_06_BuaTroGao.asset` (mở đầu Đêm 2: mẹo Tro Gạo & phân biệt `GuiltyLiar`).
  - `Ledger_07_DayNeoBiCat.asset` (Chú Bảy `n2_04`: đoạn dây neo bị cứa phẳng như vết dao; có kẻ sống sót bỏ trốn ngay đêm bão; `EpKhai`: đêm sau ông nội cãi nhau với gã mặc áo mưa tối màu trước cổng tiệm).
  - `Ledger_08_KyUcDemBao.asset` (Ông Năm Chèo `n2_09`: nghe tiếng *"Đừng xô tôi!"*, thấy ông nội ôm **đứa bé bất tỉnh** chạy về tiệm thắp **7 ngọn nến đỏ**; `EpKhai`: kẻ cắt dây có **vết sẹo dài trên cổ tay**).
  - Gieo móc nối sang Đêm 3: Ông Cả Lân (`n2_05`) khai có gã giấu mặt thuê dò xem món đồ giấy cổ góc bàn còn không; Khách Áo Vải Nâu (`n2_10`) đe dọa đêm 13 sẽ có kẻ mang mặt *"người nhà"* tới gõ cửa.
- **Đêm 3 (`docs/story/Night3_Customers.md`) — ĐANG VIẾT / CHỜ DUYỆT:**
  - Trọng tâm: Khách Đặc Biệt (`n3_08` – Bóng Giả Ông Nội) vạch trần bằng `EpKhai`/`TroGao` + xử lý đúng -> thưởng **Trang Nhật Ký Bị Xé của ông nội (`HasDiaryPage = true`)** + **1 Bùa Hộ Thân (`HoThan`)**.
- **Đêm 4 & Đêm 5 + 5 Ending:** Chờ duyệt xong Đêm 3 mới triển khai tiếp.
