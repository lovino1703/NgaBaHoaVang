# ĐÊM 2 (12/7 ÂM LỊCH) – MÙI BÙN SÔNG

> **Tài liệu Kịch bản & Giải đố Chuẩn hóa (Narrative & Puzzle Design)**  
> **Dự án:** Ngã Ba Hóa Vàng  
> **Bám sát:** `docs/GDD.md`, `RULES.md`, `docs/handoff/coder.md`, `docs/story/Night1_Customers.md`  
> **Trạng thái:** Bản chỉnh sửa lần 2 (chờ duyệt — đã áp dụng quy tắc lore mới về Chiếc Đò Giấy Không Người, bổ sung đủ mọi nhánh thoại và chuốt khẩu khí dân gian)

---

## 1. TỔNG QUAN ĐÊM 2

### 1.1. Thông số NightConfig (`NightConfig_02.asset`)
- **Đêm số:** `2` — **Ngày âm:** `12/7 Âm lịch` — **Tiêu đề:** `Mùi Bùn Sông`
- **Mục tiêu đêm (`nightObjectiveHint`):** Nâng độ khó quan sát; phân biệt dấu vết sông nước thật – giả (bùn ruộng vs bùn sông, vé đò mới vs vé đò rách 15 năm trước), làm quen **Bùa Tro Gạo**, nhận diện **Người sống nói dối (`GuiltyLiar`)** và gom mảnh ký ức đầu tiên về thảm kịch Bến Cũ.
- **Không khí / Thời tiết:** Mưa đêm nặng hạt hơn Đêm 1 (`rainIntensity = 0.45`), sương sông xanh rêu đặc quánh hơn, ánh đèn dầu hơi chập chờn.
- **Số lượng khách:** **10 vị khách** (không hiển thị bộ đếm số khách còn lại trên HUD).
- **Quy tắc Lore xuyên suốt (BẮT BUỘC):**
  1. **Chiếc Đò Giấy Không Người** ẩn hoàn toàn khỏi danh sách Giao Món Lễ ở Đêm 2 (chỉ xuất hiện Đêm 4 khi thủ phạm hỏi mượn).
  2. **Các vong linh thiện và ác linh KHÔNG biết rõ chi tiết về "Chiếc Đò Giấy Không Người", công dụng của nó hay bí mật Lễ Thế Mạng.** Họ chỉ có thể cảm nhận mơ hồ luồng âm khí/vía rất nặng hoặc khác lạ phát ra từ món đồ giấy đặt trong góc bàn. (Ngay cả tay thầy cúng thuê **Ông Cả Lân** — người sống — cũng chỉ được dặn qua loa đi dò xem *"món đồ giấy cổ ông cụ hay cất góc bàn"* còn đó không, hoàn toàn không biết tên thật hay công dụng).

### 1.2. Cơ cấu 10 vị khách (Tỷ lệ chuẩn đã chốt)
- **Người quen đầu ngõ (`RegularCustomer`):** `1/10` — **Chú Bảy** (`n2_04`) quay lại (đúng tỷ lệ thiểu số).
- **Khách lạ / Vãng lai người sống (`LivingNormal`):** `3/10` — **Bà Hợi** (`n2_01` – Red Herring bùn ruộng), **Anh Thiện** (`n2_03` – Red Herring lái đò Bến Trên), **Bà Lành** (`n2_08` – nói tránh vì tâm lý kiêng kỵ tháng Bảy).
- **Vong linh thiện vãng lai (`BenevolentSpirit`):** `2/10` — **Bé Tí** (`n2_06` – vong trẻ nhỏ đi lạc), **Ông Năm Chèo** (`n2_09` – vong nhân chứng Bến Dưới mang mảnh ký ức đêm bão 15 năm trước).
- **Người sống mang tội / Kẻ nói dối (`GuiltyLiar`):** `1/10` — **Ông Cả Lân** (`n2_05` – lần đầu giới thiệu nhóm khách này; người sống thật -> **chỉ được Từ chối, KHÔNG được Trấn yểm**).
- **Ác linh / Kẻ giả dạng (`EvilSpirit`):** `3/10` — **Cô Gái Che Ô Giấy** (`n2_02`), **Gã Hành Khách Lỡ Đò** (`n2_07`), **Khách Áo Vải Nâu** (`n2_10`).

### 1.3. Trạng thái 6 Lá Bùa tại Đêm 2
| Lá bùa (`TalismanType`) | Nhóm | Trạng thái Đêm 2 | Ghi chú sử dụng |
| :--- | :--- | :--- | :--- |
| **Bùa Kính Chiếu** (`KinhChieu`) | Soi | Đã mở (từ Đêm 1) | Soi trực tiếp vùng mờ trên chân dung hoặc vật phẩm đặt trên quầy. |
| **Bùa Soi Bóng** (`SoiBong`) | Soi | Đã mở (từ Đêm 1) | Phân biệt `Normal` (người sống / kẻ nói dối), `FaintSpirit` (vong thiện), `DistortedOrNone` (ác linh). |
| **Bùa Ép Khai** (`EpKhai`) | Ép khai | Đã mở (từ Đêm 1) | Buộc nói thật; hiệu quả với cả `GuiltyLiar` lẫn `EvilSpirit`, moi thêm manh mối cốt truyện. *(Giữ/mua dự phòng ít nhất 1 lá cho Đêm 4).* |
| **Bùa Tro Gạo** (`TroGao`) | Ép khai | **MỚI MỞ ĐÊM 2** | Rắc ngang quầy thử phản ứng: làm lộ sơ hở **Ác linh** (`troGaoExposesCustomer = true`); rắc nhầm lên **Người sống / Vong thiện / Kẻ nói dối người sống** bị phạt **-10 Hương Hỏa** (`troGaoScaresCustomer = true`). |
| **Bùa Hộ Thân** (`HoThan`) | Phòng thủ | **Chưa mở** (mở Đêm 3) | Không có ở lượt chơi thường Đêm 2 *(bùa dán dưới quầy, không dùng trực tiếp lên khách; tự cháy chặn `-1 Dương Khí` nếu đoán sai).* |
| **Bùa Tịnh Quán** (`TinhQuan`) | Phòng thủ | Mở ở **Cửa hàng cuối đêm** | `isInterNightOnly = true` — chỉ dùng giữa 2 đêm để hồi **+1 Dương Khí**, **không dùng trực tiếp lên khách**. |

### 1.4. Quy ước kỹ thuật cho nhánh thoại & Xem lại thoại
- **Tách riêng lời dẫn chuyện:** Mọi câu mô tả hành động/biến cố đặt ở dòng `DialogueLineData` riêng với `speakerName = ""` (*in nghiêng*), không trộn ngôi thứ 3 vào lời thoại nhân vật.
- **Đầy đủ 4 nhánh Kết quả cho mọi khách:** `Giao đúng món lễ`, `Giao sai món lễ`, `Từ chối / Tiễn khách`, `Trấn yểm` (riêng biệt cả nhánh Đúng lẫn nhánh Sai).
- **Xem lại thoại (`CustomerPortraitButton`):** Bấm vào chân dung khách ở pha `InspectAndDecide` sẽ hiển thị lại toàn bộ thoại đã nghe (`Intro` + `Ép Khai` / `Tro Gạo` nếu đã dùng); mỗi hồ sơ ghi rõ điểm nhấn cần đối chiếu.

### 1.5. Hội thoại mở đầu Đêm 2 (`nightIntroDialogues`)
1. `n2_intro_01` — **An:** "Đêm 12 tháng Bảy. Mưa ngoài ngõ nặng hạt hơn hẳn, mùi <color=#B83227>bùn sông tanh nồng</color> theo gió lùa thẳng qua khe cửa."
2. `n2_intro_02` — **An:** "Dưới đáy hộp bùa ông nội còn cất mấy gói <color=#E8C56E>Bùa Tro Gạo</color>. Sổ dặn rắc ngang quầy sẽ khiến <color=#B83227>ác linh</color> giật mình lộ tẩy, nhưng vãi nhầm lên người ngay hay vong hiền thì làm họ sợ hãi mà hao Hương Hỏa."

