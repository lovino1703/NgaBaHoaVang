# ĐÊM 1 (11/7 ÂM LỊCH) – MỞ CỬA TIỆM

> **Tài liệu Kịch bản & Giải đố Chuẩn hóa (Narrative & Puzzle Design)**  
> **Dự án:** Ngã Ba Hóa Vàng  
> **Nguồn đối chiếu:** `docs/GDD.md`, `RULES.md`, `docs/handoff/coder.md`, `docs/handoff/writer.md`  
> **Trạng thái:** Bản chuẩn hóa lần 2 (đã nâng độ khó Đêm 1, giảm tần suất nhắc góc bàn xuống 1 linh hồn, chỉ in đậm vàng món lễ khách yêu cầu và tiết chế Chú Bảy)

---

## 1. TỔNG QUAN ĐÊM 1

### 1.1. Thông số NightConfig (`NightConfig_01.asset`)
- **Đêm số:** `1` — **Ngày âm:** `11/7 Âm lịch` — **Tiêu đề:** `Mở Cửa Tiệm`
- **Mục tiêu đêm (`nightObjectiveHint`):** Làm quen quầy hàng, Sổ Hóa Vàng, 4 món lễ cơ bản và 3 lá bùa khởi đầu (Kính Chiếu, Soi Bóng, Ép Khai).
- **Không khí / Thời tiết:** Mưa lất phất đầu đêm (`rainIntensity = 0.25`), gió sông hiu hắt, đèn dầu sáng ấm nhưng thỉnh thoảng lay nhẹ khi gió lùa qua bậc cửa.
- **Số lượng khách:** **10 vị khách** (không hiển thị bộ đếm khách còn lại trên HUD).
- **Quy tắc Lore & Định dạng (BẮT BUỘC):**
  1. **Chiếc Đò Giấy Không Người** ẩn hoàn toàn khỏi danh sách Giao Món Lễ ở Đêm 1 (chỉ xuất hiện Đêm 4 khi thủ phạm hỏi mượn).
  2. **Tần suất linh hồn nhắc góc bàn:** Chỉ duy nhất **1 linh hồn** trong Đêm 1 (`n1_10` – Gã Áo Tơi) cảm nhận mơ hồ khí lạ từ góc bàn tối (không biết tên hay công dụng của Chiếc Đò). Các linh hồn còn lại hoàn toàn không nhắc tới.
  3. **Định dạng thoại:** Không tô đỏ hay in đậm manh mối trong lời thoại; chỉ in đậm vàng (`<b><color=#E8C56E>...</color></b>`) đúng tên món lễ mà khách yêu cầu.

### 1.2. Cơ cấu 10 vị khách Đêm 1
- **Người quen đầu ngõ (`RegularCustomer`):** `1/10` — **Chú Bảy** (`n1_03`), giữ đúng tỷ lệ thiểu số.
- **Khách lạ / Vãng lai người sống (`LivingNormal`):** `5/10` — **Bà Tư** (`n1_01`), **Anh Minh** (`n1_02`), **Ông Sáu** (`n1_05`), **Chị Lan** (`n1_07`), **Cô Hạnh** (`n1_08`).
- **Vong linh thiện vãng lai (`BenevolentSpirit`):** `2/10` — **Cô Mây** (`n1_04`), **Cụ Đồ Già** (`n1_09`).
- **Ác linh / Kẻ giả dạng (`EvilSpirit`):** `2/10` — **Kẻ Trùm Khăn Mưa** (`n1_06`), **Gã Áo Tơi** (`n1_10`).

### 1.3. Trạng thái 6 Lá Bùa tại Đêm 1
| Lá bùa (`TalismanType`) | Nhóm | Trạng thái Đêm 1 | Ghi chú thiết kế |
| :--- | :--- | :--- | :--- |
| **Bùa Kính Chiếu** (`KinhChieu`) | Soi | **Mở sẵn** (`2` lá khởi đầu) | Soi điểm mờ trên người khách hoặc vật phẩm trên quầy. |
| **Bùa Soi Bóng** (`SoiBong`) | Soi | **Mở sẵn** (`2` lá khởi đầu) | Chiếu bóng lên vách tiệm (`Normal` / `FaintSpirit` / `DistortedOrNone`). |
| **Bùa Ép Khai** (`EpKhai`) | Ép khai | **Mở sẵn** (`1` lá khởi đầu) | Đốt hương dẫn hồn buộc khách nói thật, mở thêm chi tiết đời thường hoặc bóc trần ác linh. |
| **Bùa Tro Gạo** (`TroGao`) | Ép khai | **Chưa mở** (mở Đêm 2) | Khóa ở lượt chơi Đêm 1; vẫn viết đầy đủ thoại phản ứng để đồng bộ data (`CustomerDataSO`). |
| **Bùa Hộ Thân** (`HoThan`) | Phòng thủ | **Chưa mở** (mở sau Khách Đặc Biệt Đêm 3) | Chỉ mở khóa sau khi thu được Trang Nhật Ký (`HasDiaryPage = true`); dán dưới quầy (không dùng trực tiếp lên khách), tự cháy chặn `-1 Dương Khí` khi đoán sai. |
| **Bùa Tịnh Quán** (`TinhQuan`) | Phòng thủ | **Chưa mở** (Chế tạo giữa hai đêm từ Đêm 2) | Chỉ chế tạo và dùng giữa 2 đêm để hồi `+1 Dương Khí`, không dùng lên khách. |

### 1.4. Hội thoại mở đầu Đêm 1 (`nightIntroDialogues`)
1. `n1_intro_01` — **An:** "Đêm 11 tháng Bảy. Ông nội biệt tăm đã ba hôm, trên quầy chỉ còn cuốn Sổ Hóa Vàng sờn gáy với hộp bùa giấy cũ."
2. `n1_intro_02` — **Lời dặn mực đỏ của ông nội:** *"Còn 5 đêm nữa đến Rằm tháng Bảy. Tiệm tuyệt đối không được đóng cửa. Hóa đúng lễ cho người cần, đuổi kẻ giả dạng, và sống chết không được giao Chiếc Đò Giấy Không Người cho bất kỳ ai gõ cửa sau nửa đêm."*

### 1.5. Các trang Sổ Hóa Vàng Đêm 1 (`LedgerEntrySO`)
- `Ledger_01_QuyTacTiem.asset` (`rule_shop` — `CustomRules`, mở sẵn): Quy tắc mở tiệm tháng Bảy.
- `Ledger_02_MonLeVangMa.asset` (`rule_offerings` — `CustomRules`, mở sẵn): Phân biệt 4 món lễ vàng mã.
- `Ledger_03_DauHieuAmDuong.asset` (`sign_yinyang` — `YinYangSigns`, mở sẵn): Phân biệt Người sống – Vong linh thiện – Ác linh / Kẻ giả dạng.
- `Ledger_04_LoiDanOngNoi.asset` (`journal_grandpa_note` — `JournalAndEvidence`, mở sẵn): Dòng mực đỏ của ông nội.
- `Ledger_05_LoiDonBenCu.asset` (`journal_bencu_rumor` — `JournalAndEvidence`, mở sau khi xử lý đúng **Chú Bảy** `n1_03`): Lời kể thoáng về vụ chìm đò đêm bão 15 năm trước ngoài Bến Cũ và việc ông nội đột ngột đóng cửa bến.

---

## 2. BẢNG TỔNG HỢP NHANH 10 KHÁCH ĐÊM 1

