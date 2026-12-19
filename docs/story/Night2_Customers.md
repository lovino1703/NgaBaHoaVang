# ĐÊM 2 (12/7 ÂM LỊCH) – MÙI BÙN SÔNG

> **Tài liệu Kịch bản & Giải đố Chuẩn hóa (Narrative & Puzzle Design)**  
> **Dự án:** Ngã Ba Hóa Vàng  
> **Bám sát:** `docs/GDD.md`, `RULES.md`, `docs/handoff/coder.md`, `docs/handoff/writer.md`  
> **Trạng thái:** Bản chuẩn hóa lần 3 (đã thêm Ác linh giả dạng Chú Bảy ở #4, nâng độ khó Đêm 2, giảm tần suất nhắc góc bàn xuống 1 linh hồn và chỉ in đậm vàng món lễ khách yêu cầu)

---

## 1. TỔNG QUAN ĐÊM 2

### 1.1. Thông số NightConfig (`NightConfig_02.asset`)
- **Đêm số:** `2` — **Ngày âm:** `12/7 Âm lịch` — **Tiêu đề:** `Mùi Bùn Sông`
- **Mục tiêu đêm (`nightObjectiveHint`):** Nâng độ khó quan sát; làm quen Bùa Tro Gạo, nhận diện Người sống nói dối (`GuiltyLiar`), phá vỡ sự chủ quan bằng cú bất ngờ **Ác linh giả dạng Chú Bảy (`n2_04`)**, và gom những mảnh ký ức đầu tiên về thảm kịch Bến Cũ.
- **Không khí / Thời tiết:** Mưa đêm nặng hạt hơn Đêm 1 (`rainIntensity = 0.45`), sương sông xanh rêu đặc quánh hơn, ánh đèn dầu hơi chập chờn.
- **Số lượng khách:** **10 vị khách** (không hiển thị bộ đếm số khách còn lại trên HUD).
- **Quy tắc Lore & Định dạng (BẮT BUỘC):**
  1. **Chiếc Đò Giấy Không Người** ẩn hoàn toàn khỏi danh sách Giao Món Lễ ở Đêm 2.
  2. **Tần suất linh hồn nhắc góc bàn:** Chỉ duy nhất **1 linh hồn** trong Đêm 2 (`n2_09` – Ông Năm Chèo, thoáng 1 câu sau khi giao đúng lễ) cảm nhận hơi hướng nặng vía trong góc tiệm. Toàn bộ ác linh và vong thiện còn lại đều không nhắc tới góc bàn.
  3. **Định dạng thoại:** Không tô đỏ hay in đậm manh mối trong lời thoại; chỉ in đậm vàng (`<b><color=#E8C56E>...</color></b>`) đúng tên món lễ mà khách yêu cầu.

### 1.2. Cơ cấu 10 vị khách Đêm 2
- **Khách lạ / Vãng lai người sống (`LivingNormal`):** `3/10` — **Bà Hợi** (`n2_01` – Red Herring dính bùn), **Anh Thiện** (`n2_03` – Red Herring lái đò bến trên, kể miệng lời đồn dây neo bị cắt), **Bà Lành** (`n2_08` – nói tránh vì tâm lý kiêng kỵ tháng Bảy).
- **Vong linh thiện vãng lai (`BenevolentSpirit`):** `2/10` — **Bé Tí** (`n2_06` – vong trẻ nhỏ đi lạc), **Ông Năm Chèo** (`n2_09` – vong nhân chứng Bến Dưới mang mảnh ký ức đêm bão 15 năm trước).
- **Người sống mang tội / Kẻ nói dối (`GuiltyLiar`):** `1/10` — **Ông Cả Lân** (`n2_05` – lần đầu giới thiệu nhóm khách này; người sống thật -> **chỉ được Từ chối, CẤM Trấn yểm**).
- **Ác linh / Kẻ giả dạng (`EvilSpirit`):** `4/10` — **Cô Gái Che Ô Giấy** (`n2_02`), **"Chú Bảy" (Ác linh giả dạng hàng xóm)** (`n2_04` – cú twist gây bất ngờ!), **Gã Hành Khách Lỡ Đò** (`n2_07`), **Khách Áo Vải Nâu** (`n2_10`). *(Đêm 2 Chú Bảy thật đau khớp nằm nhà không sang, tới Đêm 3 chú thật sang mua lễ mới vô tình xác nhận chi tiết rợn gáy này!)*

### 1.3. Trạng thái 6 Lá Bùa tại Đêm 2
| Lá bùa (`TalismanType`) | Nhóm | Trạng thái Đêm 2 | Ghi chú sử dụng |
| :--- | :--- | :--- | :--- |
| **Bùa Kính Chiếu** (`KinhChieu`) | Soi | Đã mở (từ Đêm 1) | Soi vùng mờ trên chân dung hoặc vật phẩm đặt trên quầy. |
| **Bùa Soi Bóng** (`SoiBong`) | Soi | Đã mở (từ Đêm 1) | Phân biệt `Normal` (người sống / kẻ nói dối), `FaintSpirit` (vong thiện), `DistortedOrNone` (ác linh). |
| **Bùa Ép Khai** (`EpKhai`) | Ép khai | Đã mở (từ Đêm 1) | Buộc nói thật; hiệu quả với cả `GuiltyLiar` lẫn `EvilSpirit`, moi thêm manh mối cốt truyện. |
| **Bùa Tro Gạo** (`TroGao`) | Ép khai | **MỚI MỞ ĐÊM 2** | Rắc ngang quầy thử phản ứng: làm lộ sơ hở **Ác linh** (`troGaoExposesCustomer = true`); rắc nhầm lên **Người sống / Vong thiện / Kẻ nói dối người sống** bị phạt **-10 Hương Hỏa** (`troGaoScaresCustomer = true`). |
| **Bùa Hộ Thân** (`HoThan`) | Phòng thủ | **Chưa mở** (chỉ mở sau Khách Đặc Biệt Đêm 3) | Chỉ mở khóa sau khi có `HasDiaryPage = true`; dán dưới quầy, không dùng trực tiếp lên khách; tự cháy chặn `-1 Dương Khí` nếu đoán sai. |
| **Bùa Tịnh Quán** (`TinhQuan`) | Phòng thủ | Mở ở **Chế tạo bùa giữa hai đêm** | `isInterNightOnly = true` — chỉ chế tạo (lượt ngẫu nhiên `0–1`/đêm, giá `70 HH`) và đốt giữa 2 đêm để hồi `+1 Dương Khí`, không dùng lên khách. |

### 1.4. Hội thoại mở đầu Đêm 2 (`nightIntroDialogues`)
1. `n2_intro_01` — **An:** "Đêm 12 tháng Bảy. Mưa ngoài ngõ nặng hạt hơn hẳn, gió sông thổi từng cơn lạnh buốt qua khe cửa."
2. `n2_intro_02` — **An:** "Dưới đáy hộp bùa ông nội còn cất mấy gói Bùa Tro Gạo. Sổ dặn rắc ngang quầy sẽ khiến ác linh giật mình lộ tẩy, nhưng vãi nhầm lên người ngay hay vong hiền thì làm họ sợ hãi mà hao Hương Hỏa."

### 1.5. Các trang Sổ Hóa Vàng mới trong Đêm 2 (`LedgerEntrySO`)
| Asset / `entryId` | Tab (`LedgerTabType`) | Điều kiện mở | Tiêu đề & Nội dung tóm tắt |
| :--- | :--- | :--- | :--- |
| `Ledger_06_BuaTroGao.asset` (`sign_n2_trogao`) | `YinYangSigns` | Tự mở đầu Đêm 2 (`autoUnlockLedgerEntries`) | **Mẹo dùng Bùa Tro Gạo & Dấu vết sông nước:** Phân biệt bùn đất thường với bùn sông dính rong rêu; soi kỹ ngày tháng trên vé đò cũ. Bùa Tro Gạo chỉ vạch trần được Ác linh / Kẻ giả dạng — không rắc lên người sống (kể cả kẻ nói dối người sống) hay vong linh thiện. Với kẻ nói dối là người sống, chỉ Từ chối, không được Trấn yểm. |
| `Ledger_08_KyUcDemBao.asset` (`journal_n2_ferry_memory`) | `JournalAndEvidence` | Mở sau khi xử lý đúng Khách #9 (**Ông Năm Chèo**) | **Mảnh ký ức đêm bão 15 năm trước:** Ông Năm Chèo từng chứng kiến từ bờ đối diện: giữa tiếng kêu *"Đừng xô tôi!"*, ông nội lao xuống mép nước ôm một đứa bé bất tỉnh chạy về tiệm, rồi thắp bảy ngọn nến đỏ suốt đêm. *(Nếu đã dùng Bùa Ép Khai lên Ông Năm, biết thêm kẻ đứng mũi đò có vết sẹo rách dài trên cổ tay).* |

---

## 2. BẢNG TỔNG HỢP NHANH 10 KHÁCH ĐÊM 2

| # | ID | Tên hiển thị | Loại khách (`CustomerType`) | Vật phẩm đặt quầy | Manh mối ẩn (`KinhChieu`) | Bóng (`SoiBong`) | Tro Gạo (`TroGao`) | Quyết định đúng | Thưởng (+Bonus) | Vai trò Puzzle / Lore |
| :-: | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :---: | :--- |
| 1 | `n2_01` | **Bà Hợi** (Bán rau chợ sớm) | `LivingNormal` | Tiền lẻ bọc lá chuối ướt mưa | Vết bùn ruộng khô + vụn lá cải + chỉ ngũ sắc | `Normal` | Phạt `-10 HH` (hoảng sợ) | Giao **Tiền Vàng & Nhang Đèn** | `15` (+`5`) | **Red Herring #1:** Gấu quần dính bùn ẩm, nói ngập ngừng không tự thanh minh. |
| 2 | `n2_02` | **Cô Gái Che Ô Giấy** | `EvilSpirit` | Khăn tay gấp bọc mấy đồng xu cũ lạnh | Cổ tay trương nước trắng bệch & rong rêu trong tay áo | `DistortedOrNone` | **Lộ sơ hở** (bốc khói đen) | **Trấn yểm** hoặc **Từ chối** | `25` (+`10`) | **Ác linh #1 (Nâng độ khó):** Không hạ ô dưới hiên, giấu dấu vết kỹ; rất đáng dùng Tro Gạo/Kính Chiếu. |
| 3 | `n2_03` | **Anh Thiện** (Lái đò bến trên) | `LivingNormal` | Cuống vé đò ướt & tờ tiền gấp | Vé đò in ngày **12/7 năm nay**, tay chai dính dầu máy xuồng | `Normal` | Phạt `-10 HH` (bực/hoảng) | Giao **Đèn Hoa Đăng & Thẻ Đò** | `15` (+`10`) | **Red Herring #2:** Người sông nước thật! Kể miệng lời đồn đoạn dây neo bị cứa phẳng. |
| 4 | `n2_04` | **"Chú Bảy"** *(Ác linh giả dạng)* | `EvilSpirit` | Cặp lồng sắt cũ lạnh ẩm & tờ tiền nhàu | Trong cặp lồng là **nước bùn đen**; cổ áo dính rong sông | `DistortedOrNone` | **Lộ sơ hở** (nứt mặt bùn) | **Trấn yểm** hoặc **Từ chối** | `30` (+`10`) | **CÚ TWIST ĐÊM 2:** Giả dạng hàng xóm thân quen tới mua lễ; lỡ lời nhầm chi tiết *"quán trà ngoài Bến Cũ"*! |
| 5 | `n2_05` | **Ông Cả Lân** (Thầy cúng lạ) | `GuiltyLiar` | Xấp tiền mới gập vội | Giấy nhắn thuê dò xem "món đồ giấy cổ góc bàn" còn không | `Normal` | Phạt `-10 HH` (làm ầm lên) | **Từ chối / Tiễn khách** *(Cấm Trấn yểm)* | `25` (+`10`) | **Giới thiệu `GuiltyLiar`:** Đòi sai luật lễ (Ngựa Giấy để cầu siêu sông); tay sai người sống dò la tiệm. |
| 6 | `n2_06` | **Bé Tí** | `BenevolentSpirit` | Con diều giấy rách & viên bi ve lạnh | Túi bùa bình an vải cũ dưới cổ áo (không oán khí) | `FaintSpirit` | Phạt `-10 HH` (khóc sợ) | Giao **Quần Áo Giấy** | `20` (+`10`) | **Vong thiện #1:** Nhịp dịu cảm xúc; không nhắc góc bàn; cảnh báo có người áo ướt đứng ngoài ngõ. |
| 7 | `n2_07` | **Gã Hành Khách Lỡ Đò** | `EvilSpirit` | Tờ vé đò cũ nhòe chữ rách góc | Con dấu vé ghi **15/7 — 15 năm trước** + kẽ móng tay nhét bùn đen | `DistortedOrNone` | **Lộ sơ hở** (bỏng cổ tay) | **Trấn yểm** hoặc **Từ chối** | `25` (+`10`) | **Ác linh #3 (Vé đò rách):** Giấu sạch mùi bùn; lấp lửng ra "bến cũ sau ngõ" bắt đò sớm. |
| 8 | `n2_08` | **Bà Lành** (Khách vãng lai) | `LivingNormal` | Tiền lẻ nhàu & gói giấy nhỏ | Giấy xuất viện gấp nhỏ của con trai vừa thoát nạn đuối nước | `Normal` | Phạt `-10 HH` (rơi gói muối) | Giao **Ngựa & Hình Nhân Giấy** | `20` (+`10`) | **Kiêng kỵ tháng Bảy:** Nói tránh "tạ lễ" thay vì "giải hạn", ngập ngừng dễ bị nghi là `GuiltyLiar`. |
| 9 | `n2_09` | **Ông Năm Chèo** | `BenevolentSpirit` | Cúc áo đồng cũ ố xanh | Cúc đồng sạch không bùn thối, khắc chữ *Bến Dưới* | `FaintSpirit` | Phạt `-10 HH` (buồn lùi lại) | Giao **Đèn Hoa Đăng & Thẻ Đò** | `25` (+`10`) | **Vong thiện #2 (Lore chính):** Mở `Ledger_08` (đứa bé & 7 nến đỏ); `Ép Khai` lộ sẹo cổ tay; **linh hồn duy nhất Đ2** nhắc thoáng hơi vía góc tiệm. |
| 10 | `n2_10` | **Khách Áo Vải Nâu** | `EvilSpirit` | Tờ tiền cũ ẩm nước mưa | Tờ tiền hóa **lá bèo mục & rong đen**; cổ áo rỉ nước bùn | `DistortedOrNone` | **Lộ sơ hở** (nứt lớp da giả) | **Trấn yểm** hoặc **Từ chối** | `30` (+`10`) | **Boss mini cuối Đêm 2:** Ngụy trang cực kín (giấu sạch mùi bùn/vệt nhớt), không nhắc góc bàn; cần tinh mắt hoặc dùng bùa! |

---

## 3. HỒ SƠ CHI TIẾT 10 VỊ KHÁCH ĐÊM 2

> **Quy ước chung cho 2 lá bùa phòng thủ (`HoThan` & `TinhQuan`) trong toàn bộ Đêm 2:**
> - **Bùa Hộ Thân (`HoThan`):** Chưa mở khóa trong lượt chơi thường ở Đêm 2 (chỉ mở sau khi vạch trần Khách Đặc Biệt Đêm 3 — `HasDiaryPage = true`). Dán sẵn dưới quầy, không dùng trực tiếp lên khách; tự cháy chặn `-1 Dương Khí` khi đoán sai.
> - **Bùa Tịnh Quán (`TinhQuan`):** Chỉ chế tạo và dùng tại giao diện **Chế tạo bùa giữa hai đêm** (`isInterNightOnly = true`) để hồi `+1 Dương Khí`, không dùng lên khách.

---

### KHÁCH 1 (`n2_01`) — BÀ HỢI *(Bán rau chợ sớm)*
- **File SO đề xuất:** `N2_01_BaHoi.asset` | **Loại khách:** `LivingNormal` (Red Herring dính bùn ẩm)
- **Ngoại hình (`appearanceNote`):** Mặc áo bà ba tối màu ướt vai, gấu quần dính bùn ẩm tối màu vì lội đường mưa, giọng gấp gáp hơi ngập ngừng khi nói mục đích mua lễ.
- **Vật phẩm trên quầy:** **Tờ tiền lẻ bọc lá chuối** — Tiền ẩm nước mưa gói vội trong mảnh lá chuối sẫm, phảng phất mùi đất ẩm.
- **Suy luận & Độ khó:** Gấu quần dính bùn và lời nói ấp úng dễ khiến người chơi cảnh giác ngay đầu Đêm 2 (và bà không tự thanh minh đó là bùn vườn!). Nhưng lá chuối tươi có sinh khí, không có dấu hiệu âm khí và nhu cầu khớp `Tiền Vàng & Nhang Đèn`.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n2_01_clue` | `isOnCounterItem`: `false` (gấu áo & cổ tay)
  - `clueTitle`: **Bùn ruộng khô & chỉ ngũ sắc**
  - `clueDescription`: Gấu áo dính đất ruộng nâu lẫn vụn lá cải, cổ tay buộc sợi chỉ ngũ sắc cầu may — hoàn toàn là người sống làm vườn.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Xin mua Tiền Vàng & Nhang Đèn cúng đầu ngõ, nói hơi ấp úng do tháng Bảy kiêng nhắc chuyện vấp ngã gần miếu.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Bùn ruộng khô & chỉ ngũ sắc* — xác nhận 100% người sống, không dính bùn sông. |
| **Soi Bóng** | `Normal` — "Bóng bà cụ ôm thúng rau đổ rõ nét trên vách gỗ — hoàn toàn là người sống." |
| **Ép Khai** | Thú nhận sáng nay vấp ngã gần miếu cô hồn nên sợ xui, kiêng nói thẳng trong tháng Bảy (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Hoảng sợ đánh rơi tiền lẻ. |
| **Hộ Thân** | Chưa mở ở Đêm 2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n2_c1_01` — **Bà Hợi:** "Cháu ơi, gói vội cho bác một bộ <b><color=#E8C56E>Tiền Vàng & Nhang Đèn</color></b>! Mưa gió thế này mà lội đường sớm lạnh buốt cả chân tay."
  - `n2_c1_02` — **Bà Hợi:** "Bác mua về thắp nén hương... ừm, khấn các cụ đầu ngõ cho yên cái bụng thôi. Cháu gói nhanh giùm bác kẻo trễ phiên chợ."
- **Ép Khai (`epKhaiDialogues`):**
  - `n2_c1_ep` — **Bà Hợi:** "Khụ... khói nhang gì sộc lên cay mũi thế cháu! Thôi bác nói thật: sáng nay bác vấp ngã ngay trước miếu cô hồn, tháng Bảy kiêng nói gở nên bác giấu, chỉ mua ít tiền vàng về thắp giải vía thôi."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n2_c1_tg` — **Bà Hợi:** "Ối giời ơi! Cháu vãi tro gạo lên người già đi chợ sớm làm gì thế này, bác có phải ma cỏ đâu!"
- **Các nhánh Kết quả:**
  - **Giao đúng (`tien_vang`):**
    - `n2_c1_ok` — **Bà Hợi:** "Bác cảm ơn cháu nhé. Đêm nay gió ngoài sông thổi mạnh quá, cháu nhớ cài chặt cánh cửa sau."
  - **Giao sai món lễ:**
    - `n2_c1_fail` — **Bà Hợi:** "Ơ bác dặn mua tiền vàng nhang đèn mà cháu đưa nhầm thứ gì thế này? Thôi mưa nặng hạt rồi, bác đi về kẻo lỡ phiên chợ..."
  - **Từ chối / Tiễn khách (Sai):**
    - `n2_c1_ref` — **Bà Hợi:** "Cháu chê chân bác dính bùn nên không bán à? Tội nghiệp bác lặn lội tạt qua đây..."
  - **Trấn yểm (Sai):**
    - `n2_c1_exo_01` — **Bà Hợi:** "Á! Trời đất ơi, cháu đốt bùa dí vào mặt bác thế này thì chết mất vía còn gì!"
    - `n2_c1_exo_02` — *(Lời dẫn chuyện)*: *Bà Hợi ôm thúng chạy vội ra ngõ; lá bùa dùng nhầm lên người sống bùng ngược khói lạnh khiến tôi choáng váng.*

- **Quyết định đúng:** `ServeOffering` (`tien_vang`) | **Thưởng:** `15` HH (+`5` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 2 (`n2_02`) — CÔ GÁI CHE Ô GIẤY
- **File SO đề xuất:** `N2_02_CoGaiCheO.asset` | **Loại khách:** `EvilSpirit` (Ác linh ngụy trang kín — Bài thử Bùa Tro Gạo)
- **Ngoại hình (`appearanceNote`):** Mặc áo dài cũ màu sẫm ẩm mưa, cầm chiếc ô giấy dầu nghiêng thấp che khuất nửa mặt và không chịu hạ ô dù đã đứng dưới mái hiên. Dáng đứng bất động, giọng nhỏ nhẹ lạnh lẽo.
- **Vật phẩm trên quầy:** **Khăn tay gấp bọc mấy đồng xu cũ** — Mảnh vải ẩm lạnh gấp vuông đặt lên quầy, bên trong cộm mấy đồng tiền xu lạnh ngắt.
- **Suy luận & Độ khó:** Bề ngoài rất giống một vong linh thiện hiền lành đi mưa xin áo giấy (không còn vũng nước đen hay lược rong rêu lộ liễu, cũng không nhắc góc bàn!). Điểm gờn gợn duy nhất bằng mắt thường là thái độ đứng cứng đờ không hạ ô, từ chối đứng gần đèn dầu và câu nói lạnh lẽo *"nước thấm vào xương rồi"* -> cực kỳ khuyến khích người chơi thử dùng **Bùa Tro Gạo**, `Soi Bóng` hoặc `Kính Chiếu`!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n2_02_clue` | `isOnCounterItem`: `false` (dưới vành ô & ống tay áo)
  - `clueTitle`: **Cổ tay trương nước & rong rêu**
  - `clueDescription`: Dưới ống tay áo sẫm, cổ tay sưng trắng bệch như ngâm nước lâu ngày, mấy sợi rong sông đen thẫm bám chặt nơi kẽ tay!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Không hạ ô dưới hiên, tránh ánh đèn dầu, xin Quần Áo Giấy với giọng lạnh lẽo đều đều — rất dễ nhầm với vong thiện nếu không soi bùa.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Cổ tay trương nước & rong rêu*, chuyển chân dung lộ nguyên hình. |
| **Soi Bóng** | `DistortedOrNone` — "Dưới ánh đèn dầu, trên vách chỉ hiện lên bóng đen kéo dài vặn vẹo như mớ rong nước — không hề có bóng chiếc ô!" |
| **Ép Khai** | Khò khè lộ nguyên hình ác linh đáy sông muốn kéo người xuống nằm thay (`useRevealedPortrait = true`). |
| **Tro Gạo** | `troGaoExposesCustomer = true`, `troGaoScaresCustomer = false` — Vạch tro bùng khói xám, cô giật bắn lùi lại, ô giấy nghiêng hẳn lộ gương mặt trắng bệch (`useRevealedPortrait = true`). |
| **Hộ Thân** | Chưa mở ở Đêm 2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu lỡ giao lễ).* |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n2_c2_01` — **Cô Gái Che Ô:** "Cậu chủ... mưa đêm ngấm lạnh tận xương. Cậu bán cho tôi một bộ <b><color=#E8C56E>Quần Áo Giấy</color></b> thật dày được không?"
  - `n2_c2_02` — **Cô Gái Che Ô:** "Đèn tiệm cậu sáng chói mắt quá, tôi để ô che mặt một chút nhé... Lạnh quá, áo ướt dính chặt vào da không cởi ra nổi nữa rồi..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n2_c2_ep` — **Cô Gái Che Ô:** "Khè... khói hương rát buốt cả cổ họng ta rồi! Áo giấy làm sao giữ nổi hơi ấm... ta cần một người sống xuống đáy bến nằm thay ta cơ!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n2_c2_tg` — **Cô Gái Che Ô:** "Áaa! Tro gạo bỏng rát quá! Mày dám vạch ranh chặn lối ta vào tiệm à?!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — ác linh không được giao lễ).*
  - **Giao sai món lễ:**
    - `n2_c2_fail_01` — **Cô Gái Che Ô:** "Khà khà... đưa tay qua quầy rồi nhé... lạnh lắm, xuống sông với ta đi!"
    - `n2_c2_fail_02` — *(Lời dẫn chuyện)*: *Bàn tay trắng bệch nhớt bùn chộp thẳng vào cổ tay tôi, hơi lạnh đáy sông xộc thấu buồng phổi.*
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n2_c2_ref_01` — **Cô Gái Che Ô:** "Hừ... thằng nhóc giữ cửa chặt gớm. Đêm mưa còn dài, xem mày còn tỉnh táo được mấy canh nữa..."
    - `n2_c2_ref_02` — *(Lời dẫn chuyện)*: *Chiếc ô rách nghiêng thấp rồi lùi khuất vào màn mưa, bỏ lại vũng nước đen tanh nồng trên mặt gỗ.*
  - **Trấn yểm (ĐÚNG):**
    - `n2_c2_exo_01` — **Cô Gái Che Ô:** "Hự...! Lửa bùa thiêu rách ô của ta rồi! Ngoài Bến Cũ đêm nay không chỉ có mình ta đâu!"
    - `n2_c2_exo_02` — *(Lời dẫn chuyện)*: *Tia lửa đỏ từ lá bùa bùng lên đốt tan chiếc ô giấy; bóng người rít chói tai rồi hóa thành làn sương đen ngoài ngõ.*

- **Quyết định đúng:** `Exorcise` hoặc `Refuse` | **Thưởng:** `25` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 3 (`n2_03`) — ANH THIỆN *(Lái đò ngang bến trên)*
- **File SO đề xuất:** `N2_03_AnhThien.asset` | **Loại khách:** `LivingNormal` (Red Herring nghề sông nước & vé đò mới)
- **Ngoại hình (`appearanceNote`):** Mặc áo mưa vải bạt tối màu ướt sũng, tóc rỏ nước mưa, thoảng mùi nước sông quyện mùi ẩm bến thuyền, giọng trầm khàn vì gió lạnh.
- **Vật phẩm trên quầy:** **Cuống vé đò ướt & tờ tiền gấp gọn** — Tờ tiền ẩm mưa kẹp chung với xấp cuống vé đò mực hơi nhòe nước.
- **Suy luận & Độ khó:** Thử thách cực tốt ngay sau Khách #2! Bề ngoài ướt mưa, có mùi nước sông và cầm cuống vé đò nhòe mực — nếu nhìn vội rất dễ tưởng ác linh! Nhưng anh chạy đò máy ở **Bến Trên**, lời nói thẳng thắn hợp lý và mua `Đèn Hoa Đăng & Thẻ Đò` thả đầu bến. Khi phục vụ đúng, anh kể lại lời đồn cánh lái đò về **đoạn dây neo bị cứa phẳng** 15 năm trước!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n2_03_clue` | `isOnCounterItem`: `true` (trên cuống vé đò đặt trên quầy)
  - `clueTitle`: **Cuống vé đò ngày 12/7 năm nay & dầu máy**
  - `clueDescription`: Mực dấu còn mới nguyên ghi rõ *"Đò ngang Bến Trên — 12/7"*, mép giấy dính ít dầu máy xuồng chứ không phải bùn đen hay rong rêu.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Lái đò máy Bến Trên, xin Đèn Hoa Đăng & Thẻ Đò thả đầu bến; kiêng nhắc chuyện Bến Cũ.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi rõ *Cuống vé đò ngày 12/7 năm nay & dầu máy* — hóa giải hoàn toàn nghi ngờ Red Herring. |