### 1.6. Các trang Sổ Hóa Vàng mới trong Đêm 2 (`LedgerEntrySO`)
| Asset / `entryId` | Tab (`LedgerTabType`) | Điều kiện mở | Tiêu đề & Nội dung tóm tắt |
| :--- | :--- | :--- | :--- |
| `Ledger_06_BuaTroGao.asset` (`sign_n2_trogao`) | `YinYangSigns` | Tự mở đầu Đêm 2 (`autoUnlockLedgerEntries`) | **Mẹo dùng Bùa Tro Gạo & Dấu vết sông nước:** Phân biệt bùn đất khô với bùn sông đen dính rong rêu; soi kỹ ngày tháng trên vé đò cũ. Bùa Tro Gạo chỉ vạch trần được **Ác linh / Kẻ giả dạng** — tuyệt đối không rắc lên người sống (kể cả kẻ nói dối người sống) hay vong linh thiện. Với kẻ nói dối là người sống, chỉ **Từ chối**, không được **Trấn yểm**. |
| `Ledger_07_DayNeoBiCat.asset` (`journal_n2_cut_rope`) | `JournalAndEvidence` | Mở sau khi xử lý đúng Khách #4 (**Chú Bảy**) | **Đoạn dây neo bị cắt đứt:** Chú Bảy kể lại lời đồn 15 năm trước — sáng sau đêm lật đò, dân chài vớt được đoạn dây neo bị <color=#B83227>cứa phẳng như vết dao</color>, không phải đứt do sóng bão. Có một kẻ sống sót đã lẳng lặng biến mất khỏi bến ngay trong đêm mưa ấy. |
| `Ledger_08_KyUcDemBao.asset` (`journal_n2_ferry_memory`) | `JournalAndEvidence` | Mở sau khi xử lý đúng Khách #9 (**Ông Năm Chèo**) | **Mảnh ký ức đêm bão 15 năm trước:** Ông Năm Chèo từng chứng kiến từ bờ đối diện: giữa tiếng kêu *"Đừng xô tôi!"*, ông nội của An lao xuống mép nước ôm một <color=#E8C56E>đứa bé bất tỉnh</color> chạy về tiệm, rồi thắp <color=#B83227>bảy ngọn nến đỏ</color> suốt đêm. *(Nếu đã dùng Bùa Ép Khai lên Ông Năm, người chơi còn biết thêm kẻ đứng mũi đò có <color=#B83227>vết sẹo rách dài trên cổ tay</color>).* |

---

## 2. BẢNG TỔNG HỢP NHANH 10 KHÁCH ĐÊM 2

| # | ID | Tên hiển thị | Loại khách (`CustomerType`) | Vật phẩm đặt quầy | Manh mối ẩn (`KinhChieu`) | Bóng (`SoiBong`) | Tro Gạo (`TroGao`) | Quyết định đúng | Thưởng (+Bonus) | Vai trò Puzzle / Lore |
| :-: | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :---: | :--- |
| 1 | `n2_01` | **Bà Hợi** (Bán rau chợ sớm) | `LivingNormal` | Tiền lẻ bọc lá chuối ướt mưa | Vết bùn ruộng khô + vụn lá cải + chỉ ngũ sắc (không tanh bùn sông) | `Normal` | Phạt `-10 HH` (hoảng sợ) | Giao **Tiền Vàng & Nhang Đèn** | `15` (+`5`) | **Red Herring #1:** Bùn đất thường ≠ bùn sông; giấu chuyện vấp gần miếu vì kiêng kỵ. |
| 2 | `n2_02` | **Cô Gái Che Ô Giấy** | `EvilSpirit` | Lược sừng gãy dính rong rêu xanh đen | Cổ tay trương nước trắng bệch, rong rêu bò dưới cổ áo | `DistortedOrNone` | **Lộ sơ hở** (bốc khói đen) | **Trấn yểm** hoặc **Từ chối** | `25` (+`10`) | **Bài test Tro Gạo:** Ác linh giả khách mua áo giấy, lỡ miệng bị hút bởi hơi lạnh góc bàn (đúng lore mới). |
| 3 | `n2_03` | **Anh Thiện** (Lái đò bến trên) | `LivingNormal` | Cuống vé đò ướt & tờ tiền ấm | Vé đò in ngày **12/7 năm nay**, tay chai dính dầu máy xuồng | `Normal` | Phạt `-10 HH` (bực/hoảng) | Giao **Đèn Hoa Đăng & Thẻ Đò** | `15` (+`10`) | **Red Herring #2:** Người sông nước thật! Thử sự tỉnh táo trước "mùi sông & vé đò". |
| 4 | `n2_04` | **Chú Bảy** (Hàng xóm) | `RegularCustomer` | Cặp lồng cháo nóng | Mẩu báo cũ 15 năm trước gấp trong túi áo | `Normal` | Phạt `-10 HH` (trách mắng) | **Từ chối / Tiễn khách** | `15` (+`5`) | **Người quen duy nhất:** Mở Ledger *Đoạn dây neo bị cắt đứt*; nhịp nghỉ cảm xúc. |
| 5 | `n2_05` | **Ông Cả Lân** (Thầy cúng lạ) | `GuiltyLiar` | Xấp tiền mới gập vội | Giấy nhắn thuê dò xem "món đồ giấy cổ góc bàn" còn không & phong bì tiền | `Normal` | Phạt `-10 HH` (làm ầm lên) | **Từ chối / Tiễn khách** *(Cấm Trấn yểm)* | `25` (+`10`) | **Giới thiệu `GuiltyLiar`:** Nói sai tục món lễ (đòi Ngựa Giấy để cầu siêu sông); tay sai người sống dò la tiệm. |
| 6 | `n2_06` | **Bé Tí** | `BenevolentSpirit` | Con diều giấy rách & viên bi ve lạnh | Cổ tay nhỏ tái nhợt đeo bùa bình an vải cũ (không oán khí) | `FaintSpirit` | Phạt `-10 HH` (khóc sợ) | Giao **Quần Áo Giấy** | `20` (+`10`) | **Vong thiện #1:** Cân bằng cảm xúc; cảnh báo có kẻ áo ướt đứng rình ngoài ngõ. |
| 7 | `n2_07` | **Gã Hành Khách Lỡ Đò** | `EvilSpirit` | Tờ vé đò cũ ố vàng rách góc | Con dấu vé ghi **15/7 — 15 năm trước** + kẽ móng tay nhét bùn đen | `DistortedOrNone` | **Lộ sơ hở** (bỏng cổ tay) | **Trấn yểm** hoặc **Từ chối** | `25` (+`10`) | **Ác linh #2 (Vé đò rách):** Đòi ra Bến Cũ bắt đò sớm (đã đóng 15 năm!). |
| 8 | `n2_08` | **Bà Lành** (Khách vãng lai) | `LivingNormal` | Gói muối trắng nhỏ & tiền lẻ | Giấy xuất viện gấp nhỏ của con trai vừa thoát nạn đuối nước | `Normal` | Phạt `-10 HH` (rơi muối) | Giao **Ngựa & Hình Nhân Giấy** | `20` (+`10`) | **Kiêng kỵ tháng Bảy:** Nói tránh "tạ lễ" thay vì "giải hạn" vì sợ ma sông nghe thấy. |
| 9 | `n2_09` | **Ông Năm Chèo** | `BenevolentSpirit` | Cúc áo đồng cũ ố xanh | Cúc đồng sạch không bùn thối, khắc chữ *Bến Dưới* | `FaintSpirit` | Phạt `-10 HH` (buồn lùi lại) | Giao **Đèn Hoa Đăng & Thẻ Đò** | `25` (+`10`) | **Vong thiện #2 (Lore chính):** Mở Ledger *Mảnh ký ức đêm bão*; Ép Khai hé lộ **vết sẹo cổ tay thủ phạm**. |
| 10 | `n2_10` | **Khách Áo Vải Nâu** ("Bạn cũ ông nội") | `EvilSpirit` | Tờ tiền cũ ẩm mốc bốc mùi tanh | Tờ tiền hóa **lá bèo mục & rong đen**; vệt bùn chảy ngược cổ áo | `DistortedOrNone` | **Lộ sơ hở** (nứt lớp da giả) | **Trấn yểm** hoặc **Từ chối** | `30` (+`10`) | **Boss mini cuối Đêm 2:** Ngụy trang lịch sự nhất; chỉ cảm nhận khí lạ góc bàn & báo trước đêm 13 có kẻ giả người quen (không lộ lễ thế mạng). |

---

## 3. HỒ SƠ CHI TIẾT 10 VỊ KHÁCH ĐÊM 2

> **Quy ước chung cho 2 lá bùa phòng thủ (`HoThan` & `TinhQuan`) trong toàn bộ Đêm 2:**
> - **Bùa Hộ Thân (`HoThan`):** Chưa mở khóa trong lượt chơi thường ở Đêm 2 (nhận thưởng Đêm 3). Đây là bùa dán sẵn dưới mặt quầy, **không dùng trực tiếp lên khách** — nếu đang kích hoạt, bùa tự cháy chặn 1 lần mất `-1 Dương Khí` khi chốt sai.
> - **Bùa Tịnh Quán (`TinhQuan`):** Chỉ dùng tại **Cửa hàng Hương Hỏa giữa 2 đêm** (`isInterNightOnly = true`) để hồi `+1 Dương Khí`, **không thể dùng lên khách** trong lúc tiếp chuyện.

---