| # | ID | Tên hiển thị | Loại khách (`CustomerType`) | Vật phẩm đặt quầy | Manh mối ẩn (`KinhChieu`) | Bóng (`SoiBong`) | Tro Gạo *(chưa mở Đ1)* | Quyết định đúng | Thưởng (+Bonus) | Vai trò Puzzle / Lore |
| :-: | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :---: | :--- |
| 1 | `n1_01` | **Bà Tư** (Khách vãng lai) | `LivingNormal` | Tờ tiền lẻ ướt mưa lạnh tay | Khăn tay vò nhàu dính bột gạo bếp (vừa khóc chuyện nhà) | `Normal` | Phạt `-10 HH` (hoảng sợ) | Giao **Tiền Vàng & Nhang Đèn** | `15` (+`5`) | Mở màn: người sống đi mưa tay lạnh dễ gây chút nghi ngờ nhẹ. |
| 2 | `n1_02` | **Anh Minh** (Lái xe đêm) | `LivingNormal` | Móc chìa khóa xe tải mùi dầu nhớt | Bùa bình an treo xe bị sờn rách | `Normal` | Phạt `-10 HH` (bực mình) | Giao **Ngựa & Hình Nhân Giấy** | `15` (+`5`) | Đối chiếu Sổ Hóa Vàng cho lễ giải hạn đi đường xa. |
| 3 | `n1_03` | **Chú Bảy** (Hàng xóm) | `RegularCustomer` | Gói trà mạn khô biếu ông nội | Tờ lịch xé cũ khoanh ngày Rằm trong túi áo | `Normal` | Phạt `-10 HH` (giật mình) | **Từ chối / Tiễn khách** | `15` (+`5`) | **Người quen duy nhất Đ1:** Không nhắc thẳng "tiễn chú về", để người chơi tự áp dụng quy tắc tiệm; mở Ledger Bến Cũ. |
| 4 | `n1_04` | **Cô Mây** | `BenevolentSpirit` | Đồng xu cổ rỉ xanh ẩm sương | Ống tay áo bà ba sờn rách, sạch không dính bùn | `FaintSpirit` | Phạt `-10 HH` (tủi sợ) | Giao **Quần Áo Giấy** | `20` (+`10`) | Vong thiện đầu tiên: không nhắc góc bàn, áo ẩm sương dễ khiến người chơi cân nhắc dùng Soi Bóng. |
| 5 | `n1_05` | **Ông Sáu** (Thợ lưới) | `LivingNormal` | Tờ tiền giấy ẩm nhẹ | Sợi chỉ đỏ buộc cổ tay (dân chài sống) | `Normal` | Phạt `-10 HH` (phản ứng mạnh) | Giao **Đèn Hoa Đăng & Thẻ Đò** | `15` (+`5`) | Người sống nghề sông nước: gấu quần dính bùn ẩm & có mùi cá tanh nhẹ, thử sự tỉnh táo! |
| 6 | `n1_06` | **Kẻ Trùm Khăn Mưa** | `EvilSpirit` | Mấy tờ tiền cũ ẩm dính vết ố sẫm | Tiền giả hóa **mẩu gỗ mục mọc rêu** & tay trương trắng bệch | `DistortedOrNone` | **Lộ sơ hở** (bỏng rát) | **Trấn yểm** hoặc **Từ chối** | `20` (+`10`) | Ác linh #1 (nâng độ khó): giả mua Quần Áo Giấy, không nhắc góc bàn, che giấu vật phẩm bằng tiền ẩm. |
| 7 | `n1_07` | **Chị Lan** (Khách lạ) | `LivingNormal` | Chiếc ví vải nhỏ | Tấm ảnh cũ gấp kỹ trong ví (cúng bạn cũ đã khuất) | `Normal` | Phạt `-10 HH` (hoảng sợ) | Giao **Quần Áo Giấy** | `15` (+`5`) | Người sống nói dối vặt vì ngại chồng biết — dễ bị nghi là kẻ nói dối. |
| 8 | `n1_08` | **Cô Hạnh** (Khách chợ đêm) | `LivingNormal` | Bó hoa cúc vàng tươi đọng sương | Tờ giấy mẹ ghi danh sách đồ cúng | `Normal` | Phạt `-10 HH` (hoảng hốt) | Giao **Tiền Vàng & Nhang Đèn** | `15` (+`5`) | Nhịp nghỉ tươi sáng giữa đêm; dễ chốt không cần bùa để tích Hương Hỏa. |
| 9 | `n1_09` | **Cụ Đồ Già** | `BenevolentSpirit` | Cây bút lông gãy ngòi mùi mực cũ | Khăn xếp cũ màu giấy dó, không chút sát khí | `FaintSpirit` | Phạt `-10 HH` (buồn lùi lại) | Giao **Đèn Hoa Đăng & Thẻ Đò** | `20` (+`10`) | Vong thiện thứ hai: không nhắc góc bàn, phong thái trầm buồn cổ xưa. |
| 10 | `n1_10` | **Gã Áo Tơi** | `EvilSpirit` | Mấy đồng tiền cũ lạnh buốt | Hai hốc mắt đen đặc bùn dưới vành nón & dây thừng mục | `DistortedOrNone` | **Lộ sơ hở** (cháy áo tơi) | **Trấn yểm** hoặc **Từ chối** | `25` (+`10`) | Boss mini cuối Đêm 1: giả khách lỡ đường mua Đèn Hoa Đăng; **linh hồn duy nhất Đ1** cảm nhận thoáng khí lạ góc bàn. |

---

## 3. HỒ SƠ CHI TIẾT 10 VỊ KHÁCH ĐÊM 1

> **Quy ước chung cho 3 lá bùa chưa mở ở Đêm 1 (`TroGao`, `HoThan`, `TinhQuan`):**
> - **Bùa Tro Gạo (`TroGao`):** Mở từ Đêm 2 (vẫn viết đủ thoại phản ứng để đồng bộ data).
> - **Bùa Hộ Thân (`HoThan`):** Mở sau khi vạch trần & xử lý đúng Khách Đặc Biệt Đêm 3 (`HasDiaryPage = true`); dán sẵn dưới quầy, không dùng trực tiếp lên khách; tự cháy chặn `-1 Dương Khí` khi đoán sai.
> - **Bùa Tịnh Quán (`TinhQuan`):** Mở từ giai đoạn Chế tạo bùa giữa hai đêm (từ sau Đêm 1 -> Đêm 2), `isInterNightOnly = true`, hồi `+1 Dương Khí` giữa 2 đêm, không dùng lên khách.

---

### KHÁCH 1 (`n1_01`) — BÀ TƯ *(Khách vãng lai)*
- **File SO:** `N1_01_BaTu.asset` | **Loại khách:** `LivingNormal`
- **Ngoại hình (`appearanceNote`):** Người phụ nữ trạc ngũ tuần, vai áo ướt lấm tấm mưa, hai bàn tay hơi lạnh vì đi bộ ngoài gió, khóe mắt đỏ hoe như vừa khóc, giọng hơi gấp.
- **Vật phẩm trên quầy:** **Tờ tiền lẻ ướt mưa** — Tiền nhàu nhĩ ẩm nước mưa, mép tờ giấy lấm vệt trắng mờ (thoạt nhìn khó rõ là vết gì).
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n1_01_clue` | `isOnCounterItem`: `false` (trong bàn tay còn lại)
  - `clueTitle`: **Chiếc khăn tay vò nhàu dính bột gạo**
  - `clueDescription`: Khăn vải hoa ẩm nước mắt, vệt trắng mờ trên tay và tiền chỉ là bột gạo bếp — người sống vừa buồn chuyện gia đình, không hề có âm khí.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Xin mua Tiền Vàng & Nhang Đèn cúng ông bà; tay lạnh do đi mưa, mắt đỏ vì chuyện nhà.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Chiếc khăn tay vò nhàu dính bột gạo* — xác nhận người sống buồn chuyện nhà. |
| **Soi Bóng** | `Normal` — "Bóng người đổ đậm và ngay ngắn lên vách gỗ — hoàn toàn là người sống." |
| **Ép Khai** | Khẽ thở dài thú nhận vừa cãi nhau với con dâu nên lén đi mua vàng mã thắp cho chồng cũ (`useRevealedPortrait = false`). |
| **Tro Gạo** *(chưa mở Đ1)* | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Hoảng sợ lùi lại, đánh rơi tiền lẻ. |
| **Hộ Thân** *(chưa mở Đ1)* | Dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** *(chưa mở Đ1)* | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n1_c1_01` — **Bà Tư:** "Tiệm vẫn còn thắp đèn à cháu? Mưa lạnh buốt tay quá, bác đi dọc chợ đêm mà hàng nào cũng dọn hết rồi."
  - `n1_c1_02` — **Bà Tư:** "Lấy giúp bác một xấp <b><color=#E8C56E>Tiền Vàng & Nhang Đèn</color></b> về thắp cho ông bà đầu tháng Bảy. Gói nhanh giùm bác kẻo mưa lớn thêm."