| **Soi Bóng** | `Normal` — "Bóng người đàn ông vai rộng đổ thẳng và rõ nét lên vách gỗ — người sống hoàn toàn." |
| **Ép Khai** | Thú nhận khuya qua chạy xuồng ngang Bến Cũ thấy mấy ngọn đèn đỏ trôi ngược dòng nước nên sợ dựng tóc gáy (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Giật mình phủi áo, cáu kỉnh vì bị đối xử như tà ma. |
| **Hộ Thân** | Chưa mở ở Đêm 2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n2_c3_01` — **Anh Thiện:** "Chào chú em, anh chạy đò máy Bến Trên mới cặp bờ, người ướt lướt thướt cả. Lấy anh mấy bộ <b><color=#E8C56E>Đèn Hoa Đăng & Thẻ Đò</color></b>."
  - `n2_c3_02` — **Anh Thiện:** "Gần Rằm tháng Bảy rồi, mua thả đầu bến cầu sóng yên gió lặng. Mà đừng hỏi anh chuyện khúc Bến Cũ dưới này nhé, cánh chạy đò đêm kiêng nhắc lắm..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n2_c3_ep` — **Anh Thiện:** "Ủa mùi hương gì làm đầu nhẹ tênh... Thú thật với chú em, khuya qua anh chạy xuồng ngang khúc Bến Cũ, thấy mấy ngọn đèn đỏ trôi ngược dòng nước. Sợ dựng tóc gáy nên tối nay phải đi mua hoa đăng thả cầu an!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n2_c3_tg` — **Anh Thiện:** "Này chú em! Người sống sờ sờ chạy đò kiếm cơm chứ có phải ma sông đâu mà rắc tro gạo đuổi khách thế?!"
- **Các nhánh Kết quả:**
  - **Giao đúng (`hoa_dang_the_do`):**
    - `n2_c3_ok` — **Anh Thiện:** "Cảm ơn chú em nhé. Cánh chạy đò tụi anh vẫn hay truyền tai nhau: vụ lật đò Bến Cũ năm xưa nghe đâu sáng hôm sau người ta vớt được đoạn dây neo bị cứa phẳng lỳ như vết dao, rồi có một người sống sót biệt tăm ngay đêm bão ấy. Khuya nay nước sông dâng lạ lắm, chú cẩn thận."
  - **Giao sai món lễ:**
    - `n2_c3_fail` — **Anh Thiện:** "Khoan, cái này đâu phải đèn hoa đăng chú em? Thôi mưa to rồi, anh chạy về bến giữ xuồng kẻo trôi mất."
  - **Từ chối / Tiễn khách (Sai):**
    - `n2_c3_ref` — **Anh Thiện:** "Ơ sao không bán cho anh? Hay thấy áo mưa ướt nên chú tưởng anh là người cõi âm đấy à?"
  - **Trấn yểm (Sai):**
    - `n2_c3_exo_01` — **Anh Thiện:** "Ối! Chú cầm bùa đốt thẳng vào mặt anh thế à?! Lên cơn mê sảng rồi hay sao?!"
    - `n2_c3_exo_02` — *(Lời dẫn chuyện)*: *Anh Thiện tức tối quay lưng bước thẳng ra màn mưa; tàn bùa dùng sai người dương dội ngược lại khiến ngực tôi thắt lạnh.*

- **Quyết định đúng:** `ServeOffering` (`hoa_dang_the_do`) | **Thưởng:** `15` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 4 (`n2_04`) — "CHÚ BẢY" *(ÁC LINH GIẢ DẠNG HÀNG XÓM — Cú twist Đêm 2!)*
- **File SO đề xuất:** `N2_04_ChuBayGia.asset` | **Loại khách:** `EvilSpirit` (Ác linh mượn hình dáng Chú Bảy!)
- **Ngoại hình (`appearanceNote`):** Mặc đúng chiếc áo mưa bộ đội sờn vai và gương mặt khắc khổ của Chú Bảy đầu ngõ, tay xách cặp lồng sắt cũ quen thuộc — nhưng nếu để ý kỹ, cặp lồng không hề bốc hơi nóng, khóe môi chú hơi cứng đờ và giọng nói đều đều lạnh hơn thường lệ.
- **Vật phẩm trên quầy:** **Cặp lồng sắt cũ & tờ tiền lẻ ẩm** — Cặp lồng đậy kín nắp mát lạnh, đặt cạnh mấy tờ tiền cũ ẩm sương.
- **Suy luận không cần bùa (CÚ TWIST TÂM LÝ CỰC HAY!):**
  1. **Chi tiết trí nhớ bị sai lệch:** Hắn buột miệng nói *"Mấy hôm không thấy ông mày ra quán trà ngoài Bến Cũ ngồi như mọi khi"* — trong khi Đêm 1 Chú Bảy thật nói ông nội hay ra **đầu ngõ** uống nước, còn **Bến Cũ đã đóng cửa bỏ hoang 15 năm nay** làm gì có quán trà nào!
  2. **Hơi lạnh bất thường:** Miệng bảo mang cặp lồng cháo nóng sang cho An, nhưng mặt sắt cặp lồng lại **lạnh ngắt** không chút hơi ấm hay mùi cháo hành!
  3. **Bẫy tâm lý:** Nếu người chơi thấy mặt người quen mà chủ quan không đọc kỹ hoặc không kiểm tra bùa (`Kính Chiếu`, `Soi Bóng`, `Tro Gạo`), rất dễ giao nhầm `Tiền Vàng & Nhang Đèn` và mất Dương Khí!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n2_04_clue` | `isOnCounterItem`: `true` (bên trong cặp lồng sắt đặt trên quầy)
  - `clueTitle`: **Cặp lồng đựng nước bùn đen & rong rêu cổ áo**
  - `clueDescription`: Dưới ánh Kính Chiếu, bên trong cặp lồng không hề có cháo hành mà đầy ắp nước bùn sông đen đặc; dưới cổ áo mưa bộ đội còn lấp ló mấy sợi rong sông lạnh buốt!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Giả Chú Bảy mang cặp lồng sang và hỏi mua Tiền Vàng & Nhang Đèn, nhưng cặp lồng lạnh ngắt không hơi nóng và lại nói nhầm ông nội hay ra *"quán trà ngoài Bến Cũ"*!

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Cặp lồng đựng nước bùn đen & rong rêu cổ áo*, chân dung chuyển sang nguyên hình rợn người! |
| **Soi Bóng** | `DistortedOrNone` — "Bóng trên vách không phải dáng khom ấm áp của chú Bảy, mà lệch hẳn một bên vai, năm ngón tay đen thò dài bất thường!" |
| **Ép Khai** | Giọng chú Bảy vỡ đục thành tiếng cười khàn ướt nước, thú nhận đêm qua rình thấy lão hàng xóm đầu ngõ bước vào tiệm nên mượn mặt để lừa An (`useRevealedPortrait = true`). |
| **Tro Gạo** | `troGaoExposesCustomer = true`, `troGaoScaresCustomer = false` — Vạch tro bùng tia lửa nhỏ làm gương mặt giả của chú Bảy nứt toác lộ lớp bùn xám (`useRevealedPortrait = true`). |
| **Hộ Thân** | Chưa mở ở Đêm 2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu lỡ giao lễ).* |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n2_c4_01` — **"Chú Bảy":** "An ơi, chú nấu ít cháo mang sang cho cháu ăn đỡ lạnh bụng. Mấy hôm nay không thấy ông mày ra quán trà ngoài Bến Cũ ngồi như mọi khi, chú cứ thấy thiếu thiếu."
  - `n2_c4_02` — **"Chú Bảy":** "Tiện đường ghé đây, cháu gói giúp chú một bộ <b><color=#E8C56E>Tiền Vàng & Nhang Đèn</color></b> về thắp bàn thờ tối nay nhé. Đưa qua quầy cho chú nào..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n2_c4_ep` — **Kẻ Giả Dạng Chú Bảy:** "Khè... khè... khói hương rát quá! Thằng nhóc ranh, đêm qua ta đứng ngoài mưa thấy lão đầu ngõ mang trà vào tiệm này được mày tin sái cổ, tưởng mượn cái mặt lão là dễ kéo cổ mày ra cửa chứ!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n2_c4_tg` — **Kẻ Giả Dạng Chú Bảy:** "Áaa!! Tro gạo cháy rách cả mặt nạ của ta rồi! Thế mà mày cũng dám rắc tro lên 'chú Bảy' à?!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — ác linh giả dạng không được giao lễ).*
  - **Giao sai món lễ:**
    - `n2_c4_fail_01` — **Kẻ Giả Dạng Chú Bảy:** "Khà khà... tin 'chú Bảy' quá cơ, mở cặp lồng ra ăn cháo bùn cùng ta nhé!"
    - `n2_c4_fail_02` — *(Lời dẫn chuyện)*: *Nắp cặp lồng bật tung phun ra luồng nước bùn lạnh buốt, bàn tay trương trắng chộp mạnh lấy cổ tay tôi khiến ngọn nến Dương Khí chao đảo.*
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n2_c4_ref_01` — **Kẻ Giả Dạng Chú Bảy:** "Hừ... tinh ý gớm nhỉ, thế mà cũng nhận ra không phải lão hàng xóm nhà mày. Để xem mấy đêm nữa mày còn phân biệt nổi ai thật ai giả không..."
    - `n2_c4_ref_02` — *(Lời dẫn chuyện)*: *Bóng áo mưa bộ đội lùi chậm vào màn mưa rồi tan rã thành làn sương đen ngoài đầu ngõ.*
  - **Trấn yểm (ĐÚNG):**
    - `n2_c4_exo_01` — **Kẻ Giả Dạng Chú Bảy:** "Áaa!! Lửa bùa thiêu rách hết lớp áo mưa giả của ta rồi! Mày nhớ lấy đấy!"
    - `n2_c4_exo_02` — *(Lời dẫn chuyện)*: *Tia lửa đỏ son bùng lên xé toạc hình hài giả mạo; chiếc cặp lồng sắt rơi cạch xuống thềm rồi hóa thành vũng nước bùn tanh.*

- **Quyết định đúng:** `Exorcise` hoặc `Refuse` | **Thưởng:** `30` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 5 (`n2_05`) — ÔNG CẢ LÂN *(Thầy cúng lạ mặt)*
- **File SO đề xuất:** `N2_05_OngCaLan.asset` | **Loại khách:** `GuiltyLiar` (Người sống mang tội / Kẻ nói dối — **Lần đầu xuất hiện**)
- **Ngoại hình (`appearanceNote`):** Mặc áo the sẫm gọn gàng, tay mân mê chuỗi hạt gỗ mới bóng loáng, miệng cười đạo mạo nhưng ánh mắt liên tục liếc xéo sang góc bàn tối.
- **Vật phẩm trên quầy:** **Xấp tiền mới cứng gập vội** — Tiền thật khô ráo, nồng mùi nước hoa rẻ tiền; đặt tiền xuống rồi lại giữ mép tiền như chỉ làm bộ mua hàng.
- **Suy luận không cần bùa (2 mâu thuẫn rõ rệt):**
  1. **Sai luật Sổ Hóa Vàng:** Tự xưng thầy cúng nhưng đòi mua `Ngựa & Hình Nhân Giấy` để *"cầu siêu cho vong ngoài sông"* — trong khi Sổ Hóa Vàng ghi rõ cầu siêu sông nước là `Đèn Hoa Đăng & Thẻ Đò`.
  2. **Mâu thuẫn thái độ:** Nhận vơ quen ông nội để xin ngó thử *"món đồ giấy cổ ông ấy hay cất trên góc bàn"*.
  3. **Quan trọng:** Hắn là **người sống** -> **CHỈ `Refuse`**, CẤM `Exorcise`!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n2_05_clue` | `isOnCounterItem`: `false` (kẹp trong ống tay áo rộng)
  - `clueTitle`: **Giấy nhắn thuê dò la tiệm**
  - `clueDescription`: Mảnh giấy viết vội nhét trong tay áo: *"Qua tiệm Ngã Ba xem thằng cháu còn để món đồ giấy cổ trên góc bàn không, đừng để lộ mặt ta."* — Kèm một phong bì tiền công mới tinh!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Tự xưng thầy cúng nhưng đòi sai món lễ (Ngựa & Hình Nhân để cầu siêu sông), lại dò hỏi món đồ giấy cổ góc bàn; là người sống nên chỉ Từ chối, không được Trấn yểm.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Giấy nhắn thuê dò la tiệm* — vạch trần hoàn toàn mục đích giả thầy cúng! |
| **Soi Bóng** | `Normal` — "Bóng người đàn ông đổ rõ nét bình thường — đây là người sống, không phải ma quỷ!" |
| **Ép Khai** | Toát mồ hôi thú nhận có gã đàn ông giấu mặt thuê tới dò xem món đồ giấy cổ còn trên bàn không và thử xem An có thuộc luật tiệm không (`useRevealedPortrait = true`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Tro gạo không đốt bỏng người sống; hắn làm ầm lên chửi An vô lễ. |
| **Hộ Thân** | Chưa mở ở Đêm 2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n2_c5_01` — **Ông Cả Lân:** "Chào cậu trẻ. Tôi là thầy cúng quen với ông cụ nhà cậu, nay ghé lấy gấp bộ <b><color=#E8C56E>Ngựa & Hình Nhân Giấy</color></b> về cầu siêu cho vong ngoài sông."
  - `n2_c5_02` — **Ông Cả Lân:** "À, ông cụ trước lúc đi có dặn tôi ngó qua... món đồ giấy cổ ông ấy hay cất trên góc bàn kia vẫn còn nguyên vẹn chứ cậu?"
- **Ép Khai (`epKhaiDialogues`):**
  - `n2_c5_ep` — **Ông Cả Lân:** "Khụ... mùi nhang gì mà đầu tôi cứ ong ong thế này! Thôi tôi nhận, tôi chẳng phải thầy cúng gì cả! Có một gã đàn ông giấu mặt trả tiền thuê tôi sang xem cậu còn giữ món đồ giấy cổ góc bàn không, tiện thử xem cậu có rành luật tiệm không thôi!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n2_c5_tg` — **Ông Cả Lân:** "Này! Cậu rắc tro gạo bẩn hết áo the của tôi rồi! Tôi là người sống đàng hoàng, buôn bán kiểu gì mà mất dạy thế hả?!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — kẻ nói dối dò la tiệm không được bán lễ).*
  - **Giao sai món lễ:**
    - `n2_c5_fail_01` — **Ông Cả Lân:** "Chà, bán tuốt thế này thì đúng là tay mơ chẳng thuộc luật tiệm rồi. Ta về báo lại cho người kia yên tâm đây!"
    - `n2_c5_fail_02` — *(Lời dẫn chuyện)*: *Ông Cả Lân cười khẩy nhét vội gói hàng vào áo rồi biến mất ngoài ngõ; tôi giật mình nhận ra mình vừa để lộ sơ hở cho kẻ xấu.*
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n2_c5_ref` — **Ông Cả Lân:** "Hừ... thằng nhóc này cũng tinh ranh phết đấy. Không bán thì thôi, để xem cậu còn ngồi vững ở cái quầy này được mấy đêm nữa!"
  - **Trấn yểm (Sai — phạm luật đánh người sống):**
    - `n2_c5_exo_01` — **Ông Cả Lân:** "Á! Đồ điên, mày dám đốt bùa trấn yểm thẳng vào mặt người sống à?! Tao báo cả làng biết bây giờ!"
    - `n2_c5_exo_02` — *(Lời dẫn chuyện)*: *Lá bùa trấn yểm dùng sai lên người dương lập tức phản phệ, một luồng khí lạnh đánh ngược lại làm ngực tôi nhói buốt.*

- **Quyết định đúng:** `Refuse` *(KHÔNG chấp nhận `Exorcise`)* | **Thưởng:** `25` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 6 (`n2_06`) — BÉ TÍ *(Vong linh trẻ nhỏ đi lạc)*
- **File SO đề xuất:** `N2_06_BeTi.asset` | **Loại khách:** `BenevolentSpirit` (Vong linh thiện vãng lai)
- **Ngoại hình (`appearanceNote`):** Cậu bé chừng 7–8 tuổi mặc áo cộc vải thô bạc màu ẩm sương, da tái nhợt, chân đất đứng nhón bên mép quầy không phát ra tiếng động, đôi mắt tròn hiền lành.
- **Vật phẩm trên quầy:** **Con diều giấy rách & viên bi ve lạnh** — Viên bi trong veo mát lạnh như sương mai, sạch sẽ.
- **Suy luận không cần bùa:** Dấu hiệu vong linh thiện rõ ràng (lạnh nhẹ sạch sẽ, giọng ngây thơ nhất quán), cần `Quần Áo Giấy`; không nhắc tới góc bàn.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n2_06_clue` | `isOnCounterItem`: `false` (trên cổ cậu bé)
  - `clueTitle`: **Túi bùa bình an vải cũ**
  - `clueDescription`: Dưới cổ áo sờn có sợi dây đỏ treo chiếc túi bùa vải mẹ khâu cho từ nhỏ — một vong linh trẻ thơ mất vì bệnh, hoàn toàn vô hại.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Vong trẻ nhỏ hiền lành xin Quần Áo Giấy, trả bằng viên bi ve lạnh sạch sẽ; cảnh báo ngoài ngõ có mấy chú áo ướt mùi tanh đang rình cửa tiệm.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi thấy *Túi bùa bình an vải cũ* — khẳng định vong linh trẻ nhỏ vô hại. |