### KHÁCH 1 (`n2_01`) — BÀ HỢI *(Bán rau chợ sớm)*
- **File SO đề xuất:** `N2_01_BaHoi.asset` | **Loại khách:** `LivingNormal` (Red Herring bùn ruộng)
- **Ngoại hình (`appearanceNote`):** Mặc áo bà ba tối màu, gấu quần dính bùn đất nâu đã khô vảy, trán lấm tấm mồ hôi vì chạy mưa, giọng gấp gáp mà chất phác.
- **Vật phẩm trên quầy:** **Tờ tiền lẻ bọc lá chuối** — Tiền ướt mưa, thoang thoảng mùi đất vườn với mùi rau cải sớm, hoàn toàn không có mùi tanh bùn sông.
- **Suy luận không cần bùa:** Dính **bùn đất khô** (không nhỏ nước đen, không tanh rong rêu), lá chuối còn tươi xanh, nhu cầu cúng đầu ngõ khớp `Tiền Vàng & Nhang Đèn`.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n2_01_clue` | `isOnCounterItem`: `false` (gấu áo & cổ tay)
  - `clueTitle`: **Bùn ruộng khô & chỉ ngũ sắc**
  - `clueDescription`: Gấu áo dính đất nâu khô lẫn vụn lá cải, cổ tay buộc sợi chỉ ngũ sắc cầu may — hoàn toàn là người sống làm vườn, không có âm khí.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Bác bán rau xin `Tiền Vàng & Nhang Đèn`, tự nhắc có chút bùn vườn, nói hơi ngập ngừng vì tháng Bảy kiêng nhắc chuyện vấp ngã gần miếu.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Bùn ruộng khô & chỉ ngũ sắc* — khẳng định 100% người sống, không dính bùn sông. |
| **Soi Bóng** | `Normal` — "Bóng bà cụ ôm thúng rau đổ rõ nét trên vách gỗ — hoàn toàn là người sống." |
| **Ép Khai** | Thú nhận sáng nay vấp ngã gần miếu cô hồn nên sợ xui, kiêng nói thẳng trong tháng Bảy (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Hoảng sợ đánh rơi tiền lẻ. |
| **Hộ Thân** | Chưa mở ở Đêm 2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Cửa hàng cuối đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n2_c1_01` — **Bà Hợi:** "Cháu ơi, gói vội cho bác một bộ <color=#E8C56E>Tiền Vàng & Nhang Đèn</color>! Mưa gió thế này mà lội ruộng cắt rau sớm lạnh buốt cả xương."
  - `n2_c1_02` — **Bà Hợi:** "Gấu quần dính ít bùn vườn cháu đừng chấp nhé. Bác mua về thắp nén hương... ừm, khấn các cụ đầu ngõ cho yên cái bụng thôi."
- **Ép Khai (`epKhaiDialogues`):**
  - `n2_c1_ep` — **Bà Hợi:** "Khụ... khói nhang gì sộc lên cay mũi thế cháu! Thôi bác nói thật: sáng nay bác vấp ngã ngay trước miếu cô hồn, tháng Bảy kiêng nói gở nên bác giấu, chỉ mua ít tiền vàng về thắp giải vía thôi."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n2_c1_tg` — **Bà Hợi:** "Ối giời ơi! Cháu vãi tro gạo lên người già đi chợ sớm làm gì thế này, bác có phải ma cỏ đâu!"
- **Các nhánh Kết quả:**
  - **Giao đúng (`tien_vang`):**
    - `n2_c1_ok` — **Bà Hợi:** "Bác cảm ơn cháu nhé. Đêm nay gió ngoài Bến Cũ đưa mùi bùn lên nặng lắm, cháu nhớ cài chặt cánh cửa sau."
  - **Giao sai món lễ:**
    - `n2_c1_fail` — **Bà Hợi:** "Ơ bác dặn mua tiền vàng nhang đèn mà cháu đưa nhầm thứ gì thế này? Thôi mưa nặng hạt rồi, bác đi về kẻo lỡ phiên chợ..."
  - **Từ chối / Tiễn khách (Sai):**
    - `n2_c1_ref` — **Bà Hợi:** "Cháu chê chân bác dính bùn nên không bán à? Tội nghiệp bác lặn lội tạt qua đây..."
  - **Trấn yểm (Sai):**
    - `n2_c1_exo_01` — **Bà Hợi:** "Á! Trời đất ơi, cháu đốt bùa dí vào mặt bác thế này thì chết mất vía còn gì!"
    - `n2_c1_exo_02` — *(Lời dẫn chuyện)*: *Bà Hợi ôm thúng chạy vội ra ngõ; lá bùa dùng nhầm lên người sống bùng ngược khói lạnh khiến An choáng váng.*

- **Quyết định đúng:** `ServeOffering` (`tien_vang`) | **Thưởng:** `15` HH (+`5` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 2 (`n2_02`) — CÔ GÁI CHE Ô GIẤY
- **File SO đề xuất:** `N2_02_CoGaiCheO.asset` | **Loại khách:** `EvilSpirit` (Bài thực hành Bùa Tro Gạo)
- **Ngoại hình (`appearanceNote`):** Mặc áo dài cũ ướt lũng thũng, cầm chiếc ô giấy dầu rách nghiêng thấp che khuất nửa mặt. Đứng bất động trước quầy, từ gấu áo nhỏ từng giọt nước đen sệt bốc mùi bùn sông tanh lợm.
- **Vật phẩm trên quầy:** **Chiếc lược sừng gãy** — Nằm giữa vũng nước đen loang mặt bàn, kẽ răng lược mắc đầy sợi rong rêu xanh đen lạnh buốt.
- **Suy luận không cần bùa:** Nước nhỏ từ áo đen đặc mùi tanh + lược dính rong rêu sông + lời thoại bất thường: mở miệng xin áo giấy nhưng mắt cứ dán chặt vào góc bàn tối, lỡ lời vì bị hút bởi hơi lạnh nặng vía ở đó. *(Đúng quy tắc lore mới: cô KHÔNG biết góc bàn có "Chiếc Đò Giấy Không Người", chỉ cảm nhận mơ hồ luồng khí nặng vía kỳ lạ).*
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n2_02_clue` | `isOnCounterItem`: `false` (dưới vành ô & cổ tay)
  - `clueTitle`: **Cổ tay trương nước & rong rêu**
  - `clueDescription`: Cổ tay sưng trắng bệch như ngâm nước lâu ngày, mấy sợi rong sông đen thẫm bám lấp ló dưới ống tay áo!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Giả mua `Quần Áo Giấy`, nhưng đặt lược dính rong rêu lên quầy và lỡ miệng nhắc hơi lạnh nặng vía từ góc bàn, hỏi áo giấy có che nổi nước sông ngấm vào xương không.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Cổ tay trương nước & rong rêu*, chuyển chân dung lộ nguyên hình. |