- **Ép Khai (`epKhaiDialogues`):**
  - `n1_c1_ep` — **Bà Tư:** "Ôi khói hương gì sực lên cay mắt quá... Thôi bác nói thật, tối nay bác với con dâu lời qua tiếng lại, tủi thân quá mới lén chạy ra mua ít vàng mã thắp cho ông nhà bác, chứ có giấu giếm chuyện gì xấu đâu."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n1_c1_tg` — **Bà Tư:** "Ối giời ơi! Sao cháu lại vãi tro gạo lên người bác thế này?! Giật hết cả nảy!"
- **Các nhánh Kết quả:**
  - **Giao đúng (`tien_vang`):**
    - `n1_c1_ok` — **Bà Tư:** "Bác cảm ơn cháu nhé. Gió ngoài bến lùa vào lạnh lắm, khuya rồi cháu nhớ khép bớt cánh cửa lại."
  - **Giao sai món lễ:**
    - `n1_c1_fail` — **Bà Tư:** "Ơ cháu lấy nhầm rồi hay sao ấy, bác dặn mua tiền vàng nhang đèn cơ mà... Thôi mưa sắp trút rồi, để bác về vậy."
  - **Từ chối / Tiễn khách (Sai):**
    - `n1_c1_ref` — **Bà Tư:** "Tiệm còn sáng đèn mà cháu không bán à? Tội nghiệp bác lội mưa từ đầu chợ tới đây..."
  - **Trấn yểm (Sai):**
    - `n1_c1_exo_01` — **Bà Tư:** "Á! Cháu đốt bùa làm gì thế, bỏng tay bác mất! Bác là người sống sờ sờ mà cháu ơi!"
    - `n1_c1_exo_02` — *(Lời dẫn chuyện)*: *Lá bùa trấn yểm dùng sai người bùng ngược khói lạnh, khiến ngọn đèn trên quầy chao đảo dữ dội.*

- **Quyết định đúng:** `ServeOffering` (`tien_vang`) | **Thưởng:** `15` HH (+`5` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 2 (`n1_02`) — ANH MINH *(Lái xe đêm)*
- **File SO:** `N1_02_AnhMinh.asset` | **Loại khách:** `LivingNormal`
- **Ngoại hình (`appearanceNote`):** Mặc áo khoác gió lấm bụi đường, tay còn dính vệt đen sẫm, dáng đứng hơi vội và lấm lét nhìn ra ngoài đường.
- **Vật phẩm trên quầy:** **Móc chìa khóa xe tải & tờ tiền gấp** — Móc sắt lạnh, dính mùi dầu máy nhẹ.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n1_02_clue` | `isOnCounterItem`: `false` (thò ra từ túi áo ngực)
  - `clueTitle`: **Túi bùa bình an treo xe bị sờn**
  - `clueDescription`: Dây treo đứt một nửa, vệt đen trên tay là dầu nhớt xe tải — anh vừa thoát nạn trong gang tấc ở khúc cua đầu cầu.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Tài xế suýt tông gốc đa đầu cầu, xin mua Ngựa & Hình Nhân Giấy về cúng giải hạn đường xa.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Túi bùa bình an treo xe bị sờn* — xác nhận người sống gặp sự cố giao thông. |
| **Soi Bóng** | `Normal` — "Bóng người đàn ông cao lớn đổ rõ rệt, vững chãi lên vách tiệm." |
| **Ép Khai** | Ngại ngùng thú nhận chiều nay lỡ uống quá chén nên lạc tay lái, giấu không dám để vợ biết (`useRevealedPortrait = false`). |
| **Tro Gạo** *(chưa mở Đ1)* | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Khó chịu phủi áo khoác. |
| **Hộ Thân** *(chưa mở Đ1)* | Dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** *(chưa mở Đ1)* | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n1_c2_01` — **Anh Minh:** "Chào chú em. Anh chạy chuyến hàng đêm ngang ngã ba, thấy tiệm còn đèn nên tấp xe vào."
  - `n1_c2_02` — **Anh Minh:** "Tối qua suýt tông thẳng vào gốc đa đầu cầu, giờ vẫn còn run tay. Bán anh một bộ <b><color=#E8C56E>Ngựa & Hình Nhân Giấy</color></b> về cúng giải hạn cầu đi đường êm xuôi."
- **Ép Khai (`epKhaiDialogues`):**
  - `n1_c2_ep` — **Anh Minh:** "Ơ mùi nhang gì mà tự dưng nói tuột ra thế này... Thật ra chiều qua anh làm mấy chén với cánh lái xe nên hơi lạc tay lái, sợ vợ cằn nhằn nên giấu nhẹm. Anh mua đồ cúng thật chứ có gian dối gì đâu!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n1_c2_tg` — **Anh Minh:** "Ê chú em! Tự dưng vãi tro gạo bẩn hết áo khoác anh thế này, có nhìn nhầm ai không đấy?!"
- **Các nhánh Kết quả:**
  - **Giao đúng (`ngua_nha_giay`):**
    - `n1_c2_ok` — **Anh Minh:** "Cảm ơn chú em nhé. Đường bến đêm nay sương mù trắng xóa, ngồi trông tiệm một mình cũng chịu khó quá."
  - **Giao sai món lễ:**
    - `n1_c2_fail` — **Anh Minh:** "Khoan đã, cái này đâu phải bộ ngựa hình nhân giải hạn? Thôi anh đang vội chuyến hàng, để mai tạt chợ huyện mua vậy."
  - **Từ chối / Tiễn khách (Sai):**
    - `n1_c2_ref` — **Anh Minh:** "Ủa không bán à chú em? Lạ thật, mở cửa khuya mà khách trả tiền đàng hoàng lại xua về..."
  - **Trấn yểm (Sai):**
    - `n1_c2_exo_01` — **Anh Minh:** "Này! Chú bị làm sao thế, đốt bùa dí vào mặt người sống à?! Điên thật rồi!"
    - `n1_c2_exo_02` — *(Lời dẫn chuyện)*: *Bùa trấn đánh trúng người dương khiến tàn lửa tạt ngược vào quầy, ngực tôi tức lạnh đi một nhịp.*