| **Soi Bóng** | `FaintSpirit` — "Bóng cậu bé nhỏ xíu, mờ nhạt trong veo như làn sương sớm — Vong linh thiện." |
| **Ép Khai** | Khẽ mếu kể bị sốt mất từ lâu, đi lạc tìm mẹ; dặn An coi chừng chú nào cầm tờ vé đò rách ngoài ngõ (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Ôm chặt con diều lùi lại bật khóc sợ hãi. |
| **Hộ Thân** | Chưa mở ở Đêm 2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n2_c6_01` — **Bé Tí:** "Anh ơi... gió tháng Bảy lạnh quá, áo em mỏng te rồi. Anh hóa cho em một bộ <b><color=#E8C56E>Quần Áo Giấy</color></b> được không ạ?"
  - `n2_c6_02` — **Bé Tí:** "Em chỉ còn mỗi viên bi này thôi... Nãy đứng đầu ngõ em sợ quá, mấy chú áo ướt cứ đứng lù lù ngó vào đèn nhà anh."
- **Ép Khai (`epKhaiDialogues`):**
  - `n2_c6_ep` — **Bé Tí:** "Hức... em không nói dối đâu anh ơi! Em bị sốt mất lâu rồi, chỉ đi lạc tìm mẹ thôi... Anh đừng mở cửa cho chú nào cầm tờ vé đò rách nhé..."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n2_c6_tg` — **Bé Tí:** "Á... cay mắt quá! Anh ơi em ngoan mà, đừng vãi tro đuổi em đi..."
- **Các nhánh Kết quả:**
  - **Giao đúng (`quan_ao_giay`):**
    - `n2_c6_ok` — **Bé Tí:** "Áo ấm quá, em cảm ơn anh nhiều ạ! Em chạy đi tìm mẹ đây kẻo trời mưa to hơn!"
  - **Giao sai món lễ:**
    - `n2_c6_fail` — **Bé Tí:** "Cái này đâu mặc cho đỡ rét được hả anh... Thôi em đi tiếp vậy, lạnh quá..."
  - **Từ chối / Tiễn khách (Sai):**
    - `n2_c6_ref` — **Bé Tí:** "Anh không cho em áo sao... Em không quấy đâu mà... Ngoài ngõ tối quá..."
  - **Trấn yểm (Sai):**
    - `n2_c6_exo_01` — **Bé Tí:** "Hu hu... nóng quá, đau quá anh ơi! Em có làm hại ai đâu mà anh đánh em..."
    - `n2_c6_exo_02` — *(Lời dẫn chuyện)*: *Cậu bé ôm mặt tan vội trong tiếng khóc xé lòng; làm tổn thương vong trẻ thơ khiến ngọn nến trên quầy tối sầm lại.*

- **Quyết định đúng:** `ServeOffering` (`quan_ao_giay`) | **Thưởng:** `20` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 7 (`n2_07`) — GÃ HÀNH KHÁCH LỠ ĐÒ
- **File SO đề xuất:** `N2_07_GaHanhKhach.asset` | **Loại khách:** `EvilSpirit` (Ác linh ngụy trang tinh vi — Dấu vết **Vé đò rách**)
- **Ngoại hình (`appearanceNote`):** Mặc áo sơ mi xám cũ nhàu hơi ẩm vai, dáng đứng ngay ngắn lịch sự, xách chiếc túi vải sờn. Giọng nói đều đều, trầm chậm như người đi đường mệt mỏi.
- **Vật phẩm trên quầy:** **Tờ vé đò cũ ố vàng rách góc & mấy đồng xu** — Giấy vé đã nhòe mờ nét chữ khó đọc bằng mắt thường, đặt gọn trên quầy cùng mấy đồng xu cũ.
- **Suy luận & Độ khó:** Bỏ hoàn toàn mùi bùn tanh lộ liễu! Nhìn qua rất dễ nhầm với người lỡ chuyến xe đêm (giống Anh Thiện #3)! Sơ hở nằm ở 2 chỗ tinh tế: tờ vé đò quá cũ nhòe không đọc rõ ngày, và câu nói lấp lửng muốn soi đường ra *"bến cũ phía sau ngõ bắt đò sớm"* (trong khi Bến Cũ đã bỏ hoang 15 năm!). Dùng `Kính Chiếu`, `Soi Bóng` hoặc `Tro Gạo` sẽ lập tức bóc trần!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n2_07_clue` | `isOnCounterItem`: `true` (trên tờ vé đò rách đặt trên quầy)
  - `clueTitle`: **Dấu vé đò 15 năm trước & kẽ tay dính bùn**
  - `clueDescription`: Dưới ánh Kính Chiếu, con dấu mờ trên vé đò hiện rõ ngày 15/7 của 15 năm trước! Nhìn sang bàn tay hắn: cả mười kẽ móng đều nhét đầy bùn sông đen kịt!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Giả người lỡ xe đêm mua Đèn Hoa Đăng & Thẻ Đò, đặt tờ vé đò cũ nhòe lên quầy và nhắc đi ra bến cũ phía sau ngõ bắt đò sớm.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Dấu vé đò 15 năm trước & kẽ tay dính bùn*, chuyển chân dung lộ nguyên hình. |
| **Soi Bóng** | `DistortedOrNone` — "Bóng trên vách tiệm gập gãy phần cổ một cách kỳ dị, hai bàn tay dài ngoẵng như đang cào vào mặt nước!" |
| **Ép Khai** | Đổi giọng khàn đặc thú nhận Bến Cũ đóng 15 năm rồi nhưng dưới sông vẫn thiếu người sống xuống chèo thay (`useRevealedPortrait = true`). |
| **Tro Gạo** | `troGaoExposesCustomer = true`, `troGaoScaresCustomer = false` — Hạt gạo vừa chạm cổ tay đã xèo khói đen, hắn rít lên lộ đôi mắt đục ngầu (`useRevealedPortrait = true`). |
| **Hộ Thân** | Chưa mở ở Đêm 2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu lỡ giao lễ).* |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n2_c7_01` — **Gã Hành Khách:** "Chào cậu, tôi lỡ chuyến xe đêm nên phải cuốc bộ tới đây. Bán cho tôi một bộ <b><color=#E8C56E>Đèn Hoa Đăng & Thẻ Đò</color></b>."
  - `n2_c7_02` — **Gã Hành Khách:** "Đêm tối mịt mù, tôi cần ngọn đèn soi lối ra bến cũ phía sau ngõ bắt chuyến đò sớm kẻo trễ hẹn..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n2_c7_ep` — **Gã Hành Khách:** "Khò khè... ngươi đốt thứ hương chết tiệt gì rát thế?! Phải, Bến Cũ đóng mười lăm năm rồi... nhưng dưới sông vẫn thiếu một mạng người sống xuống chèo thay ta đấy!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n2_c7_tg` — **Gã Hành Khách:** "Gừ... tro gạo! Cổ tay ta bỏng rát rồi... thằng ranh con này!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — ác linh không được giao lễ).*
  - **Giao sai món lễ:**
    - `n2_c7_fail_01` — **Gã Hành Khách:** "Khà khà... cầm được đèn rồi thì ra Bến Cũ đi chung chuyến với ta nhé!"
    - `n2_c7_fail_02` — *(Lời dẫn chuyện)*: *Luồng nước bùn lạnh buốt từ tay hắn táp thẳng qua mặt quầy khiến ngọn nến Dương Khí chao đảo mạnh.*
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n2_c7_ref_01` — **Gã Hành Khách:** "Hừ... tinh mắt gớm nhỉ. Đóng cửa cho chặt vào, tới Rằm xem ngươi cản nổi mấy kẻ ngoài bến..."
    - `n2_c7_ref_02` — *(Lời dẫn chuyện)*: *Gã hành khách lặng lẽ lùi ra màn mưa, để lại tờ vé đò mục nát rã thành bùn đen trên bàn.*
  - **Trấn yểm (ĐÚNG):**
    - `n2_c7_exo_01` — **Gã Hành Khách:** "Áaa!! Khói bùa làm rã cả xác áo của ta rồi! Nước Bến Cũ sẽ không tha cho tiệm này đâu!"
    - `n2_c7_exo_02` — *(Lời dẫn chuyện)*: *Ánh lửa đỏ son bùng lên thiêu cháy tờ vé đò mục; tiếng gào khàn đặc vỡ tan giữa tiếng mưa đêm.*

- **Quyết định đúng:** `Exorcise` hoặc `Refuse` | **Thưởng:** `25` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 8 (`n2_08`) — BÀ LÀNH *(Khách vãng lai — Nói tránh vì kiêng kỵ)*
- **File SO đề xuất:** `N2_08_BaLanh.asset` | **Loại khách:** `LivingNormal` (Người sống nói tránh vì kiêng kỵ tháng Bảy)
- **Ngoại hình (`appearanceNote`):** Bà cụ tóc bạc búi gọn, khoác áo len mỏng sờn tay, ánh mắt bồn chồn lo lắng, hai bàn tay nắm chặt hơi run và nói chuyện rất dè dặt giấu giếm.
- **Vật phẩm trên quầy:** **Tiền lẻ nhàu & gói giấy nhỏ buộc chun** — Gói giấy trắng nhỏ dân quê hay bỏ túi đi đêm, đặt cạnh mấy tờ tiền lẻ khô ráo.
- **Suy luận & Độ khó:** Thái độ nói tránh *"mua tạ lễ thôi không có chuyện gì đâu"* và yêu cầu *"đừng hỏi han gì nhiều"* dễ làm người chơi nghi bà giống `GuiltyLiar` (#5)! Nhưng nhu cầu tạ lễ / giải hạn **vẫn khớp hoàn toàn** `Ngựa & Hình Nhân Giấy` trong Sổ Hóa Vàng, khác hẳn kẻ nói sai luật lễ.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n2_08_clue` | `isOnCounterItem`: `false` (tờ giấy gấp nhỏ kẹp trong lòng bàn tay bà)
  - `clueTitle`: **Giấy xuất viện gấp nhỏ & gói muối trắng**
  - `clueDescription`: Tờ giấy bệnh viện huyện ghi tên con trai bà vừa thoát nạn suýt đuối nước hôm qua, cùng gói muối trắng trừ vía — bà sợ nói thẳng chữ *"hạn sông nước"* đêm tháng Bảy sẽ bị ma sông nghe thấy!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Bà cụ nói tránh đầy dè dặt nhưng món lễ Ngựa & Hình Nhân Giấy khớp đúng quy tắc tạ lễ/giải hạn trong Sổ Hóa Vàng.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi thấy *Giấy xuất viện gấp nhỏ & gói muối trắng* — giải thích trọn vẹn lý do bà nói quanh co. |