| **Soi Bóng** | `DistortedOrNone` — "Dưới ánh đèn dầu, trên vách chỉ hiện lên bóng đen kéo dài vặn vẹo như mớ rong nước — không hề có bóng chiếc ô!" |
| **Ép Khai** | Khò khè lộ nguyên hình ác linh đáy sông muốn kéo người xuống nằm thay (`useRevealedPortrait = true`). |
| **Tro Gạo** | `troGaoExposesCustomer = true`, `troGaoScaresCustomer = false` — Vạch tro bùng khói xám, cô giật bắn lùi lại, ô giấy nghiêng hẳn lộ gương mặt trắng bệch (`useRevealedPortrait = true`). |
| **Hộ Thân** | Chưa mở ở Đêm 2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu lỡ giao lễ).* |
| **Tịnh Quán** | Chỉ dùng ở Cửa hàng cuối đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n2_c2_01` — **Cô Gái Che Ô:** "Cậu chủ... mưa đêm ngấm buốt tận xương. Cậu bán cho tôi một bộ <color=#E8C56E>Quần Áo Giấy</color> thật dày được không?"
  - `n2_c2_02` — **Cô Gái Che Ô:** "Mà lạ thật... trong góc bàn tối kia cậu để thứ gì mà <color=#B83227>tỏa hơi lạnh nặng vía quá</color>? Đứng ngoài hiên gió thổi qua đã thấy kéo rút cả người lại..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n2_c2_ep` — **Cô Gái Che Ô:** "Khè... khói hương rát buốt cả cổ họng ta rồi! Áo giấy làm sao giữ nổi hơi ấm... ta cần <color=#B83227>một người sống</color> xuống đáy bến nằm thay ta cơ!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n2_c2_tg` — **Cô Gái Che Ô:** "Áaa! Tro gạo bỏng rát quá! Mày dám vạch ranh chặn lối ta vào tiệm à?!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — ác linh không được giao lễ).*
  - **Giao sai món lễ:**
    - `n2_c2_fail_01` — **Cô Gái Che Ô:** "Khà khà... đưa tay qua quầy rồi nhé... lạnh lắm, xuống sông với ta đi!"
    - `n2_c2_fail_02` — *(Lời dẫn chuyện)*: *Bàn tay trắng bệch nhớt bùn chộp thẳng vào cổ tay An, hơi lạnh đáy sông xộc thấu buồng phổi.*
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
- **Ngoại hình (`appearanceNote`):** Mặc áo mưa vải bạt đã cởi mũ, tóc ướt nước mưa, da rám nắng, vai rộng chắc nịch. Thoảng mùi nước sông quyện mùi dầu máy xuồng, hơi thở ấm đều.
- **Vật phẩm trên quầy:** **Cuống vé đò ướt & tờ tiền gấp gọn** — Tờ tiền thật còn ấm hơi tay, kẹp cùng xấp cuống vé đò mới in hơi nhòe nước mưa.
- **Suy luận không cần bùa:** Dễ khiến người chơi giật mình vì thấy *"áo ướt + mùi sông + vé đò"*! Nhưng quan sát kỹ: anh lái đò máy ở **Bến Trên** (bến đang chạy bình thường, khác Bến Cũ đã đóng 15 năm), có **mùi dầu máy**, tiền **ấm hơi tay**, và nhu cầu thả đèn cầu an khớp hoàn toàn `Đèn Hoa Đăng & Thẻ Đò`.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n2_03_clue` | `isOnCounterItem`: `true` (trên cuống vé đò đặt trên quầy)
  - `clueTitle`: **Cuống vé đò ngày 12/7 năm nay**
  - `clueDescription`: Mực dấu còn mới nguyên ghi rõ *"Đò ngang Bến Trên — 12/7"*, mép giấy dính ít dầu máy xuồng chứ không phải bùn đen hay rong rêu.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Lái đò máy Bến Trên, xin `Đèn Hoa Đăng & Thẻ Đò` thả đầu bến; kiêng nhắc khúc Bến Cũ vì đêm qua thấy đèn đỏ trôi ngược dòng.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi rõ *Cuống vé đò ngày 12/7 năm nay* — hóa giải hoàn toàn nghi ngờ Red Herring. |
| **Soi Bóng** | `Normal` — "Bóng người đàn ông vai rộng đổ thẳng và rõ nét lên vách gỗ — người sống hoàn toàn." |
| **Ép Khai** | Thú nhận khuya qua chạy xuồng ngang Bến Cũ thấy mấy ngọn đèn đỏ trôi ngược dòng nên sợ dựng tóc gáy (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Giật mình phủi áo, cáu kỉnh vì bị đối xử như tà ma. |
| **Hộ Thân** | Chưa mở ở Đêm 2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Cửa hàng cuối đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n2_c3_01` — **Anh Thiện:** "Chào chú em, anh chạy đò máy Bến Trên mới cặp bờ, người ướt lướt thướt cả. Lấy anh mấy bộ <color=#E8C56E>Đèn Hoa Đăng & Thẻ Đò</color>."
  - `n2_c3_02` — **Anh Thiện:** "Gần Rằm tháng Bảy rồi, mua thả đầu bến cầu sóng yên gió lặng. Mà đừng hỏi anh chuyện khúc <color=#B83227>Bến Cũ</color> dưới này nhé, cánh chạy đò đêm kiêng nhắc lắm..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n2_c3_ep` — **Anh Thiện:** "Ủa mùi hương gì làm đầu nhẹ tênh... Thú thật với chú em, khuya qua anh chạy xuồng ngang khúc Bến Cũ, thấy mấy <color=#B83227>ngọn đèn đỏ trôi ngược dòng nước</color>. Sợ dựng tóc gáy nên tối nay phải đi mua hoa đăng thả cầu an!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n2_c3_tg` — **Anh Thiện:** "Này chú em! Người sống sờ sờ chạy đò kiếm cơm chứ có phải ma sông đâu mà rắc tro gạo đuổi khách thế?!"
- **Các nhánh Kết quả:**
  - **Giao đúng (`hoa_dang_the_do`):**
    - `n2_c3_ok` — **Anh Thiện:** "Cảm ơn chú em nhé. Khuya nay nước sông dâng lạ lắm, có ai đứng ngoài bến gọi đò thì mặc kệ, đừng dại ra mở cửa."
  - **Giao sai món lễ:**
    - `n2_c3_fail` — **Anh Thiện:** "Khoan, cái này đâu phải đèn hoa đăng chú em? Thôi mưa to rồi, anh chạy về bến giữ xuồng kẻo trôi mất."
  - **Từ chối / Tiễn khách (Sai):**
    - `n2_c3_ref` — **Anh Thiện:** "Ơ sao không bán cho anh? Hay thấy áo mưa ướt nên chú tưởng anh là người cõi âm đấy à?"
  - **Trấn yểm (Sai):**
    - `n2_c3_exo_01` — **Anh Thiện:** "Ối! Chú cầm bùa đốt thẳng vào mặt anh thế à?! Lên cơn mê sảng rồi hay sao?!"
    - `n2_c3_exo_02` — *(Lời dẫn chuyện)*: *Anh Thiện tức tối quay lưng bước thẳng ra màn mưa; tàn bùa dùng sai người dương dội ngược lại khiến ngực An thắt lạnh.*

- **Quyết định đúng:** `ServeOffering` (`hoa_dang_the_do`) | **Thưởng:** `15` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 4 (`n2_04`) — CHÚ BẢY *(Hàng xóm đầu ngõ — Người quen duy nhất Đêm 2)*
- **File SO đề xuất:** `N2_04_ChuBay.asset` | **Loại khách:** `RegularCustomer` (Cốt truyện chính)
- **Ngoại hình (`appearanceNote`):** Khoác áo mưa bộ đội sờn vai, dáng vẻ ấm áp quen thuộc nhưng đôi mày chau lại đầy âu lo, tay xách cặp lồng giữ nhiệt bốc khói ấm.
- **Vật phẩm trên quầy:** **Cặp lồng cháo nóng** — Cháo hành nóng hổi thơm lừng chú Bảy mang sang cho An ăn đêm; chú không đến mua vàng mã.
- **Suy luận không cần bùa:** Khách quen ghé mang đồ ăn và kể chuyện cũ, **không mua hàng** -> theo Quy tắc #3 trong Sổ Hóa Vàng, chọn `Từ chối / Tiễn khách` lịch sự.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n2_04_clue` | `isOnCounterItem`: `false` (túi áo ngực chú Bảy)
  - `clueTitle`: **Mẩu giấy báo cắt cũ**
  - `clueDescription`: Mẩu tin địa phương đã ố vàng từ 15 năm trước về *"Vụ lật đò đêm bão Rằm tháng Bảy tại Bến Cũ"* — chú Bảy vẫn cất giữ vì nghi chuyện năm xưa chưa yên.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Chú Bảy không mua vàng mã -> chọn `Từ chối / Tiễn khách`. Manh mối chính: **đoạn dây neo bị cứa phẳng như vết dao** và có một kẻ sống sót lặng lẽ bỏ trốn ngay đêm bão.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi thấy *Mẩu giấy báo cắt cũ* trong túi áo — xác nhận chú thực lòng lo lắng cho hai ông cháu. |