- **Quyết định đúng:** `ServeOffering` (`ngua_nha_giay`) | **Thưởng:** `15` HH (+`5` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 3 (`n1_03`) — CHÚ BẢY *(Hàng xóm đầu ngõ — Người quen duy nhất Đêm 1)*
- **File SO:** `N1_03_ChuBay.asset` | **Loại khách:** `RegularCustomer`
- **Ngoại hình (`appearanceNote`):** Bác hàng xóm đầu ngõ trạc ngoài năm mươi, dáng người khắc khổ mà gần gũi, tay xách gói giấy báo nhỏ, ánh mắt đầy vẻ sốt ruột hỏi thăm ông nội.
- **Vật phẩm trên quầy:** **Gói trà mạn khô** — Gói trà cột dây lạt mang sang gửi cho ông nội uống nước.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n1_03_clue` | `isOnCounterItem`: `false` (túi áo ngực chú Bảy)
  - `clueTitle`: **Tờ lịch cũ khoanh ngày Rằm**
  - `clueDescription`: Tờ lịch xé cũ khoanh tròn ngày Rằm tháng Bảy — chú vẫn nhớ ngày giỗ vụ chìm đò năm xưa và lo cho ông nội.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Chú Bảy chỉ ghé gửi gói trà cho ông nội, **không hỏi mua món lễ nào** (người chơi tự đối chiếu Quy tắc #3 trong Sổ Hóa Vàng để chọn `Từ chối / Tiễn khách`). Chú có nhắc thoáng tới ngày tròn 15 năm vụ chìm đò Bến Cũ.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Tờ lịch cũ khoanh ngày Rằm* trong túi áo — xác nhận tấm lòng thật của chú Bảy. |
| **Soi Bóng** | `Normal` — "Bóng chú Bảy rõ nét, hơi khom lưng bên ánh đèn dầu ấm." |
| **Ép Khai** | Nhớ ra chuyện ông nội từng ốm liệt giường cả tháng ngay sau đêm lật đò 15 năm trước (`useRevealedPortrait = false`). |
| **Tro Gạo** *(chưa mở Đ1)* | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Giật nảy mình, ngỡ ngàng trách An. |
| **Hộ Thân** *(chưa mở Đ1)* | Dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** *(chưa mở Đ1)* | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n1_c3_01` — **Chú Bảy:** "An ơi, chú mang gói trà mạn sang gửi cho ông mày. Mấy hôm nay không thấy ông ra đầu ngõ ngồi chè chén, chẳng biết đi đâu mà không dặn câu nào."
  - `n1_c3_02` — **Chú Bảy:** "Mấy hôm nữa là Rằm tháng Bảy, cũng vừa tròn mười lăm năm vụ chìm đò ngoài Bến Cũ sau lưng tiệm mình. Thôi khuya rồi, chú ghé ngó xem cháu xoay xở thế nào thôi."
- **Ép Khai (`epKhaiDialogues`):**
  - `n1_c3_ep` — **Chú Bảy:** "Khụ... khói hương gì khét thế cháu? Nhắc vụ Bến Cũ chú mới sực nhớ, hồi mười lăm năm trước ngay sau đêm lật đò ấy, ông mày tự dưng ốm liệt giường cả tháng trời, chẳng chịu gặp ai."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n1_c3_tg` — **Chú Bảy:** "Úi giời, thằng An! Chú Bảy đầu ngõ đây mà mày cũng rắc tro gạo đuổi vía à?!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — chú Bảy không mua hàng; giao bất kỳ món lễ nào đều tính là Giao sai).*
  - **Giao sai món lễ:**
    - `n1_c3_fail` — **Chú Bảy:** "Ơ chú mang trà sang gửi ông mày chứ có mua vàng mã đâu? Cháu cất đi, đầu óc cứ thẫn thờ thế này chú càng lo..."
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n1_c3_ref` — **Chú Bảy:** "Ừ, chú về đây kẻo mưa lớn. Cháu ở lại trông tiệm cẩn thận nhé."
  - **Trấn yểm (Sai):**
    - `n1_c3_exo_01` — **Chú Bảy:** "Trời đất ơi An! Cháu đốt bùa trấn cả chú Bảy à?! Mày làm chú hết cả hồn!"
    - `n1_c3_exo_02` — *(Lời dẫn chuyện)*: *Chú Bảy vội lùi ra bậc cửa, còn lá bùa phạm luật bùng ngược một luồng gió lạnh làm tôi choáng váng.*

- **Quyết định đúng:** `Refuse` | **Thưởng:** `15` HH (+`5` không bùa) | **Phạt sai:** `-1` Dương Khí.
- **Mở khóa Sổ Hóa Vàng:** `Ledger_05_LoiDonBenCu.asset` (`journal_bencu_rumor`).

---

### KHÁCH 4 (`n1_04`) — CÔ MÂY *(Vong linh thiện vãng lai)*
- **File SO:** `N1_04_CoMay.asset` | **Loại khách:** `BenevolentSpirit`
- **Ngoại hình (`appearanceNote`):** Người phụ nữ mặc áo bà ba cũ ẩm sương đêm, nước da tái nhợt, bàn tay đặt khẽ lên mép quầy lạnh ngắt, giọng nói rất nhẹ và buồn.
- **Vật phẩm trên quầy:** **Đồng xu cổ rỉ xanh** — Đồng tiền cũ lạnh ngắt, hơi ẩm sương đêm.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n1_04_clue` | `isOnCounterItem`: `false` (ống tay áo)
  - `clueTitle`: **Ống tay áo bà ba sờn rách sạch sẽ**
  - `clueDescription`: Vải áo cũ chỉ ẩm hơi sương đêm, hoàn toàn không dính bùn sông hay rong rêu — một vong linh hiền lành đi lạc mùa tháng Bảy.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Giọng nhẹ buồn, trả bằng đồng xu cổ lạnh, xin Quần Áo Giấy chống rét tháng Bảy; dùng Kính Chiếu hoặc Soi Bóng để phân biệt rõ với ác linh.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Ống tay áo bà ba sờn rách sạch sẽ* — khẳng định vong linh thiện vô hại. |
| **Soi Bóng** | `FaintSpirit` — "Bóng người trên vách mờ nhạt như làn khói sương — dấu hiệu của Vong linh thiện." |
| **Ép Khai** | Khẽ kể mình mất vì bệnh từ lâu, không phải người dưới bến sông này, chỉ thấy đêm nay ngoài bờ nước lắm tiếng gọi đáng sợ (`useRevealedPortrait = false`). |
| **Tro Gạo** *(chưa mở Đ1)* | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Hoảng sợ rụt tay lại, ánh mắt tổn thương. |
| **Hộ Thân** *(chưa mở Đ1)* | Dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** *(chưa mở Đ1)* | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n1_c4_01` — **Cô Mây:** "Cậu chủ nhỏ... gió tháng Bảy thổi buốt quá. Áo tôi sờn rách cả rồi, cậu hóa giúp tôi một bộ <b><color=#E8C56E>Quần Áo Giấy</color></b> được không?"
  - `n1_c4_02` — **Cô Mây:** "Tôi chỉ còn mỗi đồng xu cũ này... Mấy mùa trước ông cụ nhà cậu vẫn hay thương tình hóa đỡ cho người qua đường."
- **Ép Khai (`epKhaiDialogues`):**
  - `n1_c4_ep` — **Cô Mây:** "Khói hương này ấm mà nặng quá... Tôi mất vì bạo bệnh từ lâu rồi, không phải người dưới bến sông này đâu. Chỉ thấy đêm nay ngoài bờ nước có nhiều tiếng gọi đáng sợ lắm..."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n1_c4_tg` — **Cô Mây:** "Ôi... đừng rắc tro lên tôi! Tôi không làm hại ai cả, chỉ ghé xin manh áo thôi mà..."
- **Các nhánh Kết quả:**
  - **Giao đúng (`quan_ao_giay`):**
    - `n1_c4_ok` — **Cô Mây:** "Ấm rồi... đa tạ cậu chủ nhỏ. Gió ngoài bến đêm nay lạnh khác thường, cậu nhớ giữ lấy ngọn đèn nhé..."
  - **Giao sai món lễ:**
    - `n1_c4_fail` — **Cô Mây:** "Thứ này không che nổi gió đêm đâu cậu ơi... Thôi tôi đành đi tiếp vậy, lạnh quá..."
  - **Từ chối / Tiễn khách (Sai):**
    - `n1_c4_ref` — **Cô Mây:** "Cậu không muốn hóa áo cho tôi sao... Phải rồi, người sống thấy kẻ đã khuất ai chẳng ngại. Tôi đi đây..."
  - **Trấn yểm (Sai):**
    - `n1_c4_exo_01` — **Cô Mây:** "Á... đau quá! Tôi chỉ là vong lành qua đường, sao cậu nỡ dùng bùa trấn đuổi tôi..."
    - `n1_c4_exo_02` — *(Lời dẫn chuyện)*: *Bóng cô Mây tan vội trong tiếng nấc nghẹn, để lại nỗi áy náy nặng nề làm ngọn nến Dương Khí leo lét đi một phần.*

- **Quyết định đúng:** `ServeOffering` (`quan_ao_giay`) | **Thưởng:** `20` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 5 (`n1_05`) — ÔNG SÁU *(Thợ lưới xóm chài)*
- **File SO:** `N1_05_OngLao.asset` | **Loại khách:** `LivingNormal`
- **Ngoại hình (`appearanceNote`):** Ông lão chừng sáu mươi tuổi, áo nâu sờn vai ẩm sương, dép lê dính chút bùn đất bờ sông, phảng phất mùi tanh nhẹ của sông nước và cá tươi.
- **Vật phẩm trên quầy:** **Tờ tiền giấy ẩm nhẹ** — Tờ tiền gấp phẳng, hơi ẩm sương đêm.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n1_05_clue` | `isOnCounterItem`: `false` (cổ tay phải)
  - `clueTitle`: **Sợi chỉ đỏ buộc cổ tay & mùi cá khô**
  - `clueDescription`: Sợi chỉ đỏ dân chài hay buộc đầu tháng Bảy cầu bình an, mùi tanh là cá đánh lưới chứ không phải bùn thối — hoàn toàn là người sống.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Thợ lưới xóm chài có chút mùi sông nước dễ gây nhiễu; mua Đèn Hoa Đăng & Thẻ Đò thả sông cho con trai út sắp đi thuyền xa.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Sợi chỉ đỏ buộc cổ tay & mùi cá khô* — hóa giải nghi ngờ về mùi sông nước. |
| **Soi Bóng** | `Normal` — "Bóng ông lão hơi còng nhưng đậm nét, vững vàng trên vách gỗ." |
| **Ép Khai** | Thú nhận mỗi lần chèo thuyền ngang khúc Bến Cũ đều thấy nước xoáy lạnh sống lưng nên mới phải thả đèn (`useRevealedPortrait = false`). |
| **Tro Gạo** *(chưa mở Đ1)* | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Bực bội phủi áo, lầm bầm. |
| **Hộ Thân** *(chưa mở Đ1)* | Dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** *(chưa mở Đ1)* | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n1_c5_01` — **Ông Sáu:** "Cậu bán cho bác mấy chiếc <b><color=#E8C56E>Đèn Hoa Đăng & Thẻ Đò</color></b>."
  - `n1_c5_02` — **Ông Sáu:** "Thằng út nhà bác sắp theo thuyền đi chuyến xa. Đầu tháng Bảy, ra mép sông thả mấy ngọn đèn cho nó đi đường sóng yên gió lặng."
- **Ép Khai (`epKhaiDialogues`):**
  - `n1_c5_ep` — **Ông Sáu:** "Hương gì nồng thế cậu... Nói thật nhé, bác ở xóm chài hạ lưu, đêm nào thả lưới trôi ngang khúc Bến Cũ này nước cũng xoáy lạnh toát sống lưng. Không thả hoa đăng cứ thấy bất an trong bụng."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n1_c5_tg` — **Ông Sáu:** "Ơ hay! Khách vào mua hàng đàng hoàng mà cậu vãi tro gạo vào mặt bác thế à?!"
- **Các nhánh Kết quả:**
  - **Giao đúng (`hoa_dang_the_do`):**
    - `n1_c5_ok` — **Ông Sáu:** "Cảm ơn cậu nhé. Tháng Bảy đêm hôm, cậu đừng có dại ra sát mép bến cũ làm gì."
  - **Giao sai món lễ:**
    - `n1_c5_fail` — **Ông Sáu:** "Ủa cái này đâu thả xuống sông được cậu ơi? Thôi để sáng mai bác ghé bến trên tìm mua vậy."
  - **Từ chối / Tiễn khách (Sai):**
    - `n1_c5_ref` — **Ông Sáu:** "Hết đèn rồi hay sao mà cậu xua bác về thế? Mất công lội bộ từ xóm chài lên..."
  - **Trấn yểm (Sai):**
    - `n1_c5_exo_01` — **Ông Sáu:** "Ối giời ơi! Cậu bị ma nhập hay sao mà cầm bùa trấn vào người già thế này?!"
    - `n1_c5_exo_02` — *(Lời dẫn chuyện)*: *Ông Sáu hốt hoảng chạy vụt ra ngõ; lá bùa dùng nhầm lên người sống bùng ngược khói lạnh khiến tôi rùng mình.*

- **Quyết định đúng:** `ServeOffering` (`hoa_dang_the_do`) | **Thưởng:** `15` HH (+`5` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 6 (`n1_06`) — KẺ TRÙM KHĂN MƯA *(Ác linh giả dạng)*
- **File SO:** `N1_06_KeTrumKhan.asset` | **Loại khách:** `EvilSpirit`
- **Ngoại hình (`appearanceNote`):** Quấn khăn mưa tối màu che thấp quá mũi, gấu áo ướt bết đất sẫm vì đi mưa, đứng sát khung cửa không cởi khăn dù đã vào dưới hiên; giọng nhỏ và hơi rỗng.
- **Vật phẩm trên quầy:** **Mấy tờ tiền cũ ẩm dính vết ố sẫm** — Gấp vuông vức đặt sát mép bàn, thoạt nhìn giống tiền ướt mưa nhưng chạm vào lạnh buốt và thoảng mùi ẩm mốc lạ.
- **Suy luận & Vai trò nâng độ khó:** Bề ngoài giả khách đi mưa mua `Quần Áo Giấy` khá giống Cô Mây (`n1_04`) hay người sống đi mưa! Tuy nhiên có vài chi tiết gờn gợn: đứng dưới hiên vẫn quấn kín mặt, giọng rỗng khàn, và lỡ miệng nói *"áo cho người nằm dưới nước bớt cóng"* — rất đáng để người chơi tập dùng `Kính Chiếu` hoặc `Soi Bóng` kiểm chứng!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n1_06_clue` | `isOnCounterItem`: `true` (xấp tiền đặt trên quầy & bàn tay đặt cạnh)
  - `clueTitle`: **Tiền giả hóa mẩu gỗ mục mọc rêu & tay trương nước**
  - `clueDescription`: Dưới ánh Kính Chiếu, mấy tờ tiền ẩm hiện nguyên hình là mẩu ván gỗ mục mọc rong rêu; bàn tay thò khỏi ống áo sưng trắng bệch như ngâm nước lâu ngày!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Giả mua Quần Áo Giấy, nhưng không chịu bỏ khăn che mặt, tiền ẩm lạnh buốt, lỡ miệng nhắc *"người nằm dưới nước"* -> soi bùa sẽ lộ nguyên hình ác linh.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Tiền giả hóa mẩu gỗ mục mọc rêu & tay trương nước*, chuyển chân dung lộ nguyên hình. |
| **Soi Bóng** | `DistortedOrNone` — "Ánh đèn dầu rọi thẳng vào người hắn, nhưng trên vách tiệm KHÔNG HỀ CÓ BÓNG!" |
| **Ép Khai** | Khò khè lộ nguyên hình ác linh đáy sông muốn kéo người thế chỗ (`useRevealedPortrait = true`). |
| **Tro Gạo** *(chưa mở Đ1)* | `troGaoExposesCustomer = true`, `troGaoScaresCustomer = false` — Hạt gạo xèo khói đen, hắn giật bắn lùi lại lộ khuôn mặt sưng trắng (`useRevealedPortrait = true`). |
| **Hộ Thân** *(chưa mở Đ1)* | Dán dưới quầy; chặn `-1 Dương Khí` nếu lỡ giao lễ. |
| **Tịnh Quán** *(chưa mở Đ1)* | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n1_c6_01` — **Kẻ Trùm Khăn Mưa:** "Gió mưa lớn quá... bán cho tôi một bộ <b><color=#E8C56E>Quần Áo Giấy</color></b> đi cậu, loại dày một chút."
  - `n1_c6_02` — **Kẻ Trùm Khăn Mưa:** "Lạnh lắm... nằm mãi dưới nước mưa gió thế này không có áo che thì cóng hết cả xương. Cậu đưa tận tay cho tôi nhé..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n1_c6_ep` — **Kẻ Trùm Khăn Mưa:** "Khò khè...! Đốt thứ hương gì mà rát bỏng cả họng ta! Áo giấy làm sao sưởi nổi xác ngâm bùn... ta chỉ đợi mày thò tay ra khỏi quầy để kéo xuống sông thay chỗ thôi!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n1_c6_tg` — **Kẻ Trùm Khăn Mưa:** "Áaa! Tro gạo bỏng rát quá! Thằng ranh con dám vãi tro vào mặt ta!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — ác linh tuyệt đối không được giao lễ).*
  - **Giao sai món lễ:**
    - `n1_c6_fail_01` — **Kẻ Trùm Khăn Mưa:** "Khà khà... thò tay ra khỏi quầy rồi nhé... xuống nước với ta nào!"
    - `n1_c6_fail_02` — *(Lời dẫn chuyện)*: *Bàn tay sưng trắng lạnh ngắt như đá chụp trúng cổ tay tôi, luồng hơi bùn tanh xộc thẳng vào ngực.*
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n1_c6_ref_01` — **Kẻ Trùm Khăn Mưa:** "Hừ... giữ cửa chặt gớm nhỉ. Đêm mưa còn dài, để xem mày tỉnh táo được tới canh mấy..."
    - `n1_c6_ref_02` — *(Lời dẫn chuyện)*: *Hắn lùi dần vào màn mưa ngoài ngõ, để lại vệt nước đen sẫm trên bậc gỗ.*
  - **Trấn yểm (ĐÚNG):**
    - `n1_c6_exo_01` — **Kẻ Trùm Khăn Mưa:** "Áaa!! Khói bùa thiêu rát cả mặt ta rồi! Đêm mưa sau ta sẽ quay lại!"
    - `n1_c6_exo_02` — *(Lời dẫn chuyện)*: *Ánh lửa đỏ từ lá bùa bùng lên; bóng người trùm khăn rít chói tai rồi tan biến vào màn sương ngoài ngõ.*

- **Quyết định đúng:** `Exorcise` hoặc `Refuse` | **Thưởng:** `20` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 7 (`n1_07`) — CHỊ LAN *(Khách lạ)*
- **File SO:** `N1_07_ChiLan.asset` | **Loại khách:** `LivingNormal`
- **Ngoại hình (`appearanceNote`):** Người phụ nữ ngoài ba mươi ăn mặc gọn gàng, nói chuyện nhỏ giọng, thỉnh thoảng ngoái nhìn ra đầu ngõ đầy lúng túng như đang giấu chuyện gì.
- **Vật phẩm trên quầy:** **Chiếc ví vải nhỏ** — Đặt khép nép trên bàn, sạch sẽ.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n1_07_clue` | `isOnCounterItem`: `false` (kẹp lộ góc trong ví vải)
  - `clueTitle`: **Tấm ảnh cũ gấp nhỏ**
  - `clueDescription`: Tấm ảnh đen trắng đã ố mép của một thanh niên trẻ — chị lén đi mua áo giấy cúng cho người thương cũ mất sớm nên ngại không muốn nói thật.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Có thái độ giấu giếm và nói tránh là mua hộ hàng xóm, nhưng là người sống bình thường mua Quần Áo Giấy đúng tục.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Tấm ảnh cũ gấp nhỏ* — hiểu ngay chị chỉ giấu chuyện riêng tư vô hại. |
| **Soi Bóng** | `Normal` — "Bóng người phụ nữ đổ rõ nét và đều đặn lên vách tiệm." |
| **Ép Khai** | Khẽ đỏ mặt thú nhận mua cúng cho người bạn cũ mất sớm, sợ chồng biết lại ghen (`useRevealedPortrait = false`). |
| **Tro Gạo** *(chưa mở Đ1)* | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Hoảng hốt ôm ví lùi lại. |
| **Hộ Thân** *(chưa mở Đ1)* | Dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** *(chưa mở Đ1)* | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n1_c7_01` — **Chị Lan:** "Em ơi, gói nhanh giúp chị một bộ <b><color=#E8C56E>Quần Áo Giấy</color></b> loại cho người trẻ nhé."
  - `n1_c7_02` — **Chị Lan:** "Chị... chị mua hộ cô hàng xóm thôi chứ nhà chị không có ai cần đâu. Em gói kín giùm chị kẻo mưa ướt."
- **Ép Khai (`epKhaiDialogues`):**
  - `n1_c7_ep` — **Chị Lan:** "Ôi khói gì thế này... Ừ thì chị thú thật: chị mua cúng cho một người bạn cũ mất sớm. Sợ anh nhà chị biết lại giận dỗi nên chị mới nói tránh là mua hộ, chứ có phải chuyện gì mờ ám đâu."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n1_c7_tg` — **Chị Lan:** "Trời đất ơi! Tự dưng em rắc tro gạo lên người chị làm gì, chị có phải ma quỷ đâu!"
- **Các nhánh Kết quả:**
  - **Giao đúng (`quan_ao_giay`):**
    - `n1_c7_ok` — **Chị Lan:** "Chị cảm ơn em nhiều lắm. Nếu có ai hỏi, em đừng bảo thấy chị ghé đây nhé."
  - **Giao sai món lễ:**
    - `n1_c7_fail` — **Chị Lan:** "Ơ cái này đâu phải quần áo giấy em ơi? Thôi trễ quá rồi, để chị chạy sang hàng khác xem sao."
  - **Từ chối / Tiễn khách (Sai):**
    - `n1_c7_ref` — **Chị Lan:** "Em không bán cho chị à? Biết thế chị chẳng lặn lội ra tận cuối ngõ này..."
  - **Trấn yểm (Sai):**
    - `n1_c7_exo_01` — **Chị Lan:** "Á! Em làm gì mà đốt bùa ném vào người chị thế?! Mất hết cả hồn!"
    - `n1_c7_exo_02` — *(Lời dẫn chuyện)*: *Chị Lan hốt hoảng chạy thục mạng ra đầu ngõ; khí bùa phạm người dương dội ngược lại khiến tôi lạnh toát gáy.*

- **Quyết định đúng:** `ServeOffering` (`quan_ao_giay`) | **Thưởng:** `15` HH (+`5` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 8 (`n1_08`) — CÔ HẠNH *(Khách chợ đêm)*
- **File SO:** `N1_08_CoGaiAoHoa.asset` | **Loại khách:** `LivingNormal`
- **Ngoại hình (`appearanceNote`):** Cô gái trẻ xách giỏ hoa cúc vàng tươi, má ửng hồng vì đi bộ nhanh tránh mưa, giọng nói liến thoắng dễ mến.
- **Vật phẩm trên quầy:** **Bó hoa cúc vàng tươi** — Cánh hoa còn đọng sương đêm thơm nhẹ mùi cỏ lá.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n1_08_clue` | `isOnCounterItem`: `true` (tờ giấy kẹp bên hông giỏ hoa)
  - `clueTitle`: **Tờ giấy mẹ dặn đi chợ**
  - `clueDescription`: Nét chữ ghi rõ: *"Hoa cúc, cau trầu, 1 bộ Tiền Vàng & Nhang Đèn"* — hoàn toàn khớp lời cô nói.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Khách người sống đi chợ hoa về muộn, xin mua Tiền Vàng & Nhang Đèn giúp mẹ bày mâm cúng sớm.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi thấy *Tờ giấy mẹ dặn đi chợ* — xác nhận 100% người sống vô tư. |
| **Soi Bóng** | `Normal` — "Bóng cô gái ôm giỏ hoa đổ rõ rệt lên vách gỗ." |
| **Ép Khai** | Ngơ ngác hít hà mùi nhang, cười bảo chỉ lén giữ lại chút tiền thừa mua chè chứ chẳng giấu gì (`useRevealedPortrait = false`). |
| **Tro Gạo** *(chưa mở Đ1)* | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Tro bay vào mắt, cô giật mình kêu lên. |
| **Hộ Thân** *(chưa mở Đ1)* | Dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** *(chưa mở Đ1)* | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n1_c8_01` — **Cô Hạnh:** "May quá, tưởng tiệm đóng cửa rồi! Em đi lấy hoa ở chợ đêm về trễ quá."
  - `n1_c8_02` — **Cô Hạnh:** "Anh bán em một bộ <b><color=#E8C56E>Tiền Vàng & Nhang Đèn</color></b> nhé, sáng mai mẹ em dậy sớm bày mâm cúng đầu tháng Bảy."
- **Ép Khai (`epKhaiDialogues`):**
  - `n1_c8_ep` — **Cô Hạnh:** "Ủa mùi nhang gì thơm mà lạ thế anh? Em... em chỉ lỡ mua thêm cốc chè đậu đen bằng tiền thừa mẹ đưa thôi chứ có giấu chuyện gì đâu!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n1_c8_tg` — **Cô Hạnh:** "Á! Tro bay cả vào mắt em rồi! Anh chủ tiệm làm gì kỳ cục vậy?!"
- **Các nhánh Kết quả:**
  - **Giao đúng (`tien_vang`):**
    - `n1_c8_ok` — **Cô Hạnh:** "Em cảm ơn anh nhé! Em chạy về kẻo mẹ mong, mưa ngoài ngõ nặng hạt thêm rồi đấy."
  - **Giao sai món lễ:**
    - `n1_c8_fail` — **Cô Hạnh:** "Ơ cái này đâu phải tiền vàng nhang đèn đâu anh? Thôi để sáng mai mẹ em tự đi mua vậy..."
  - **Từ chối / Tiễn khách (Sai):**
    - `n1_c8_ref` — **Cô Hạnh:** "Ơ hết hàng rồi hả anh? Tiếc quá, em chạy một mạch từ chợ hoa tới đây..."
  - **Trấn yểm (Sai):**
    - `n1_c8_exo_01` — **Cô Hạnh:** "Á! Anh đốt bùa làm em hết hồn! Em là người đi chợ về chứ có phải ma đâu!"
    - `n1_c8_exo_02` — *(Lời dẫn chuyện)*: *Cô gái ôm giỏ hoa chạy vội ra đầu ngõ; làn khói bùa phản ngược khiến tôi hoa mắt, hao tổn tinh thần.*

- **Quyết định đúng:** `ServeOffering` (`tien_vang`) | **Thưởng:** `15` HH (+`5` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 9 (`n1_09`) — CỤ ĐỒ GIÀ *(Vong linh thiện vãng lai)*
- **File SO:** `N1_09_CuDoGia.asset` | **Loại khách:** `BenevolentSpirit`
- **Ngoại hình (`appearanceNote`):** Cụ ông mặc áo dài the bạc trắng, râu tóc như sương, dáng đi lướt nhẹ không phát ra tiếng bước chân, thần thái điềm đạm từ tốn.
- **Vật phẩm trên quầy:** **Cây bút lông gãy ngòi** — Cán tre mát lạnh, thoảng mùi mực tàu xưa.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n1_09_clue` | `isOnCounterItem`: `false` (khăn xếp trên đầu)
  - `clueTitle`: **Khăn xếp cũ màu giấy dó**
  - `clueDescription`: Nếp vải cũ đã phai theo năm tháng, tỏa khí thanh tịnh — một vị vong linh hiền hòa lạc lối trong sương đêm.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Vong thiện từ tốn xin Đèn Hoa Đăng & Thẻ Đò để soi lối qua sương sông; không hề nhắc tới góc bàn.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Khăn xếp cũ màu giấy dó* — khẳng định vong linh thiện thanh sạch. |
| **Soi Bóng** | `FaintSpirit` — "Bóng cụ ông mờ nhạt như nét mực tàu loang trên giấy dó — Vong linh thiện." |
| **Ép Khai** | Khẽ thở dài bảo chỉ là kẻ qua đường xin ngọn đèn, dặn An giữ vững lòng vì càng gần Rằm hơi oán ngoài Bến Cũ càng dày (`useRevealedPortrait = false`). |
| **Tro Gạo** *(chưa mở Đ1)* | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Khẽ lùi lại, nét mặt thoáng buồn. |
| **Hộ Thân** *(chưa mở Đ1)* | Dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** *(chưa mở Đ1)* | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n1_c9_01` — **Cụ Đồ Già:** "Lão chào cháu. Đêm nay sương ngoài bến dày quá, lão đi quanh quẩn mãi chẳng tìm thấy lối xuôi về hạ lưu."
  - `n1_c9_02` — **Cụ Đồ Già:** "Cháu làm ơn hóa giúp lão một chiếc <b><color=#E8C56E>Đèn Hoa Đăng & Thẻ Đò</color></b> để soi đường qua khúc nước xoáy được không?"
- **Ép Khai (`epKhaiDialogues`):**
  - `n1_c9_ep` — **Cụ Đồ Già:** "Cháu đốt hương dẫn hồn đấy à... Lão chỉ là kẻ lỡ đường ghé xin ánh đèn thôi. Càng gần Rằm, hơi oán ngoài Bến Cũ càng nặng, cháu nhớ giữ cho vững lòng, đừng để khí lạnh thấm vào người."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n1_c9_tg` — **Cụ Đồ Già:** "Chao ôi... lão già này không mang ác ý gì cả, sao cháu lại rắc tro gạo xua đuổi thế..."
- **Các nhánh Kết quả:**
  - **Giao đúng (`hoa_dang_the_do`):**
    - `n1_c9_ok` — **Cụ Đồ Già:** "Đa tạ cháu nhỏ, ánh đèn ấm lắm. Mấy đêm tới mưa gió còn nặng, cháu nhớ giữ vững tâm trước những lời đường mật nhé."
  - **Giao sai món lễ:**
    - `n1_c9_fail` — **Cụ Đồ Già:** "Món này không soi lối qua sương sông được đâu cháu ơi... Thôi lão đành tự mò đường vậy."
  - **Từ chối / Tiễn khách (Sai):**
    - `n1_c9_ref` — **Cụ Đồ Già:** "Cháu không hóa đèn cho lão sao... Đành vậy, sương đêm nay dày quá..."
  - **Trấn yểm (Sai):**
    - `n1_c9_exo_01` — **Cụ Đồ Già:** "Ôi chao... lão chỉ xin một ngọn hoa đăng thôi mà, sao cháu lại nỡ lấy bùa đánh đuổi kẻ lạc đường..."
    - `n1_c9_exo_02` — *(Lời dẫn chuyện)*: *Dáng cụ đồ mờ dần trong tiếng thở dài buồn bã; ngọn đèn dầu vụt tối xuống vì tôi vừa làm tổn thương một vong thiện.*

- **Quyết định đúng:** `ServeOffering` (`hoa_dang_the_do`) | **Thưởng:** `20` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 10 (`n1_10`) — GÃ ÁO TƠI *(Ác linh cuối Đêm 1 — Linh hồn duy nhất Đ1 nhắc góc bàn)*
- **File SO:** `N1_10_GaAoToi.asset` | **Loại khách:** `EvilSpirit`
- **Ngoại hình (`appearanceNote`):** Đội nón lá sụp che quá mắt, khoác chiếc áo tơi lá cọ ướt mưa đứng lặng lẽ ngoài bậc cửa. Không nhúc nhích lấy một nhịp, giọng nói trầm thấp hơi vọng như vọng qua khe cửa gió.
- **Vật phẩm trên quầy:** **Mấy đồng tiền cũ lạnh buốt** — Đồng tiền cũ xỉn màu đặt ngay ngắn trên quầy, hơi lạnh toát ra làm mặt gỗ quanh đó hơi mờ sương.
- **Suy luận & Vai trò nâng độ khó:** Bề ngoài giả làm khách lỡ đường mưa xin mua `Đèn Hoa Đăng & Thẻ Đò` giống Ông Sáu hay Cụ Đồ Già! Tuy nhiên hắn **không hề ngẩng đầu bỏ nón**, đồng tiền lạnh bất thường, và là **linh hồn duy nhất Đêm 1** bị luồng khí lạ từ góc bàn kéo ánh nhìn, buột miệng hỏi thứ gì tỏa hơi nặng vía ở đó! (Dùng `Soi Bóng`, `Kính Chiếu` hoặc `Ép Khai` sẽ bóc trần ngay).
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n1_10_clue` | `isOnCounterItem`: `false` (dưới vành nón lá & gấu tay áo tơi)
  - `clueTitle`: **Hai hốc mắt đen đặc bùn & dây thừng mục**
  - `clueDescription`: Dưới vành nón không phải mặt người mà là hai hốc mắt đen đặc bùn sông; trong ống tay áo tơi còn kẹp một mẩu dây thừng mục ướt sũng!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Giả khách mưa xin Đèn Hoa Đăng & Thẻ Đò, nhưng đội nón sụp bất động, tiền lạnh buốt và liếc vào góc bàn hỏi thứ gì tỏa khí lạ nặng vía.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Hai hốc mắt đen đặc bùn & dây thừng mục*, chân dung lập tức lộ nguyên hình. |
| **Soi Bóng** | `DistortedOrNone` — "Bóng trên vách vặn xoắn kỳ dị như mớ rong rêu đen đang bò kín khung cửa!" |
| **Ép Khai** | Gầm gừ lộ rõ bản chất ác linh bị luồng khí lạ góc bàn hút tới, muốn cướp vật đó và kéo An xuống sông (`useRevealedPortrait = true`). |
| **Tro Gạo** *(chưa mở Đ1)* | `troGaoExposesCustomer = true`, `troGaoScaresCustomer = false` — Vạch tro bùng khói xám, hắn gầm lên rụt tay lại lộ hốc mắt đen (`useRevealedPortrait = true`). |
| **Hộ Thân** *(chưa mở Đ1)* | Dán dưới quầy; chặn `-1 Dương Khí` nếu lỡ giao lễ. |
| **Tịnh Quán** *(chưa mở Đ1)* | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n1_c10_01` — **Gã Áo Tơi:** "Sang canh rồi mà đèn tiệm này vẫn sáng... Cho tôi mua một bộ <b><color=#E8C56E>Đèn Hoa Đăng & Thẻ Đò</color></b>, đường ra bờ sông tối đen chẳng thấy lối."
  - `n1_c10_02` — **Gã Áo Tơi:** "Mà trong góc bàn kia cậu cất món đồ giấy gì tỏa khí lạ thế... đứng ngoài ngõ gió thổi qua đã nghe nặng vía lắm. Cho tôi ngó thử một chút được không?"
- **Ép Khai (`epKhaiDialogues`):**
  - `n1_c10_ep` — **Gã Áo Tơi:** "Hự...! Thứ hương chết tiệt gì làm rát cả phổi ta thế này! Không biết lão già nhà ngươi dán thứ gì trong góc kia, nhưng khí âm dương dày đặc thế kia là của đáy sông! Đưa đây, không ta kéo cả ngươi xuống nước!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n1_c10_tg` — **Gã Áo Tơi:** "Gừ... tro gạo! Rắc mấy hạt gạo rách mà tưởng chặn nổi ta à?!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — ác linh tuyệt đối không được giao lễ).*
  - **Giao sai món lễ:**
    - `n1_c10_fail_01` — **Gã Áo Tơi:** "Khà khà... đưa đèn cho ta rồi thì bước ra ngõ soi đường cùng ta nào!"
    - `n1_c10_fail_02` — *(Lời dẫn chuyện)*: *Một luồng khí lạnh tanh mùi bùn từ tay áo tơi quật thẳng vào ngực tôi khiến ngọn nến Dương Khí vụt yếu đi.*
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n1_c10_ref_01` — **Gã Áo Tơi:** "Hừ... cứng đầu gớm nhỉ. Ông già nhà ngươi không còn ngồi đây nữa đâu... để xem đêm mai ngươi cản nổi mấy kẻ ngoài bến!"
    - `n1_c10_ref_02` — *(Lời dẫn chuyện)*: *Chiếc nón lá chìm khuất vào màn sương sông đặc quánh ngoài ngõ.*
  - **Trấn yểm (ĐÚNG):**
    - `n1_c10_exo_01` — **Gã Áo Tơi:** "Áaa!! Lửa bùa cháy rụi áo tơi của ta rồi! Khí lạ trong tiệm ngươi còn gọi nhiều kẻ dữ hơn tới vào đêm sau đấy!"
    - `n1_c10_exo_02` — *(Lời dẫn chuyện)*: *Làn khói đỏ son bùng lên đẩy bật gã áo tơi ra khỏi hiên; tiếng gào khàn đặc tắt lịm giữa tiếng mưa đêm.*

- **Quyết định đúng:** `Exorcise` hoặc `Refuse` | **Thưởng:** `25` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

## 4. TỔNG HỢP PHÂN BỔ ĐÊM 1

- **Tiền Vàng & Nhang Đèn (`tien_vang`):** 2 khách (`n1_01`, `n1_08`)
- **Quần Áo Giấy (`quan_ao_giay`):** 2 khách (`n1_04`, `n1_07`)
- **Ngựa & Hình Nhân Giấy (`ngua_nha_giay`):** 1 khách (`n1_02`)
- **Đèn Hoa Đăng & Thẻ Đò (`hoa_dang_the_do`):** 2 khách (`n1_05`, `n1_09`)
- **Chỉ `Refuse` (Từ chối / Tiễn khách):** 1 khách (`n1_03` Chú Bảy)
- **`Exorcise` hoặc `Refuse`:** 2 khách (`n1_06`, `n1_10`)
- **Chiếc Đò Giấy Không Người (`do_khong_nguoi`):** `0` (ẩn hoàn toàn).
- **Tổng Hương Hỏa cơ bản:** `175` HH (tối đa `+70` HH thưởng không dùng bùa; Trấn yểm đúng ác linh được thưởng thêm `+10` HH so với Từ chối).