| **Soi Bóng** | `Normal` — "Bóng bà cụ nhỏ nhắn đổ rõ nét và đều đặn lên vách tiệm." |
| **Ép Khai** | Rơm rớm nước mắt thú nhận con trai vừa suýt chết đuối ở khúc sông dưới, sợ nói to ma sông nghe thấy nên giấu (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Giật mình làm rơi gói muối trắng, hoảng vía. |
| **Hộ Thân** | Chưa mở ở Đêm 2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n2_c8_01` — **Bà Lành:** "Cháu ơi, bán cho bác bộ <b><color=#E8C56E>Ngựa & Hình Nhân Giấy</color></b> nhé. Bác... bác mua về làm mâm tạ lễ cho trong nhà êm ấm thôi, chẳng có chuyện gì đâu..."
  - `n2_c8_02` — **Bà Lành:** "Cháu gói kín giùm bác, đừng hỏi han gì nhiều nhé. Đêm tháng Bảy nói to chuyện nhà bác sợ lắm..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n2_c8_ep` — **Bà Lành:** "Chết thật, mùi hương gì mà bác lại lỡ miệng... Thằng con trai bác hôm qua suýt chết đuối ngoài khúc sông dưới. Các cụ dặn tháng Cô Hồn kiêng nhắc chữ giải hạn sông nước, sợ dưới sông nghe thấy lại đòi mạng nên bác mới giấu cháu đấy!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n2_c8_tg` — **Bà Lành:** "Trời đất ơi! Bác phải mang cả gói muối trắng đi trừ vía mà cháu còn rắc tro gạo dọa bác rơi hết cả rồi!"
- **Các nhánh Kết quả:**
  - **Giao đúng (`ngua_nha_giay`):**
    - `n2_c8_ok` — **Bà Lành:** "Bác cảm ơn cháu nhiều lắm. Cầu trời khấn Phật cho con bác tai qua nạn khỏi, cháu ngồi trông tiệm đêm hôm cũng bình an nhé."
  - **Giao sai món lễ:**
    - `n2_c8_fail` — **Bà Lành:** "Ơ cái này đâu phải bộ ngựa với hình nhân đâu cháu? Thôi trễ rồi, để sáng mai bác ra chợ huyện mua vậy..."
  - **Từ chối / Tiễn khách (Sai):**
    - `n2_c8_ref` — **Bà Lành:** "Cháu không bán cho bác à? Tội nghiệp quá, bác đợi tới đêm mới dám lén đi mua kẻo hàng xóm dị nghị..."
  - **Trấn yểm (Sai):**
    - `n2_c8_exo_01` — **Bà Lành:** "Á! Lạy trời lạy đất, cháu cầm bùa đốt vào người già thế này thì tôi ngất mất thôi!"
    - `n2_c8_exo_02` — *(Lời dẫn chuyện)*: *Bà Lành run rẩy vội bước khỏi hiên nhà; lá bùa phạm người dương dội ngược khói lạnh khiến tôi nhói ngực.*

- **Quyết định đúng:** `ServeOffering` (`ngua_nha_giay`) | **Thưởng:** `20` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 9 (`n2_09`) — ÔNG NĂM CHÈO *(Vong linh nhân chứng Bến Dưới — Linh hồn duy nhất Đ2 nhắc góc bàn)*
- **File SO đề xuất:** `N2_09_OngNamCheo.asset` | **Loại khách:** `BenevolentSpirit` (Vong linh thiện mang mảnh ký ức chuyến đò 15 năm trước)
- **Ngoại hình (`appearanceNote`):** Ông lão gầy gò mặc áo nâu bạc màu, tay nắm mái chèo tre cũ đã mòn nhẵn, da tái xanh nhè nhẹ nhưng ánh mắt hiền từ, trầm buồn.
- **Vật phẩm trên quầy:** **Chiếc cúc áo đồng ố xanh** — Mát lạnh như sương đêm, mặt cúc sạch sẽ.
- **Suy luận không cần bùa:** Dấu hiệu vong linh thiện thanh sạch, lời kể chân thành nhất quán, xin `Đèn Hoa Đăng & Thẻ Đò` để soi đường xuôi dòng trước Rằm. Là **linh hồn duy nhất Đêm 2** cảm nhận thoáng hơi vía nặng từ góc tiệm (chỉ nói sau khi giao đúng lễ, tuyệt đối không biết tên hay công dụng Chiếc Đò).
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n2_09_clue` | `isOnCounterItem`: `true` (trên chiếc cúc áo đồng đặt trên quầy)
  - `clueTitle`: **Cúc đồng khắc chữ "Bến Dưới"**
  - `clueDescription`: Chiếc cúc đồng sạch bóng không dính bùn sông, mặt sau khắc hai chữ *"Bến Dưới"* — ông mất vì tuổi già nhiều năm trước, không phải ác linh hay nạn nhân chìm đò.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Vong thiện Bến Dưới xin Đèn Hoa Đăng & Thẻ Đò. Manh mối chính: đêm bão 15 năm trước có tiếng thét *"Đừng xô tôi!"*, ông nội ôm một đứa bé bất tỉnh chạy về tiệm thắp 7 ngọn nến đỏ; nếu dùng `Ép Khai` biết thêm vết sẹo dài trên cổ tay kẻ cắt dây.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi thấy *Cúc đồng khắc chữ "Bến Dưới"* — xác nhận vong linh hiền lành từ bờ đối diện. |
| **Soi Bóng** | `FaintSpirit` — "Bóng ông lão cầm mái chèo mờ dịu như nét mực loang trong sương — Vong linh thiện." |
| **Ép Khai** | Giữa làn khói hương, ông nhớ rõ khoảnh khắc chớp lóe trên mũi đò năm xưa: kẻ vung dao cứa dây bị dây quật để lại **vết sẹo rách dài trên cổ tay** (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Ông Năm khẽ lùi lại, nét mặt buồn bã. |
| **Hộ Thân** | Chưa mở ở Đêm 2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n2_c9_01` — **Ông Năm Chèo:** "Cháu là cháu ông cụ tiệm Ngã Ba phải không? Lớn nhanh quá... Lão ở Bến Dưới ghé xin cháu hóa giúp một bộ <b><color=#E8C56E>Đèn Hoa Đăng & Thẻ Đò</color></b> để kịp xuôi dòng trước Rằm."
  - `n2_c9_02` — **Ông Năm Chèo:** "Đêm bão mười lăm năm trước, lão đứng bên bờ kia nghe rõ tiếng ai thét 'Đừng xô tôi!' rồi dây đò đứt phựt... Lát sau thấy ông nội cháu lao xuống mép nước, ôm một đứa bé bất tỉnh chạy thục mạng về phía tiệm này."
- **Ép Khai (`epKhaiDialogues`):**
  - `n2_c9_ep` — **Ông Năm Chèo:** "Hương này ấm quá, chuyện cũ tự dưng hiện mồn một... Lúc chớp lóe trắng cả mặt sông, lão thấy gã đứng trên mũi đò vung dao cứa dây, bị sợi thừng căng quá quật rách toạc, để lại một vết sẹo dài ngay cổ tay. Cháu nhớ mặt mũi vết sẹo ấy mà đề phòng nhé."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n2_c9_tg` — **Ông Năm Chèo:** "Chao ôi... lão chỉ ghé gửi lại lời thật cho cháu ông bạn cũ thôi mà, sao cháu lại rắc tro gạo đuổi lão..."
- **Các nhánh Kết quả:**
  - **Giao đúng (`hoa_dang_the_do`):**
    - `n2_c9_ok` — **Ông Năm Chèo:** "Đa tạ cháu nhỏ, ngọn đèn ấm quá. Đêm bão năm ấy, ôm đứa bé về xong ông nội cháu đã thắp bảy ngọn nến đỏ suốt tới sáng... Trong góc tiệm nhà cháu giờ vẫn còn hơi hướng nặng vía từ dạo đó, cháu ráng tìm hiểu xem ông đã đánh đổi thứ gì nhé."
  - **Giao sai món lễ:**
    - `n2_c9_fail` — **Ông Năm Chèo:** "Món này không thả xuống nước soi lối được đâu cháu ơi... Thôi nước Rằm sắp lên rồi, lão đành tự lần đường vậy."
  - **Từ chối / Tiễn khách (Sai):**
    - `n2_c9_ref` — **Ông Năm Chèo:** "Cháu không tin lời lão già này sao... Thôi cũng phải, chuyện mười lăm năm rồi còn gì. Sương sông dày quá, lão đi đây..."
  - **Trấn yểm (Sai):**
    - `n2_c9_exo_01` — **Ông Năm Chèo:** "Ôi chao... lão chỉ muốn kể lại chuyện cũ cho cháu biết mà thôi, sao cháu lại nỡ lấy bùa đánh đuổi lão..."
    - `n2_c9_exo_02` — *(Lời dẫn chuyện)*: *Dáng ông lão cầm mái chèo mờ tan vào màn sương lạnh; nỗi áy náy nặng nề làm ngọn nến Dương Khí leo lét đi một nhịp.*

- **Quyết định đúng:** `ServeOffering` (`hoa_dang_the_do`) | **Thưởng:** `25` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.
- **Mở khóa Sổ Hóa Vàng:** `Ledger_08_KyUcDemBao.asset` (`journal_n2_ferry_memory`).

---

### KHÁCH 10 (`n2_10`) — KHÁCH ÁO VẢI NÂU *("Bạn cũ của ông nội" — Boss mini cuối Đêm 2)*
- **File SO đề xuất:** `N2_10_KhachAoNau.asset` | **Loại khách:** `EvilSpirit` (Ác linh ngụy trang cực kín cuối Đêm 2)
- **Ngoại hình (`appearanceNote`):** Dáng vẻ điềm đạm lịch sự như một ông chú trung niên mặc áo vải nâu cài cúc kín cổ, đứng khoanh tay ngay ngắn ngoài bậc cửa, mỉm cười nhẹ nhưng ánh mắt rất ít chớp.
- **Vật phẩm trên quầy:** **Tờ tiền cũ ẩm nước mưa** — Tờ tiền hơi nhăn ẩm đặt gọn trên mặt bàn, nhìn bằng mắt thường khó phân biệt với tiền ướt mưa của khách sống.
- **Suy luận & Độ khó:** Boss chốt Đêm 2 cố tình giấu sạch mùi bùn thối và vệt nhớt trên bề mặt, cũng không nhắc tới góc bàn! Chỉ có 2 tín hiệu cực tinh tế bằng mắt thường: thái độ quá điềm tĩnh đến lạnh lẽo giữa đêm mưa lớn và câu buột miệng nghe rờn rợn (*"mấy hôm nữa tiệm vắng người chắc yên tĩnh lắm"*). Rất đáng để dùng 1 lá bùa (`Kính Chiếu`, `Soi Bóng` hoặc `Tro Gạo`) kiểm chứng trước khi quyết định!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n2_10_clue` | `isOnCounterItem`: `true` (trên tờ tiền đặt trên quầy & cổ áo cài kín)
  - `clueTitle`: **Tiền giả hóa lá bèo mục & rong đen**
  - `clueDescription`: Dưới ánh Kính Chiếu, tờ tiền trên quầy lập tức hiện nguyên hình là mẩu lá bèo mục bọc rong sông đen kịt! Dọc cổ áo cài kín của hắn còn rỉ ra dòng nước bùn đen chảy ngược lên cằm!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Tự xưng bạn đánh cờ của ông nội xin mua Tiền Vàng & Nhang Đèn, bề ngoài gần như không sơ hở trừ câu nói lạnh lẽo *"mấy hôm nữa tiệm vắng người chắc yên tĩnh lắm"* -> nên soi bùa để chắc chắn.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Tiền giả hóa lá bèo mục & rong đen*, chân dung chuyển sang nguyên hình rợn người. |
| **Soi Bóng** | `DistortedOrNone` — "Trên vách tường hiện ra một bóng người treo ngược đầu, đôi cánh tay đen kéo dài vươn thẳng qua khung cửa!" |
| **Ép Khai** | Giọng biến dạng thành nhiều tiếng nói chồng lên nhau — thừa nhận đánh hơi thấy tiệm vắng hơi ông cụ và rào trước về đêm 13 có kẻ mang mặt "người nhà" tới gõ cửa (`useRevealedPortrait = true`). |
| **Tro Gạo** | `troGaoExposesCustomer = true`, `troGaoScaresCustomer = false` — Vạch tro nổ lép bép tia lửa đỏ, lớp da mặt phẳng phiu của hắn nứt toác lộ lớp bùn đen đặc (`useRevealedPortrait = true`). |
| **Hộ Thân** | Chưa mở ở Đêm 2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu lỡ giao lễ).* |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n2_c10_01` — **Khách Áo Vải Nâu:** "Chào cháu An. Chú là bạn đánh cờ cũ của ông nội cháu, khuya đi ngang thấy đèn còn sáng nên tạt vào mua bộ <b><color=#E8C56E>Tiền Vàng & Nhang Đèn</color></b>."
  - `n2_c10_02` — **Khách Áo Vải Nâu:** "Ông cụ đi biệt lâu thế chắc cháu trông tiệm một mình cũng mỏi lắm nhỉ? Thôi ráng thêm hôm nữa, mấy hôm tới tiệm vắng người chắc yên tĩnh lắm..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n2_c10_ep` — **Khách Áo Vải Nâu:** "Khà... khà... khói hương làm rách cả lớp mặt nạ của ta rồi! Hơi người già giữ tiệm đã cạn... Đêm mai sẽ có kẻ mang mặt 'người nhà' tới gõ cửa, để xem ngươi còn cứng cổ được không!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n2_c10_tg` — **Khách Áo Vải Nâu:** "Gừ... áaa! Tro gạo cháy rách cả mặt ta rồi! Thằng nhóc ranh, ngươi nhớ lấy đêm mai!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — ác linh không được giao lễ).*
  - **Giao sai món lễ:**
    - `n2_c10_fail_01` — **Khách Áo Vải Nâu:** "Khà khà... cầm tờ lá bèo của ta rồi nhé! Ngọn đèn tiệm này sắp tắt rồi!"
    - `n2_c10_fail_02` — *(Lời dẫn chuyện)*: *Bàn tay nhớt lạnh đầy bùn chụp thẳng qua quầy kéo luồng âm khí buốt giá ập vào người tôi.*
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n2_c10_ref_01` — **Khách Áo Vải Nâu:** "Khà khà... chẳng thèm bán lễ cho 'bạn ông nội' sao? Giữ kỹ lấy mình cho tới đêm 13 nhé..."
    - `n2_c10_ref_02` — *(Lời dẫn chuyện)*: *Nụ cười cứng đờ chìm dần vào bóng tối ngoài hiên, để lại mùi bùn sông tanh nồng vương mãi trong gian tiệm.*
  - **Trấn yểm (ĐÚNG):**
    - `n2_c10_exo_01` — **Khách Áo Vải Nâu:** "Áaa!! Lửa bùa thiêu sạch lớp áo giả của ta rồi! Nhưng đêm 13 ngươi sẽ không dễ dàng đuổi được vị khách tiếp theo đâu!"
    - `n2_c10_exo_02` — *(Lời dẫn chuyện)*: *Tia lửa đỏ son bùng lên xé toạc lớp ngụy trang bùn đen; bóng người rít lên một tiếng dài rồi tan biến theo gió mưa ngoài ngõ.*

- **Quyết định đúng:** `Exorcise` hoặc `Refuse` | **Thưởng:** `30` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

## 4. KIỂM TRA CÂN BẰNG PUZZLE, KINH TẾ & MẠCH CỐT TRUYỆN

### 4.1. Phân bổ hành động & 4 Món Lễ (Không có `do_khong_nguoi`)
- **Tiền Vàng & Nhang Đèn (`tien_vang`):** 1 khách (`n2_01`)
- **Quần Áo Giấy (`quan_ao_giay`):** 1 khách (`n2_06`)
- **Ngựa & Hình Nhân Giấy (`ngua_nha_giay`):** 1 khách (`n2_08`)
- **Đèn Hoa Đăng & Thẻ Đò (`hoa_dang_the_do`):** 2 khách (`n2_03`, `n2_09`)
- **Chỉ `Refuse` (`GuiltyLiar`):** 1 khách (`n2_05` Ông Cả Lân — cấm `Exorcise`)
- **`Exorcise` hoặc `Refuse` (`EvilSpirit`):** 4 khách (`n2_02`, `n2_04` – Chú Bảy giả, `n2_07`, `n2_10`)
- **Chiếc Đò Giấy Không Người (`do_khong_nguoi`):** `0` (ẩn hoàn toàn ở Đêm 2).

### 4.2. Cân bằng Kinh tế Hương Hỏa Đêm 2
- **Tổng thưởng cơ bản (10 khách):** `15 + 25 + 15 + 30 + 25 + 20 + 25 + 20 + 25 + 30 = 230 Hương Hỏa` (tối đa `+95` HH thưởng không dùng bùa, cộng thêm `+10` HH mỗi lần Trấn yểm đúng 4 ác linh = tối đa `+40` HH).
- Với bảng giá chế tạo giữa hai đêm đã đồng bộ (`KinhChieu/SoiBong: 30 HH`, `TroGao: 40 HH`, `EpKhai: 50 HH`, `TinhQuan: 70 HH`, `HoThan: 80 HH`; số lượt chế tạo ngẫu nhiên `0–3` bùa thường, `0–1` Hộ Thân/Tịnh Quán), lượng Hương Hỏa Đêm 2 đủ cho người chơi cân nhắc chế tạo bổ sung bộ bùa bước sang Đêm 3.