| **Soi Bóng** | `Normal` — "Bóng chú Bảy rõ nét, ấm áp đổ lên vách gỗ." |
| **Ép Khai** | Nhớ thêm chi tiết đắt giá: đêm sau vụ lật đò, ông nội từng cãi nhau dữ dội với một gã mặc áo mưa tối màu ngay trước cổng tiệm (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Chú giật mình suýt đánh đổ cặp lồng cháo, trách nhẹ An. |
| **Hộ Thân** | Chưa mở ở Đêm 2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu giao lễ hoặc Trấn yểm nhầm).* |
| **Tịnh Quán** | Chỉ dùng ở Cửa hàng cuối đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n2_c4_01` — **Chú Bảy:** "An ơi, chú nấu nồi cháo hành mang sang cho cháu ăn đỡ lạnh bụng. Chú không mua vàng mã đâu, tiện ghé kể cháu nghe chuyện cũ mà mấy hôm nay chú cứ bứt rứt mãi."
  - `n2_c4_02` — **Chú Bảy:** "Vụ lật đò <color=#B83227>15 năm trước</color> chẳng phải tai nạn thường đâu cháu... Sáng hôm ấy dân chài vớt được <color=#B83227>đoạn dây neo bị cứa phẳng như vết dao</color>, còn một kẻ sống sót thì lẳng lặng biệt tăm ngay trong đêm bão. Cháu ăn cho nóng rồi tiễn chú về kẻo mưa to."
- **Ép Khai (`epKhaiDialogues`):**
  - `n2_c4_ep` — **Chú Bảy:** "Khụ... mùi hương gì hăng thế cháu? À, nhắc mới nhớ! Đêm sau vụ lật đò ấy, chú từng thấy ông mày <color=#B83227>cãi nhau gay gắt với một gã mặc áo mưa tối màu</color> ngay trước cổng tiệm này, rồi từ bận đó ông mày đóng tiệt cửa bến luôn."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n2_c4_tg` — **Chú Bảy:** "Úi giời ơi thằng An! Chú mang cháo sang cho mày ăn mà mày rắc tro gạo như đuổi tà thế hả?!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — chú Bảy không mua hàng; giao bất kỳ lễ nào đều tính là Giao sai).*
  - **Giao sai món lễ:**
    - `n2_c4_fail` — **Chú Bảy:** "Ơ chú đã bảo chú mang cháo sang chứ có mua vàng mã đâu? Cháu cất đi kẻo ướt, đêm nay trông cháu mệt lắm rồi đấy..."
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n2_c4_ref` — **Chú Bảy:** "Ừ, chú về nhé. Đêm nay gặp <color=#E8C56E>khách lạ ăn nói dẻo mỏ</color> thì cháu cũng phải dè chừng, đừng tin vội!"
  - **Trấn yểm (Sai):**
    - `n2_c4_exo_01` — **Chú Bảy:** "Trời đất ơi An! Cháu đốt bùa trấn luôn cả chú Bảy à?! Mày bị làm sao thế hả?!"
    - `n2_c4_exo_02` — *(Lời dẫn chuyện)*: *Chú Bảy hoảng hốt lùi vội ra bậc cửa; lá bùa phạm người sống dội ngược hơi lạnh làm ngọn nến trên quầy chao đảo.*

- **Quyết định đúng:** `Refuse` | **Thưởng:** `15` HH (+`5` không bùa) | **Phạt sai:** `-1` Dương Khí.
- **Mở khóa Sổ Hóa Vàng:** `Ledger_07_DayNeoBiCat.asset` (`journal_n2_cut_rope`).

---

### KHÁCH 5 (`n2_05`) — ÔNG CẢ LÂN *(Thầy cúng lạ mặt)*
- **File SO đề xuất:** `N2_05_OngCaLan.asset` | **Loại khách:** `GuiltyLiar` (Người sống mang tội / Kẻ nói dối — **Lần đầu xuất hiện**)
- **Ngoại hình (`appearanceNote`):** Mặc áo the sẫm gọn gàng, tay mân mê chuỗi hạt gỗ mới bóng loáng, miệng cười đạo mạo nhưng ánh mắt liên tục liếc xéo sang góc bàn tối.
- **Vật phẩm trên quầy:** **Xấp tiền mới cứng gập vội** — Tiền thật khô ráo, không hề ướt mưa nhưng nồng mùi nước hoa rẻ tiền; đặt tiền xuống rồi lại ngượng ngập giữ mép tiền như chỉ làm bộ mua hàng.
- **Suy luận không cần bùa (2 mâu thuẫn rõ rệt):**
  1. **Sai luật Sổ Hóa Vàng:** Tự xưng thầy cúng nhưng đòi mua `Ngựa & Hình Nhân Giấy` để *"cầu siêu cho vong sông nước"* — trong khi Sổ Hóa Vàng ghi rõ: cầu siêu sông nước phải dùng `Đèn Hoa Đăng & Thẻ Đò`, còn `Ngựa & Hình Nhân` dùng cho lễ tạ / giải hạn!
  2. **Mâu thuẫn thái độ:** Nhận vơ quen ông nội để xin ngó thử *"món đồ giấy cổ ông cụ hay cất trên góc bàn"*. *(Lưu ý lore mới: kể cả tay thầy cúng người sống này cũng chỉ được thuê dò xem món đồ giấy cổ còn trên bàn không, hoàn toàn không biết tên thật "Chiếc Đò Giấy Không Người" hay công dụng).*
  3. **Quan trọng:** Hắn là **người sống** (hơi ấm bình thường, không mùi bùn sông, bóng bình thường) -> **CHỈ ĐƯỢC `Refuse` (Từ chối)**, nếu chọn `Exorcise` (Trấn yểm) lên người sống sẽ bị phạt `-1 Dương Khí`!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n2_05_clue` | `isOnCounterItem`: `false` (kẹp trong ống tay áo rộng)
  - `clueTitle`: **Giấy nhắn thuê dò la tiệm**
  - `clueDescription`: Mảnh giấy viết vội nhét trong tay áo: *"Qua tiệm Ngã Ba xem thằng cháu còn để món đồ giấy cổ trên góc bàn không, đừng để lộ mặt ta."* — Kèm một phong bì tiền công mới tinh!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Tự xưng thầy cúng nhưng đòi sai món lễ (`Ngựa & Hình Nhân` để cầu siêu sông), lại dò hỏi món đồ giấy cổ góc bàn; là **người sống** nên chỉ `Từ chối`, cấm `Trấn yểm`.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Giấy nhắn thuê dò la tiệm* — vạch trần hoàn toàn mục đích giả thầy cúng! |
| **Soi Bóng** | `Normal` — "Bóng người đàn ông đổ rõ nét bình thường — đây là **người sống**, không phải ma quỷ!" *(Gợi ý quan trọng để tránh dùng nhầm Trấn yểm).* |
| **Ép Khai** | Toát mồ hôi thú nhận có gã đàn ông giấu mặt thuê tới dò xem món đồ giấy cổ còn trên bàn không và thử xem An có thuộc luật tiệm không (`useRevealedPortrait = true`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Vì là người sống nên tro gạo không đốt bỏng hắn; hắn làm ầm lên chửi An vô lễ. |
| **Hộ Thân** | Chưa mở ở Đêm 2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu bán lễ hoặc Trấn yểm người sống).* |
| **Tịnh Quán** | Chỉ dùng ở Cửa hàng cuối đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n2_c5_01` — **Ông Cả Lân:** "Chào cậu trẻ. Tôi là thầy cúng quen với ông cụ nhà cậu, nay ghé lấy gấp bộ <color=#E8C56E>Ngựa & Hình Nhân Giấy</color> về <color=#B83227>cầu siêu cho vong ngoài sông</color>."
  - `n2_c5_02` — **Ông Cả Lân:** "À, ông cụ trước lúc đi có dặn tôi ngó qua... <color=#B83227>món đồ giấy cổ ông ấy hay cất trên góc bàn</color> kia vẫn còn nguyên vẹn chứ cậu?"
- **Ép Khai (`epKhaiDialogues`):**
  - `n2_c5_ep` — **Ông Cả Lân:** "Khụ... mùi nhang gì mà đầu tôi cứ ong ong thế này! Thôi tôi nhận, tôi chẳng phải thầy cúng gì cả! Có <color=#B83227>một gã đàn ông giấu mặt</color> trả tiền thuê tôi sang xem cậu còn giữ món đồ giấy cổ góc bàn không, tiện thử xem cậu có rành luật tiệm không thôi!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n2_c5_tg` — **Ông Cả Lân:** "Này! Cậu rắc tro gạo bẩn hết áo the của tôi rồi! Tôi là người sống đàng hoàng, buôn bán kiểu gì mà mất dạy thế hả?!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — kẻ nói dối dò la tiệm không được bán lễ).*
  - **Giao sai món lễ:**
    - `n2_c5_fail_01` — **Ông Cả Lân:** "Chà, bán tuốt thế này thì đúng là tay mơ chẳng thuộc luật tiệm rồi. Ta về báo lại cho người kia yên tâm đây!"
    - `n2_c5_fail_02` — *(Lời dẫn chuyện)*: *Ông Cả Lân cười khẩy nhét vội gói hàng vào áo rồi biến mất ngoài ngõ; An giật mình nhận ra mình vừa để lộ sơ hở cho kẻ xấu.*
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n2_c5_ref` — **Ông Cả Lân:** "Hừ... thằng nhóc này cũng tinh ranh phết đấy. Không bán thì thôi, để xem cậu còn ngồi vững ở cái quầy này được mấy đêm nữa!"
  - **Trấn yểm (Sai — phạm luật đánh người sống):**
    - `n2_c5_exo_01` — **Ông Cả Lân:** "Á! Đồ điên, mày dám đốt bùa trấn yểm thẳng vào mặt người sống à?! Tao báo cả làng biết bây giờ!"
    - `n2_c5_exo_02` — *(Lời dẫn chuyện)*: *Lá bùa trấn yểm dùng sai lên người dương lập tức phản phệ, một luồng khí lạnh đánh ngược lại làm ngực An nhói buốt.*

- **Quyết định đúng:** `Refuse` *(KHÔNG chấp nhận `Exorcise`)* | **Thưởng:** `25` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 6 (`n2_06`) — BÉ TÍ *(Vong linh trẻ nhỏ đi lạc)*
- **File SO đề xuất:** `N2_06_BeTi.asset` | **Loại khách:** `BenevolentSpirit` (Vong linh thiện vãng lai)
- **Ngoại hình (`appearanceNote`):** Cậu bé chừng 7–8 tuổi mặc áo cộc vải thô bạc màu, da tái nhợt, chân đất đứng nhón bên mép quầy không phát ra tiếng động, đôi mắt tròn hiền lành.
- **Vật phẩm trên quầy:** **Con diều giấy rách & viên bi ve lạnh** — Viên bi trong veo mát lạnh như sương mai, sạch sẽ, không chút mùi bùn tanh hay sát khí.
- **Suy luận không cần bùa:** Hội tụ đủ dấu hiệu vong linh thiện (lạnh nhẹ nhưng sạch sẽ, không mùi bùn, giọng ngây thơ nhất quán), cần `Quần Áo Giấy (Áo Binh)`.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n2_06_clue` | `isOnCounterItem`: `false` (trên cổ cậu bé)
  - `clueTitle`: **Túi bùa bình an vải cũ**
  - `clueDescription`: Dưới cổ áo sờn có sợi dây đỏ treo chiếc túi bùa vải mẹ khâu cho từ nhỏ — một vong linh trẻ thơ mất vì bệnh, hoàn toàn vô hại.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Vong trẻ nhỏ hiền lành xin `Quần Áo Giấy`, trả bằng viên bi ve lạnh sạch sẽ; cảnh báo ngoài ngõ có mấy chú áo ướt mùi tanh đang rình cửa tiệm.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi thấy *Túi bùa bình an vải cũ* — khẳng định vong linh trẻ nhỏ vô hại. |
| **Soi Bóng** | `FaintSpirit` — "Bóng cậu bé nhỏ xíu, mờ nhạt trong veo như làn sương sớm — Vong linh thiện." |
| **Ép Khai** | Khẽ mếu kể bị sốt mất từ lâu, đi lạc tìm mẹ; dặn An coi chừng kẻ cầm vé đò cũ rách ngoài ngõ (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Ôm chặt con diều lùi lại bật khóc sợ hãi. |
| **Hộ Thân** | Chưa mở ở Đêm 2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Cửa hàng cuối đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n2_c6_01` — **Bé Tí:** "Anh ơi... gió tháng Bảy lạnh quá, áo em mỏng te rồi. Anh hóa cho em một bộ <color=#E8C56E>Quần Áo Giấy</color> được không ạ?"
  - `n2_c6_02` — **Bé Tí:** "Em chỉ còn mỗi viên bi này thôi... Nãy đứng đầu ngõ em sợ quá, mấy chú áo ướt mùi tanh cứ đứng lù lù ngó vào đèn nhà anh."
- **Ép Khai (`epKhaiDialogues`):**
  - `n2_c6_ep` — **Bé Tí:** "Hức... em không nói dối đâu anh ơi! Em bị sốt mất lâu rồi, chỉ đi lạc tìm mẹ thôi... Anh đừng mở cửa cho chú nào cầm <color=#B83227>tờ vé đò rách</color> nhé..."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n2_c6_tg` — **Bé Tí:** "Á... cay mắt quá! Anh ơi em ngoan mà, đừng vãi tro đuổi em đi..."
- **Các nhánh Kết quả:**
  - **Giao đúng (`quan_ao_giay`):**
    - `n2_c6_ok` — **Bé Tí:** "Áo ấm quá, em cảm ơn anh nhiều ạ! Mà góc bàn kia có <color=#B83227>thứ gì hơi lạ lạ</color>, em đứng gần cứ thấy lạnh sống lưng... Em chạy đi tìm mẹ đây!"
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
- **File SO đề xuất:** `N2_07_GaHanhKhach.asset` | **Loại khách:** `EvilSpirit` (Ác linh ngụy trang bằng **Vé đò rách & Bùn sông**)
- **Ngoại hình (`appearanceNote`):** Mặc áo sơ mi nhàu màu xám mốc, dáng đứng ngay ngắn lịch sự hơn ác linh Đêm 1, xách chiếc túi vải sờn ướt đáy. Giọng nói đều đều, hơi vọng như vọng từ đáy giếng, gấu quần thoảng mùi bùn sông tanh.
- **Vật phẩm trên quầy:** **Tờ vé đò cũ ố vàng rách góc** — Giấy vé đã mục mềm vì ngâm nước, chữ mực nhòe khó đọc bằng mắt thường, đặt cạnh mấy đồng xu mốc xanh.
- **Suy luận không cần bùa:** Hắn bảo mua đèn soi đường ra **Bến Cũ sau lưng tiệm để bắt chuyến đò sớm** — nhưng từ Đêm 1 Chú Bảy đã khẳng định **Bến Cũ đóng cửa bỏ hoang suốt 15 năm nay!** Cộng thêm tờ vé đò rách mục ngâm nước và mùi bùn tanh từ gấu quần -> chắc chắn là Ác linh giả dạng.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n2_07_clue` | `isOnCounterItem`: `true` (trên tờ vé đò rách đặt trên quầy)
  - `clueTitle`: **Dấu vé đò 15 năm trước & kẽ tay dính bùn**
  - `clueDescription`: Dưới ánh Kính Chiếu, con dấu mờ trên vé đò hiện rõ ngày <color=#B83227>15/7 của 15 năm trước</color>! Cả mười kẽ móng tay hắn còn nhét đầy bùn sông đen kịt!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Giả người lỡ xe đò mua `Đèn Hoa Đăng & Thẻ Đò`, nhưng lại nói đi ra **Bến Cũ sau tiệm** bắt đò sớm (bến đã đóng 15 năm!), đặt vé đò cũ mục rách lên quầy.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Dấu vé đò 15 năm trước & kẽ tay dính bùn*, chuyển chân dung lộ nguyên hình. |
| **Soi Bóng** | `DistortedOrNone` — "Bóng trên vách tiệm gập gãy phần cổ một cách kỳ dị, hai bàn tay dài ngoẵng như đang cào vào mặt nước!" |
| **Ép Khai** | Đổi giọng khàn đặc thú nhận Bến Cũ đóng 15 năm rồi nhưng chuyến đò đêm vẫn thiếu người sống chèo thay (`useRevealedPortrait = true`). |
| **Tro Gạo** | `troGaoExposesCustomer = true`, `troGaoScaresCustomer = false` — Hạt gạo vừa chạm cổ tay đã xèo khói đen, hắn rít lên lộ đôi mắt đục ngầu (`useRevealedPortrait = true`). |
| **Hộ Thân** | Chưa mở ở Đêm 2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu lỡ giao lễ).* |
| **Tịnh Quán** | Chỉ dùng ở Cửa hàng cuối đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n2_c7_01` — **Gã Hành Khách:** "Chào cậu, tôi lỡ chuyến xe đêm nên phải cuốc bộ tới đây. Bán cho tôi một bộ <color=#E8C56E>Đèn Hoa Đăng & Thẻ Đò</color>."
  - `n2_c7_02` — **Gã Hành Khách:** "Đêm tối mịt mù, tôi cần ngọn đèn soi lối ra <color=#B83227>Bến Cũ sau lưng tiệm</color> bắt chuyến đò sớm kẻo trễ hẹn..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n2_c7_ep` — **Gã Hành Khách:** "Khò khè... ngươi đốt thứ hương chết tiệt gì rát thế?! Phải, <color=#B83227>Bến Cũ đóng 15 năm rồi</color>... nhưng dưới sông vẫn thiếu một mạng người sống xuống chèo thay ta đấy!"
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
- **File SO đề xuất:** `N2_08_BaLanh.asset` | **Loại khách:** `LivingNormal` (Người sống nói dối vì tâm lý kiêng kỵ tháng Bảy)
- **Ngoại hình (`appearanceNote`):** Bà cụ tóc bạc búi gọn, khoác áo len mỏng sờn tay, ánh mắt bồn chồn lo lắng, hai bàn tay đan chặt vào nhau hơi run nhưng ấm hơi người.
- **Vật phẩm trên quầy:** **Gói muối trắng nhỏ & tiền lẻ** — Dân quê hay bỏ túi gói muối trắng khi đi đêm tháng Bảy để trừ vía xấu; tiền giấy khô ráo, ấm hơi tay.
- **Suy luận không cần bùa:** Bà nói tránh mua `Ngựa & Hình Nhân Giấy` để *"cúng tạ lễ cho êm nhà"* (hơi ngập ngừng dễ khiến người chơi nghi là `GuiltyLiar` giống Ông Cả Lân #5). Tuy nhiên:
  - Bà cầm **gói muối trắng trừ tà** (ác linh không thể cầm muối!), tiền ấm, không dò hỏi ông nội hay liếc góc bàn.
  - Sổ Hóa Vàng ghi `Ngựa & Hình Nhân Giấy` dùng cho **lễ tạ / cúng giải hạn / cầu bình an** -> hoàn toàn khớp món lễ bà xin mua!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n2_08_clue` | `isOnCounterItem`: `false` (tờ giấy gấp nhỏ kẹp trong lòng bàn tay bà)
  - `clueTitle`: **Giấy xuất viện gấp nhỏ**
  - `clueDescription`: Tờ giấy bệnh viện huyện ghi tên con trai bà vừa thoát nạn suýt đuối nước hôm qua — bà sợ nói thẳng chữ *"hạn sông nước"* đêm tháng Bảy sẽ bị ma sông nghe thấy nên mới nói tránh!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Bà cụ mang gói muối trắng, xin `Ngựa & Hình Nhân Giấy` cúng tạ lễ; thái độ dè dặt là do tâm lý kiêng kỵ tháng Cô Hồn chứ không mâu thuẫn luật lễ.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi thấy *Giấy xuất viện gấp nhỏ* — giải thích trọn vẹn lý do bà nói quanh co. |
| **Soi Bóng** | `Normal` — "Bóng bà cụ nhỏ nhắn đổ rõ nét và đều đặn lên vách tiệm." |
| **Ép Khai** | Rơm rớm nước mắt thú nhận con trai vừa suýt chết đuối ở khúc sông dưới, sợ nói to ma sông nghe thấy nên giấu (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Giật mình làm rơi gói muối trắng, hoảng vía. |
| **Hộ Thân** | Chưa mở ở Đêm 2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Cửa hàng cuối đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n2_c8_01` — **Bà Lành:** "Cháu ơi, bán cho bác bộ <color=#E8C56E>Ngựa & Hình Nhân Giấy</color> nhé. Bác... bác mua về làm mâm tạ lễ cho trong nhà êm ấm thôi, chẳng có chuyện gì đâu..."
  - `n2_c8_02` — **Bà Lành:** "Cháu gói kín giùm bác, đừng hỏi han gì nhiều nhé. Đêm tháng Bảy nói to chuyện nhà bác sợ lắm..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n2_c8_ep` — **Bà Lành:** "Chết thật, mùi hương gì mà bác lại lỡ miệng... Thằng con trai bác hôm qua suýt chết đuối ngoài khúc sông dưới. Các cụ dặn tháng Cô Hồn kiêng nhắc chữ <color=#B83227>giải hạn sông nước</color>, sợ dưới sông nghe thấy lại đòi mạng nên bác mới giấu cháu đấy!"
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
    - `n2_c8_exo_02` — *(Lời dẫn chuyện)*: *Bà Lành run rẩy vội bước khỏi hiên nhà; lá bùa phạm người dương dội ngược khói lạnh khiến An nhói ngực.*

- **Quyết định đúng:** `ServeOffering` (`ngua_nha_giay`) | **Thưởng:** `20` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 9 (`n2_09`) — ÔNG NĂM CHÈO *(Vong linh nhân chứng Bến Dưới — Cốt truyện chính)*
- **File SO đề xuất:** `N2_09_OngNamCheo.asset` | **Loại khách:** `BenevolentSpirit` (Vong linh thiện mang mảnh ký ức chuyến đò 15 năm trước)
- **Ngoại hình (`appearanceNote`):** Ông lão gầy gò mặc áo nâu bạc màu, tay nắm mái chèo tre cũ đã mòn nhẵn, da tái xanh nhè nhẹ nhưng ánh mắt hiền từ, trầm buồn. Không có mùi bùn thối, chỉ thoảng hơi sương mát lạnh.
- **Vật phẩm trên quầy:** **Chiếc cúc áo đồng ố xanh** — Mát lạnh như sương đêm, mặt cúc sạch sẽ không dính bùn đen hay rong rêu.
- **Suy luận không cần bùa:** Hội tụ đủ dấu hiệu **Vong linh thiện** trong Sổ Hóa Vàng (da tái, lạnh nhẹ thanh sạch, không mùi bùn tanh, lời kể chân thành nhất quán) và xin `Đèn Hoa Đăng & Thẻ Đò` để soi đường xuôi dòng trước Rằm. *(Đúng quy tắc lore mới: ông là nhân chứng từ bờ đối diện 15 năm trước, hoàn toàn không biết Chiếc Đò Giấy Không Người là gì).*
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n2_09_clue` | `isOnCounterItem`: `true` (trên chiếc cúc áo đồng đặt trên quầy)
  - `clueTitle`: **Cúc đồng khắc chữ "Bến Dưới"**
  - `clueDescription`: Chiếc cúc đồng sạch bóng không dính bùn sông, mặt sau khắc hai chữ *"Bến Dưới"* — ông mất vì tuổi già nhiều năm trước, không phải ác linh hay nạn nhân chìm đò.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Vong thiện Bến Dưới xin `Đèn Hoa Đăng & Thẻ Đò`. Manh mối chính: đêm bão 15 năm trước có tiếng kêu *"Đừng xô tôi!"*, ông nội ôm một **đứa bé bất tỉnh** chạy về tiệm rồi thắp **7 ngọn nến đỏ**; nếu đã dùng `Ép Khai`, nhớ kỹ chi tiết **vết sẹo rách dài trên cổ tay** của kẻ cắt dây!

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi thấy *Cúc đồng khắc chữ "Bến Dưới"* — xác nhận vong linh hiền lành từ bờ đối diện. |
| **Soi Bóng** | `FaintSpirit` — "Bóng ông lão cầm mái chèo mờ dịu như nét mực loang trong sương — Vong linh thiện." |
| **Ép Khai** | **Manh mối vàng cho Đêm 4!** Giữa làn khói hương, ông nhớ rõ khoảnh khắc chớp lóe trên mũi đò năm xưa: kẻ vung dao cứa dây bị dây quật rách tay, để lại **vết sẹo rách dài trên cổ tay** (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Ông Năm khẽ lùi lại, nét mặt buồn bã. |
| **Hộ Thân** | Chưa mở ở Đêm 2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Cửa hàng cuối đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n2_c9_01` — **Ông Năm Chèo:** "Cháu là cháu ông cụ tiệm Ngã Ba phải không? Lớn nhanh quá... Lão ở Bến Dưới ghé xin cháu hóa giúp một bộ <color=#E8C56E>Đèn Hoa Đăng & Thẻ Đò</color> để kịp xuôi dòng trước Rằm."
  - `n2_c9_02` — **Ông Năm Chèo:** "Đêm bão <color=#B83227>15 năm trước</color>, lão đứng bên bờ kia nghe rõ tiếng ai thét *'Đừng xô tôi!'* rồi dây đò đứt phựt... Lát sau thấy ông nội cháu lao xuống mép nước, ôm một <color=#E8C56E>đứa bé bất tỉnh</color> chạy thục mạng về phía tiệm này."
- **Ép Khai (`epKhaiDialogues`):**
  - `n2_c9_ep` — **Ông Năm Chèo:** "Hương này ấm quá, chuyện cũ tự dưng hiện mồn một... Lúc chớp lóe trắng cả mặt sông, lão thấy gã đứng trên mũi đò vung dao cứa dây, bị sợi thừng căng quá quật rách toạc, để lại một <color=#B83227>vết sẹo dài ngay cổ tay</color>. Cháu nhớ mặt mũi vết sẹo ấy mà đề phòng nhé."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n2_c9_tg` — **Ông Năm Chèo:** "Chao ôi... lão chỉ ghé gửi lại lời thật cho cháu ông bạn cũ thôi mà, sao cháu lại rắc tro gạo đuổi lão..."
- **Các nhánh Kết quả:**
  - **Giao đúng (`hoa_dang_the_do`):**
    - `n2_c9_ok` — **Ông Năm Chèo:** "Đa tạ cháu nhỏ, ngọn đèn ấm quá. Đêm bão năm ấy, ôm đứa bé về xong ông nội cháu đã thắp <color=#B83227>bảy ngọn nến đỏ</color> suốt tới sáng... Trong góc tiệm nhà cháu giờ vẫn còn <color=#B83227>hơi hướng nặng vía từ dạo đó</color>, cháu ráng tìm hiểu xem ông đã đánh đổi thứ gì nhé."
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
- **File SO đề xuất:** `N2_10_KhachAoNau.asset` | **Loại khách:** `EvilSpirit` (Ác linh ngụy trang tinh vi nhất Đêm 2)
- **Ngoại hình (`appearanceNote`):** Dáng vẻ điềm đạm như một ông chú trung niên mặc áo vải nâu cài cúc kín cổ, nụ cười cứng đờ bất động, ánh mắt không hề chớp. Khi hắn bước sát quầy, ngọn đèn dầu vụt tối đi một nhịp và gió lạnh thốc vào.
- **Vật phẩm trên quầy:** **Tờ tiền cũ ẩm mốc** — Mép giấy đen xỉn, đặt xuống mặt bàn để lại vệt nước nhớt lạnh buốt và mùi bùn sông nồng nặc dù thoạt nhìn giống tờ tiền thật.
- **Suy luận không cần bùa:** Ngụy trang ăn nói cực kỳ lịch sự để đánh lừa người chơi đã mệt vào cuối đêm! Nhưng vẫn có 3 sơ hở rõ ràng:
  1. Tờ tiền ẩm mốc để lại **vệt nước nhớt & mùi bùn sông nồng nặc**.
  2. Đèn dầu **vụt tối đi**, nụ cười cứng đờ không hề chớp mắt.
  3. Lời nói lỡ miệng đầy sát khí: dò hỏi xem An đã đọc trang cuối Sổ Hóa Vàng chưa và buông câu *"mấy hôm nữa tiệm này chẳng đổi chủ"*.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n2_10_clue` | `isOnCounterItem`: `true` (trên tờ tiền đặt trên quầy — đồng thời lộ rõ trên cổ áo)
  - `clueTitle`: **Tiền giả hóa lá bèo mục & rong đen**
  - `clueDescription`: Dưới ánh Kính Chiếu, tờ tiền trên quầy lập tức hiện nguyên hình là <color=#B83227>mẩu lá bèo mục bọc rong sông đen kịt</color>! Dọc cổ áo cài kín của hắn còn rỉ ra dòng nước bùn đen chảy ngược lên cằm!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Mạo danh bạn đánh cờ của ông nội xin mua `Tiền Vàng & Nhang Đèn`, nhưng tờ tiền ẩm mốc bốc mùi bùn sông, đèn dầu vụt tối và buông lời *"tiệm này sắp đổi chủ"*. *(Đúng quy tắc lore mới: ác linh KHÔNG biết tên Chiếc Đò hay bí mật Lễ Thế Mạng — chỉ cảm nhận luồng khí mạnh từ góc bàn và báo trước đêm mai sẽ có kẻ mượn dáng "người quen" tới gõ cửa).*

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Tiền giả hóa lá bèo mục & rong đen*, chân dung chuyển sang nguyên hình rợn người. |
| **Soi Bóng** | `DistortedOrNone` — "Trên vách tường hiện ra một **bóng người treo ngược đầu**, đôi cánh tay đen kéo dài vươn thẳng về phía góc bàn tối nơi tỏa ra luồng khí lạ!" |
| **Ép Khai** | Giọng biến dạng thành nhiều tiếng nói chồng lên nhau — thừa nhận đánh hơi thấy tiệm vắng hơi ông cụ và rào trước về **đêm 13** (`useRevealedPortrait = true`). |
| **Tro Gạo** | `troGaoExposesCustomer = true`, `troGaoScaresCustomer = false` — Vạch tro nổ lép bép tia lửa đỏ, lớp da mặt phẳng phiu của hắn nứt toác lộ lớp bùn đen đặc (`useRevealedPortrait = true`). |
| **Hộ Thân** | Chưa mở ở Đêm 2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu lỡ giao lễ).* |
| **Tịnh Quán** | Chỉ dùng ở Cửa hàng cuối đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n2_c10_01` — **Khách Áo Vải Nâu:** "Chào cháu An. Chú là bạn đánh cờ cũ của ông nội cháu, khuya đi ngang thấy đèn còn sáng nên tạt vào mua bộ <color=#E8C56E>Tiền Vàng & Nhang Đèn</color>."
  - `n2_c10_02` — **Khách Áo Vải Nâu:** "Ông cụ đi biệt lâu thế chắc cháu trông tiệm mệt lắm nhỉ? Trong góc bàn kia tỏa <color=#B83227>khí lạ nặng nề quá</color>... đằng nào mấy hôm nữa tiệm này chẳng <color=#B83227>đổi chủ</color>?"
- **Ép Khai (`epKhaiDialogues`):**
  - `n2_c10_ep` — **Khách Áo Vải Nâu:** "Khà... khà... khói hương làm rách cả lớp mặt nạ của ta rồi! Hơi người già giữ tiệm đã cạn, mùi khí lạ trong góc kia gọi cả khúc sông này kéo lên... <color=#B83227>Đêm mai sẽ có kẻ mang mặt 'người nhà' tới gõ cửa</color>, để xem ngươi còn cứng cổ được không!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n2_c10_tg` — **Khách Áo Vải Nâu:** "Gừ... áaa! Tro gạo cháy rách cả mặt ta rồi! Thằng nhóc ranh, ngươi nhớ lấy đêm mai!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — ác linh không được giao lễ).*
  - **Giao sai món lễ:**
    - `n2_c10_fail_01` — **Khách Áo Vải Nâu:** "Khà khà... cầm tờ lá bèo của ta rồi nhé! Ngọn đèn tiệm này sắp tắt rồi!"
    - `n2_c10_fail_02` — *(Lời dẫn chuyện)*: *Bàn tay nhớt lạnh đầy bùn chụp thẳng qua quầy kéo luồng âm khí buốt giá ập vào người An.*
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n2_c10_ref_01` — **Khách Áo Vải Nâu:** "Khà khà... chẳng thèm bán lễ cho 'bạn ông nội' sao? Giữ kỹ lấy mình cho tới đêm 13 nhé..."
    - `n2_c10_ref_02` — *(Lời dẫn chuyện)*: *Nụ cười cứng đờ chìm dần vào bóng tối ngoài hiên, để lại mùi bùn sông tanh nồng vương mãi trong gian tiệm.*
  - **Trấn yểm (ĐÚNG):**
    - `n2_c10_exo_01` — **Khách Áo Vải Nâu:** "Áaa!! Lửa bùa thiêu sạch lớp áo giả của ta rồi! Nhưng <color=#B83227>đêm 13</color> ngươi sẽ không dễ dàng đuổi được vị khách tiếp theo đâu!"
    - `n2_c10_exo_02` — *(Lời dẫn chuyện)*: *Tia lửa đỏ son bùng lên xé toạc lớp ngụy trang bùn đen; bóng người rít lên một tiếng dài rồi tan biến theo gió mưa ngoài ngõ.*

- **Quyết định đúng:** `Exorcise` hoặc `Refuse` | **Thưởng:** `30` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

## 4. KIỂM TRA CÂN BẰNG PUZZLE, KINH TẾ & MẠCH CỐT TRUYỆN

### 4.1. Phân bổ hành động & 4 Món Lễ (Không có `do_khong_nguoi`)
- **Tiền Vàng & Nhang Đèn (`tien_vang`):** 1 khách (`n2_01`)
- **Quần Áo Giấy (`quan_ao_giay`):** 1 khách (`n2_06`)
- **Ngựa & Hình Nhân Giấy (`ngua_nha_giay`):** 1 khách (`n2_08`)
- **Đèn Hoa Đăng & Thẻ Đò (`hoa_dang_the_do`):** 2 khách (`n2_03`, `n2_09`)
- **Chỉ `Refuse` (Từ chối / Tiễn khách):** 2 khách (`n2_04` Chú Bảy, `n2_05` Ông Cả Lân — cấm `Exorcise` vì là người sống!)
- **`Exorcise` hoặc `Refuse`:** 3 khách (`n2_02`, `n2_07`, `n2_10`)
- **Chiếc Đò Giấy Không Người (`do_khong_nguoi`):** `0` (ẩn hoàn toàn khỏi UI chọn món lễ ở Đêm 2).

### 4.2. Cân bằng Kinh tế Hương Hỏa Đêm 2
- **Tổng thưởng cơ bản (nếu đúng cả 10 khách):** `15 + 25 + 15 + 15 + 25 + 20 + 25 + 20 + 25 + 30 = 215 Hương Hỏa`.
- **Tổng thưởng không dùng bùa (tối đa):** `5 + 10 + 10 + 5 + 10 + 10 + 10 + 10 + 10 + 10 = 90 Hương Hỏa`.
- **Mức thu thực tế dự kiến:** Người chơi dùng khoảng 4–5 lá bùa (Kính Chiếu / Soi Bóng / Tro Gạo / 1 Ép Khai) và có thể bị phạt 1 lần Tro Gạo nhầm (`-10 HH`) sẽ thu về khoảng **`230–255 Hương Hỏa`**, đủ mua bổ sung bộ bùa Đêm 3 (và 1 `Bùa Tịnh Quán` giá `35 HH` nếu lỡ mất Dương Khí) mà vẫn phải cân nhắc chi tiêu để tích trữ ít nhất 1 `Bùa Ép Khai` cho Đêm 4.

### 4.3. Hạt giống cốt truyện gieo cho Đêm 3 – Đêm 5 (không lộ bí mật sớm)
1. **Dây neo bị cắt phẳng như vết dao** (`n2_04` Chú Bảy) -> Xác nhận thảm kịch 15 năm trước là án mạng cố ý, không phải tai nạn.
2. **Kẻ bí ẩn thuê Ông Cả Lân dò xem món đồ giấy cổ góc bàn còn không** (`n2_05`) -> Cho thấy thủ phạm sống sót năm xưa đã bắt đầu thăm dò tiệm trước Đêm 4, mà vẫn giữ kín hoàn toàn tên gọi và công dụng của Chiếc Đò.
3. **Ông nội cứu một đứa bé bất tỉnh & thắp 7 ngọn nến đỏ** (`n2_09` Ông Năm Chèo) -> Cầu nối tự nhiên sang **Trang Nhật Ký Bị Xé của ông nội** ở Đêm 3.
4. **Vết sẹo rách dài trên cổ tay kẻ cắt dây** (`n2_09` khi dùng Bùa Ép Khai) -> Phần thưởng suy luận cho người chơi dùng Ép Khai khéo léo, dùng để nhận diện thủ phạm ở Đêm 4.
5. **Lời rào trước "Đêm mai sẽ có kẻ mang mặt người nhà tới gõ cửa"** (`n2_10`) -> Tạo tò mò lớn cho **Khách Đặc Biệt ngụy trang tinh vi ở Đêm 3** mà không làm lộ bí mật Lễ Thế Mạng.
