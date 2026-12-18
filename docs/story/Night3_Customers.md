# ĐÊM 3 (13/7 ÂM LỊCH) – KẺ GIẢ DẠNG & MẢNH NHẬT KÝ

> **Tài liệu Kịch bản & Giải đố Chuẩn hóa (Narrative & Puzzle Design)**  
> **Dự án:** Ngã Ba Hóa Vàng  
> **Bám sát:** `docs/GDD.md`, `RULES.md`, `docs/handoff/coder.md`, `docs/handoff/writer.md`  
> **Trạng thái:** Bản nháp chờ duyệt (xong Đêm 3 mới triển khai tiếp Đêm 4)

---

## 1. TỔNG QUAN ĐÊM 3

### 1.1. Thông số NightConfig (`NightConfig_03.asset`)
- **Đêm số:** `3` — **Ngày âm:** `13/7 Âm lịch` — **Tiêu đề:** `Kẻ Giả Dạng & Mảnh Nhật Ký`
- **Mục tiêu đêm (`nightObjectiveHint`):** Bước ngoặt cốt truyện. Độ ngụy trang của ác linh tăng mạnh (bề ngoài sạch sẽ, ăn nói khéo léo hơn); đặc biệt xuất hiện **Vị Khách Đặc Biệt (`n3_08` – Bóng Giả Ông Nội)** mang theo vật ông nội để lại. Khi **vạch trần thành công** (bằng `Bùa Ép Khai` hoặc `Bùa Tro Gạo`) và xử lý đúng, An thu được **Trang Nhật Ký Bị Xé của ông nội** cùng **1 Bùa Hộ Thân**.
- **Không khí / Thời tiết:** Mưa rả rích nặng hơn, sương xanh rêu phủ sát ô cửa (`rainIntensity = 0.60`), ánh đèn dầu tối ấm và dễ chập chờn khi có ác linh tới gần.
- **Số lượng khách:** **10 vị khách** (không hiển thị bộ đếm số khách còn lại trên HUD).
- **Quy tắc Lore xuyên suốt (BẮT BUỘC):**
  1. **Chiếc Đò Giấy Không Người** vẫn **ẩn hoàn toàn** khỏi danh sách Giao Món Lễ ở Đêm 3 (chỉ hiện Đêm 4 khi thủ phạm hỏi mượn).
  2. **Các vong lành và ác linh KHÔNG biết rõ chi tiết về "Chiếc Đò Giấy Không Người" hay công dụng của nó.** Họ chỉ cảm nhận mơ hồ một nguồn khí/vía nặng hoặc khác lạ tỏa ra từ góc bàn tối. *(Đặc biệt ở Khách #8, chính chi tiết "ông nội" lại tỏ ra ngạc nhiên, không biết thứ trong góc bàn là gì trở thành manh mối suy luận chí mạng vạch trần kẻ giả dạng!)*

### 1.2. Cơ cấu 10 vị khách Đêm 3
- **Người quen đầu ngõ (`RegularCustomer`):** `1/10` — **Chú Bảy** (`n3_03`), giữ đúng tỷ lệ thiểu số, gieo manh mối dẫn trực tiếp tới Khách Đặc Biệt #8 và Thủ phạm Đêm 4.
- **Khách lạ / Vãng lai người sống (`LivingNormal`):** `3/10` — **Anh Đạt** (`n3_01` – Red Herring thợ điện ướt mưa & tắt đèn pin), **Ông Tám** (`n3_06` – Red Herring người huyện bên giọng trầm buồn đi giỗ em), **Cô Nguyệt** (`n3_09` – nhịp nghỉ sau cao trào Khách #8).
- **Vong linh thiện vãng lai (`BenevolentSpirit`):** `2/10` — **Cô Sợi** (`n3_04` – vong thợ may), **Chú Tư Kéo Nhị** (`n3_07` – vong nghệ nhân hát xẩm, báo tin bóng áo nâu đứng rình ngoài ngõ).
- **Người sống mang tội / Kẻ nói dối (`GuiltyLiar`):** `1/10` — **Chị Thơm** (`n3_02` – con buôn giả nhà có tang lừa mua chịu & gạ đổi bùa; **chỉ được Từ chối, CẤM Trấn yểm**).
- **Ác linh / Kẻ giả dạng (`EvilSpirit`):** `3/10` — **Bà Cụ Đội Khăn Mỏ Quạ** (`n3_05`), **"Ông Nội" — Khách Đặc Biệt (`n3_08`, `isNight3SpecialGuest = true`)**, và **Kẻ Đội Nón Cũ** (`n3_10` – thử thách cuối đêm để người chơi có thể trải nghiệm ngay **Bùa Hộ Thân** vừa nhận!).

### 1.3. Trạng thái 6 Lá Bùa tại Đêm 3
| Lá bùa (`TalismanType`) | Nhóm | Trạng thái Đêm 3 | Ghi chú sử dụng |
| :--- | :--- | :--- | :--- |
| **Bùa Kính Chiếu** (`KinhChieu`) | Soi | Đã mở (từ Đêm 1) | Soi dấu vết ẩn trên người hoặc vật phẩm. *(Lưu ý: soi Kính Chiếu lên Khách #8 giúp phát hiện mảnh giấy mực đỏ & bùa cháy sém trong nếp áo rách, nhưng để **vạch trần & giật lại vật phẩm** theo cơ chế `IsExposed`, cần dùng `Ép Khai` hoặc `Tro Gạo`!).* |
| **Bùa Soi Bóng** (`SoiBong`) | Soi | Đã mở (từ Đêm 1) | Chiếu bóng lên vách (`Normal` / `FaintSpirit` / `DistortedOrNone`). |
| **Bùa Ép Khai** (`EpKhai`) | Ép khai | Đã mở (từ Đêm 1) | Buộc khai thật (`IsExposed = true`). **Có thể dùng để vạch trần Khách Đặc Biệt #8**, nhưng nhớ mua bổ sung ở cửa hàng cuối Đêm 3 để còn ít nhất 1 lá cho Đêm 4! |
| **Bùa Tro Gạo** (`TroGao`) | Ép khai | Đã mở (từ Đêm 2) | Làm lộ sơ hở Ác linh (`troGaoExposesCustomer = true`, `IsExposed = true`) — **rất lợi để vạch trần Khách Đặc Biệt #8 mà vẫn tiết kiệm được Bùa Ép Khai cho Đêm 4!** Phạt `-10 HH` nếu dùng nhầm lên người sống/vong thiện. |
| **Bùa Hộ Thân** (`HoThan`) | Phòng thủ | **MỚI MỞ TỪ KHÁCH #8** | Thưởng `+1 lá` khi vạch trần & xử lý đúng **Khách Đặc Biệt (`n3_08`)**; sau đó có thể dán ngay xuống dưới quầy từ Khách #9–#10 (không dùng trực tiếp lên khách; tự cháy chặn 1 lần mất `-1 Dương Khí` nếu đoán sai). |
| **Bùa Tịnh Quán** (`TinhQuan`) | Phòng thủ | Mở ở **Cửa hàng cuối đêm** | `isInterNightOnly = true` — chỉ dùng giữa 2 đêm để hồi `+1 Dương Khí`, không dùng lên khách. |

### 1.4. Quy ước kỹ thuật cho nhánh thoại & Xem lại thoại
- **Tách riêng lời dẫn chuyện:** Mọi câu mô tả hành động/hiện tượng đặt ở dòng `DialogueLineData` riêng với `speakerName = ""` (*in nghiêng*), tuyệt đối không nhét ngôi thứ 3 vào lời nói nhân vật.
- **Đầy đủ 4 nhánh Kết quả cho mọi khách:** `Giao đúng món lễ`, `Giao sai món lễ`, `Từ chối / Tiễn khách`, `Trấn yểm` (riêng Khách Đặc Biệt #8 tách rõ thêm 2 trạng thái **Đã vạch trần** vs **Chưa vạch trần** khi `Trấn yểm` / `Từ chối`).
- **Xem lại thoại (`CustomerPortraitButton`):** Bấm chân dung khách ở pha `InspectAndDecide` để mở lại toàn bộ thoại đã nghe.

### 1.5. Hội thoại mở đầu Đêm 3 (`nightIntroDialogues`)
1. `n3_intro_01` — **An:** "Đêm 13 tháng Bảy. Mưa lạnh không ngớt, sương ngoài Bến Cũ trườn qua bậc cửa dày đặc như khói."
2. `n3_intro_02` — **An:** "Lời đe dọa đêm qua cứ văng vẳng trong đầu... Nếu gặp kẻ giả dạng mang theo đồ liên quan đến <color=#B83227>ông nội</color>, phải dùng <color=#E8C56E>Bùa Ép Khai</color> hoặc <color=#E8C56E>Bùa Tro Gạo</color> vạch trần nguyên hình trước khi đuổi, may ra mới giữ lại được manh mối."

### 1.6. Các trang Sổ Hóa Vàng mới trong Đêm 3 (`LedgerEntrySO`)
| Asset / `entryId` | Tab (`LedgerTabType`) | Điều kiện mở | Tiêu đề & Nội dung tóm tắt |
| :--- | :--- | :--- | :--- |
| `Ledger_09_BongAoNauBenCu.asset` (`journal_n3_spotted_coat`) | `JournalAndEvidence` | Mở sau khi xử lý đúng Khách #3 (**Chú Bảy**) | **Bóng áo nâu & Gã quấn vải cổ tay:** Chập tối chú Bảy thoáng thấy bóng người mặc chiếc áo nâu giống hệt ông nội đi gần Bến Cũ, gọi mãi không quay đầu. Chiều nay ở quán nước đầu cầu lại xuất hiện một gã lạ mặt, <color=#B83227>cổ tay phải quấn vải trắng kín mít</color>, cứ dò hỏi xem tiệm vàng mã Ngã Ba có mở cửa tới Rằm không. |
| `Ledger_10_TrangNhatKyOngNoi.asset` (`journal_n3_grandpa_diary`) | `JournalAndEvidence` | Mở khi **vạch trần & xử lý đúng Khách Đặc Biệt #8** (`HasDiaryPage = true`) | **Trang Nhật Ký Bị Xé của ông nội:** *"...Đêm Rằm 15 năm trước, chuyến đò chìm giữa bão, bố mẹ thằng An không qua khỏi. Ta vớt được cháu lên nhưng hơi thở nó đã cạn. Không còn cách nào khác, ta đành thắp bảy ngọn nến đỏ làm <color=#B83227>Lễ Thế Mạng</color> đổi tuổi thọ mình giữ mạng cho cháu. Cái giá là An quên sạch đêm ấy, còn ta phải gánh món nợ âm dương. Nay hạn đã hết, ta phải đi. Chỉ tiếc kẻ gây ra tai họa năm xưa từng rình thấy ta làm lễ — nếu hắn mò tới tiệm, sống chết đừng giao thứ trên góc bàn cho hắn!"* |

---

## 2. BẢNG TỔNG HỢP NHANH 10 KHÁCH ĐÊM 3

| # | ID | Tên hiển thị | Loại khách (`CustomerType`) | Vật phẩm đặt quầy | Manh mối ẩn (`KinhChieu`) | Bóng (`SoiBong`) | Tro Gạo (`TroGao`) | Quyết định đúng | Thưởng (+Bonus) | Vai trò Puzzle / Lore |
| :-: | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :---: | :--- |
| 1 | `n3_01` | **Anh Đạt** (Thợ sửa điện) | `LivingNormal` | Đèn pin hết pin & tờ tiền ướt mưa | Thẻ công nhân điện lực & vết cháy xém găng tay cao su | `Normal` | Phạt `-10 HH` (bực/giật mình) | Giao **Ngựa & Hình Nhân Giấy** | `15` (+`5`) | **Red Herring #1:** Vừa đi qua cột điện Bến Cũ, đèn pin tắt phụt dễ gây hiểu nhầm. |
| 2 | `n3_02` | **Chị Thơm** (Buôn hương dạo) | `GuiltyLiar` | Tờ tiền rách dán băng dính mờ | Mấy bó hương mốc nhét đầy trong giỏ (đi lừa đổi đồ bán lại) | `Normal` | Phạt `-10 HH` (la lối ầm ĩ) | **Từ chối / Tiễn khách** *(Cấm Trấn yểm)* | `25` (+`10`) | **`GuiltyLiar` Đêm 3:** Nói sai tục món lễ (đòi Tiền Vàng thả sông dẫn đường) & gạ đổi bùa. |
| 3 | `n3_03` | **Chú Bảy** (Hàng xóm) | `RegularCustomer` | Ấm nước vối nóng | Chiếc bật lửa cũ của ông nội chú nhặt được ở đầu ngõ | `Normal` | Phạt `-10 HH` (giật mình) | **Từ chối / Tiễn khách** | `15` (+`5`) | **Người quen duy nhất Đ3:** Báo tin bóng áo nâu Bến Cũ & gã quấn vải cổ tay (mở `Ledger_09`). |
| 4 | `n3_04` | **Cô Sợi** | `BenevolentSpirit` | Cuộn chỉ trắng lạnh sương sạch sẽ | Chiếc đê khâu đồng cũ ở ngón trỏ (không bùn tanh) | `FaintSpirit` | Phạt `-10 HH` (sợ rụt tay) | Giao **Quần Áo Giấy** | `20` (+`10`) | **Vong thiện #1:** Cảm nhận mơ hồ góc bàn có hơi ấm nặng vía của người từng cứu mạng người. |
| 5 | `n3_05` | **Bà Cụ Khăn Mỏ Quạ** | `EvilSpirit` | Mấy đồng xu cũ bọc giấy báo rỉ bùn | Gót chân thâm phù nước & móng tay nhét bùn đen | `DistortedOrNone` | **Lộ sơ hở** (rít khàn) | **Trấn yểm** hoặc **Từ chối** | `25` (+`10`) | **Ác linh #1:** Ngụy trang bà cụ hiền hậu đi lễ chùa, lỡ miệng thèm hơi khí lạ góc bàn. |
| 6 | `n3_06` | **Ông Tám** (Khách huyện bên) | `LivingNormal` | Tờ tiền ấm & nắm hương gãy nửa | Tờ vé xe khách tỉnh còn mới trong túi áo | `Normal` | Phạt `-10 HH` (sững sờ) | Giao **Đèn Hoa Đăng & Thẻ Đò** | `20` (+`10`) | **Red Herring #2:** Giọng trầm buồn, áo ướt vai giống vong; thật ra là người sống sang giỗ em. |
| 7 | `n3_07` | **Chú Tư Kéo Nhị** | `BenevolentSpirit` | Miếng nhựa thông cũ thơm mùi gỗ | Đầu ngón tay chai sần kéo đàn, sạch không vết bùn | `FaintSpirit` | Phạt `-10 HH` (buồn lùi lại) | Giao **Tiền Vàng & Nhang Đèn** | `20` (+`10`) | **Vong thiện #2:** Cảnh báo thấy bóng mặc áo nâu đứng ngoài ngõ tập bắt chước dáng ông cụ! |
| 8 | `n3_08` | **"Ông Nội"** *(Khách Đặc Biệt)* | `EvilSpirit` (`isNight3SpecialGuest`) | Hộp diêm sắt cũ của ông nội rỉ nước bùn | **Mảnh giấy mực đỏ bị xé & Bùa Hộ Thân** trong nếp áo rách | `DistortedOrNone` | **Lộ sơ hở** *(Vạch trần!)* | **Vạch trần (`Ép Khai`/`Tro Gạo`) -> Trấn yểm / Từ chối** | `40` (+`10`) | **BƯỚC NGOẶT ĐÊM 3:** Tự xưng ông nội, giục đóng cửa tiệm & không biết vật góc bàn -> Thưởng **Trang Nhật Ký + Bùa Hộ Thân**! |
| 9 | `n3_09` | **Cô Nguyệt** (Khách vãng lai) | `LivingNormal` | Tờ tiền mới khô & nhánh gừng nhỏ | Sổ khám thai gấp gọn trong túi áo | `Normal` | Phạt `-10 HH` (hoảng vía) | Giao **Ngựa & Hình Nhân Giấy** | `15` (+`5`) | **Nhịp thở sau cao trào:** Mẹ đi mua lễ giải hạn cho con gái sắp sinh tháng Cô Hồn. |
| 10 | `n3_10` | **Kẻ Đội Nón Cũ** | `EvilSpirit` | Mảnh vải áo mưa cũ bọc tiền ẩm mùi tanh | Trong mảnh vải toàn **vỏ ốc bùn thối rữa** thay vì tiền | `DistortedOrNone` | **Lộ sơ hở** (khói xanh) | **Trấn yểm** hoặc **Từ chối** | `30` (+`10`) | **Boss chốt Đêm 3:** Khớp món lễ giả vờ thả hoa đăng; báo trước sáng mai có kẻ sống sót năm xưa tìm tới. |

---

## 3. HỒ SƠ CHI TIẾT 10 VỊ KHÁCH ĐÊM 3

> **Quy ước chung cho 2 lá bùa phòng thủ (`HoThan` & `TinhQuan`) tại Đêm 3:**
> - **Bùa Hộ Thân (`HoThan`):** Chưa có từ Khách #1–#7 (trừ khi chơi lại có sẵn). Sau khi **vạch trần & xử lý đúng Khách Đặc Biệt #8 (`n3_08`)**, người chơi nhận ngay `+1 lá` và có thể dán dưới mặt quầy cho Khách #9–#10 (không dùng trực tiếp lên khách; tự cháy chặn `-1 Dương Khí` khi đoán sai).
> - **Bùa Tịnh Quán (`TinhQuan`):** Chỉ dùng tại **Cửa hàng Hương Hỏa giữa 2 đêm** (`isInterNightOnly = true`) để hồi `+1 Dương Khí`, không dùng trực tiếp lên khách.

---

### KHÁCH 1 (`n3_01`) — ANH ĐẠT *(Thợ sửa điện trực đêm)*
- **File SO đề xuất:** `N3_01_AnhDat.asset` | **Loại khách:** `LivingNormal` (Red Herring ướt mưa & tắt đèn pin)
- **Ngoại hình (`appearanceNote`):** Mặc áo mưa bảo hộ màu vàng sờn ướt sũng, đầu đội mũ nhựa, mặt phờ phạc vì trực đêm mưa gió. Khi bước vào hiên, chiếc đèn pin trên tay anh chớp tắt làm khung cửa tối sầm một nhịp.
- **Vật phẩm trên quầy:** **Chiếc đèn pin hết pin & tờ tiền ướt** — Tờ tiền thật hơi ẩm nước mưa, thoảng mùi sắt gỉ và cao su bảo hộ, hoàn toàn không có mùi bùn sông tanh.
- **Suy luận không cần bùa:** Đèn tắt + áo mưa ướt + nhắc vừa đi qua cột điện gần Bến Cũ rất dễ làm người chơi giật mình! Nhưng mùi trên người là **dầu mỡ/sắt gỉ**, tiền ấm hơi tay, và nhu cầu cúng giải hạn sau khi suýt bị điện giật khớp hoàn toàn `Ngựa & Hình Nhân Giấy`.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n3_01_clue` | `isOnCounterItem`: `false` (thẻ đeo cổ & đôi găng tay kẹp thắt lưng)
  - `clueTitle`: **Thẻ công nhân điện lực & găng tay cháy xém**
  - `clueDescription`: Đôi găng cao su còn vết sém đen do tia lửa điện chiều nay — hoàn toàn là người sống vừa thoát nạn lao động.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Thợ trực điện suýt bị phóng điện trên cột gần Bến Cũ, xin mua `Ngựa & Hình Nhân Giấy` về giải hạn; không có mùi bùn hay dấu hiệu âm khí.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Thẻ công nhân điện lực & găng tay cháy xém* — hóa giải ngay nghi ngờ Red Herring. |
| **Soi Bóng** | `Normal` — "Bóng người thợ điện cao ráo đổ rõ nét và vững vàng lên vách tiệm." |
| **Ép Khai** | Thú nhận lúc trèo cột điện sát mép Bến Cũ nhìn xuống thấy sương sông quẩn tròn như có ai gọi tên mình nên hoảng tay suýt ngã (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Bực bội phủi áo mưa bảo hộ. |
| **Hộ Thân** | Chưa mở tại Khách #1 *(bùa dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Cửa hàng cuối đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n3_c1_01` — **Anh Đạt:** "Chào chú em, đèn pin hết sạch pin đúng lúc mưa nặng hạt. Anh mới trèo sửa đường dây ngoài đoạn cột sát <color=#B83227>Bến Cũ</color> về."
  - `n3_c1_02` — **Anh Đạt:** "Chiều nay suýt dính phóng điện một phen hồn vía lên mây. Chú gói giúp anh bộ <color=#E8C56E>Ngựa & Hình Nhân Giấy</color> về làm mâm giải hạn cho yên tâm."
- **Ép Khai (`epKhaiDialogues`):**
  - `n3_c1_ep` — **Anh Đạt:** "Ủa mùi nhang gì mà tỉnh cả ngủ... Nói thật với chú, lúc chiều trèo cột ngay mép sông, anh nghe rõ tiếng ai gọi tên dưới làn sương nên giật tay suýt chạm dây trần. Sợ vợ lo nên anh chẳng dám kể ở nhà!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n3_c1_tg` — **Anh Đạt:** "Này chú em! Người đi sửa điện giữa mưa rét đã khổ rồi, chú còn vãi tro gạo vào mặt anh làm gì thế?!"
- **Các nhánh Kết quả:**
  - **Giao đúng (`ngua_nha_giay`):**
    - `n3_c1_ok` — **Anh Đạt:** "Cảm ơn chú em nhé. Đường dây gần bến dạo này hay chập lắm, đèn tiệm nhớ giữ dầu đầy kẻo tắt ngang chừng."
  - **Giao sai món lễ:**
    - `n3_c1_fail` — **Anh Đạt:** "Ơ cái này đâu phải bộ ngựa hình nhân giải hạn chú em? Thôi anh đang trực ca, để sáng mai rẽ qua chợ mua vậy."
  - **Từ chối / Tiễn khách (Sai):**
    - `n3_c1_ref` — **Anh Đạt:** "Không bán à chú? Hay thấy bộ áo mưa bẩn quá nên chú ngại tiếp?"
  - **Trấn yểm (Sai):**
    - `n3_c1_exo_01` — **Anh Đạt:** "Ối giời ơi! Chú đốt bùa dí vào người sống thế này thì cháy cả áo mưa tôi rồi!"
    - `n3_c1_exo_02` — *(Lời dẫn chuyện)*: *Anh Đạt vội giật lùi ra hiên nhà; lá bùa dùng nhầm lên người dương bùng ngược khói lạnh khiến ngực An nhói buốt.*

- **Quyết định đúng:** `ServeOffering` (`ngua_nha_giay`) | **Thưởng:** `15` HH (+`5` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 2 (`n3_02`) — CHỊ THƠM *(Người buôn hương dạo)*
- **File SO đề xuất:** `N3_02_ChiThom.asset` | **Loại khách:** `GuiltyLiar` (Người sống nói dối trục lợi)
- **Ngoại hình (`appearanceNote`):** Người phụ nữ trạc bốn mươi, mặc áo khoác hoa, xách giỏ nhựa có nắp đậy kín, ăn nói ngọt xớt nhưng mắt liên tục đảo quanh khay bùa giấy của An.
- **Vật phẩm trên quầy:** **Tờ tiền rách dán băng dính mờ** — Tiền thật khô ráo nhưng nhàu rách quá nửa, chị đặt hờ mép quầy rồi ngỏ ý muốn "mua chịu" hoặc đổi lấy vài lá bùa giấy.
- **Suy luận không cần bùa (2 mâu thuẫn rõ rệt):**
  1. **Sai luật Sổ Hóa Vàng:** Bịa chuyện nhà có người mới mất vì đuối nước rồi đòi lấy `Tiền Vàng & Nhang Đèn` để *"thả trôi sông dẫn đường"* — sai hẳn mục đích món lễ (thả sông dẫn đường là `Đèn Hoa Đăng & Thẻ Đò`).
  2. **Động cơ mờ ám:** Đặt tờ tiền rách rồi đòi mua chịu, lại còn gạ xin thêm bùa trên khay của ông nội.
  3. **Quan trọng:** Chị ta là **người sống** (hơi ấm bình thường, bóng rõ nét) -> **CHỈ ĐƯỢC `Refuse` (Từ chối)**, CẤM `Exorcise`!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n3_02_clue` | `isOnCounterItem`: `false` (lộ qua khe hở giỏ nhựa chị xách theo)
  - `clueTitle`: **Bó hương mốc & sớ cũ trong giỏ**
  - `clueDescription`: Trong giỏ chất đầy vàng mã cũ ẩm mốc đi gom từ các tiệm nhỏ về bán lại chợ huyện — chị ta chẳng có tang chế gì, chỉ định lừa thằng cháu chủ tiệm còn non!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Bịa nhà có tang nhưng nói sai hẳn món lễ thả sông, lại gạ mua chịu và hỏi xin bùa trên khay; là **người sống** nên chỉ `Từ chối`, không được `Trấn yểm`.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Bó hương mốc & sớ cũ trong giỏ* — bóc trần ngay trò lừa buôn đồ cũ! |
| **Soi Bóng** | `Normal` — "Bóng người phụ nữ xách giỏ đổ rõ nét bình thường — đây là **người sống**, không phải ma quỷ!" |
| **Ép Khai** | Đỏ mặt lúng túng thú nhận nghe tin ông cụ vắng nhà nên định ghé bịa chuyện lấy chịu vàng mã với xin bùa về bán chợ huyện (`useRevealedPortrait = true`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Tro gạo không có tác dụng với người sống; chị ta chống nạnh la lối ầm ĩ khiến An mất Hương Hỏa. |
| **Hộ Thân** | Chưa mở tại Khách #2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu lỡ bán lễ hoặc Trấn yểm người sống).* |
| **Tịnh Quán** | Chỉ dùng ở Cửa hàng cuối đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n3_c2_01` — **Chị Thơm:** "Em ơi thương chị với, nhà chị vừa có chú út gặp nạn ngoài sông. Lấy gấp giúp chị mấy xấp <color=#E8C56E>Tiền Vàng & Nhang Đèn</color> về <color=#B83227>thả trôi sông dẫn đường</color> cho chú ấy."
  - `n3_c2_02` — **Chị Thơm:** "Chị vội quá quên mang đủ tiền, em cho chị ghi nợ ông cụ nhé... à, tiện thể kỷ niệm chị thêm <color=#B83227>vài lá bùa trên khay kia</color> được không?"
- **Ép Khai (`epKhaiDialogues`):**
  - `n3_c2_ep` — **Chị Thơm:** "Ơ mùi khói gì mà lưỡi chị cứ líu lại... Thôi chị nhận, nhà chị chẳng có ai mất cả! Nghe đồn ông cụ đi vắng, chị tưởng em mới trông tiệm chưa biết gì nên định gạ lấy chịu đồ với xin bùa ông vẽ mang ra chợ huyện bán thôi!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n3_c2_tg` — **Chị Thơm:** "Ối giời ơi làng nước ơi! Người sống vào mua hàng mà nó rắc tro gạo bẩn hết đầu tóc tôi thế này!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — kẻ lừa đảo không được giao lễ).*
  - **Giao sai món lễ:**
    - `n3_c2_fail_01` — **Chị Thơm:** "Khà khà, dễ tính thế! Thôi cảm ơn em trai nhé, bao giờ ông cụ về chị sang trả sau!"
    - `n3_c2_fail_02` — *(Lời dẫn chuyện)*: *Chị Thơm giật vội gói vàng mã nhét vào giỏ rồi chuồn thẳng; mất đồ mà lòng An nặng trĩu vì phá quy tắc tiệm.*
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n3_c2_ref` — **Chị Thơm:** "Xì... trông còn trẻ măng mà khó tính chẳng kém gì ông nội mày! Không bán thì thôi, tôi đi!"
  - **Trấn yểm (Sai — phạm luật đánh người sống):**
    - `n3_c2_exo_01` — **Chị Thơm:** "Á! Đồ mất dạy, mày dám lấy bùa lửa dí vào mặt người sống à?! Tao la toáng lên cho cả ngõ biết!"
    - `n3_c2_exo_02` — *(Lời dẫn chuyện)*: *Lá bùa phạm luật người dương bùng ngược hơi lạnh táp vào mặt An, ngọn nến trên quầy sụt hẳn xuống.*

- **Quyết định đúng:** `Refuse` *(KHÔNG chấp nhận `Exorcise`)* | **Thưởng:** `25` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 3 (`n3_03`) — CHÚ BẢY *(Hàng xóm đầu ngõ — Người quen duy nhất Đêm 3)*
- **File SO đề xuất:** `N3_03_ChuBay.asset` | **Loại khách:** `RegularCustomer` (Cốt truyện chính — Gieo manh mối Khách #8 & Đêm 4)
- **Ngoại hình (`appearanceNote`):** Mặc áo tơi nhựa cũ, mặt hớt hải lo âu hơn hẳn hai đêm trước, tay ôm ấm tích nước vối nóng bọc vải bông.
- **Vật phẩm trên quầy:** **Ấm nước vối nóng** — Nước vối thơm ấm chú mang sang cho An uống giữ tỉnh táo suốt đêm 13; chú không mua hàng.
- **Suy luận không cần bùa:** Người quen ghé thăm đưa nước nóng và báo tin lạ, **không mua hàng** -> chọn `Từ chối / Tiễn khách` lịch sự.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n3_03_clue` | `isOnCounterItem`: `false` (trong túi áo ngực chú Bảy)
  - `clueTitle`: **Chiếc bật lửa cũ của ông nội**
  - `clueDescription`: Chiếc bật lửa đồng cũ ông nội luôn mang theo người — chú Bảy nhặt được ở gần đầu ngõ lúc chập tối khi đuổi theo cái bóng mặc áo nâu!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Chú Bảy không mua vàng mã -> `Từ chối / Tiễn khách`. Hai manh mối cực quan trọng:
  1. Chập tối chú thấy **bóng người mặc áo nâu giống hệt ông nội** gần Bến Cũ, gọi mãi không quay đầu (cảnh báo cho Khách #8!).
  2. Chiều nay có **gã lạ mặt quấn vải trắng kín cổ tay phải** dò hỏi tiệm vàng mã ở quán nước đầu cầu (khớp vết sẹo cổ tay Ông Năm Chèo kể ở Đêm 2 -> nối thẳng sang Thủ phạm Đêm 4!).

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Chiếc bật lửa cũ của ông nội* trong túi chú — xác nhận bóng áo nâu ngoài ngõ chắc chắn dính dáng tới đồ của ông! |
| **Soi Bóng** | `Normal` — "Bóng chú Bảy đổ rõ nét, ấm áp trên vách gỗ." |
| **Ép Khai** | Nhớ thêm giọng nói của gã quấn vải cổ tay nghe rất quen, giống một người từng bỏ làng đi biệt tích ngay sau năm chìm đò (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Giật mình suýt làm rơi ấm nước vối. |
| **Hộ Thân** | Chưa mở tại Khách #3 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Cửa hàng cuối đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n3_c3_01` — **Chú Bảy:** "An ơi, chú mang ấm nước vối nóng sang cho cháu uống đỡ lạnh. Chú không mua gì đâu, nhưng có hai chuyện lạ lắm chú phải sang báo ngay kẻo không kịp."
  - `n3_c3_02` — **Chú Bảy:** "Chiều nay ở quán đầu cầu có gã lạ mặt, <color=#B83227>cổ tay phải quấn vải trắng kín mít</color>, cứ hỏi dò tiệm nhà mình. Tới chập tối chú lại thoáng thấy <color=#B83227>bóng ai mặc áo nâu giống hệt ông mày</color> đi gần Bến Cũ, gọi khản cổ mà không quay đầu! Cháu giữ ấm nước rồi tiễn chú về kẻo muộn."
- **Ép Khai (`epKhaiDialogues`):**
  - `n3_c3_ep` — **Chú Bảy:** "Khói gì nồng thế cháu... À nhắc cái gã quấn vải cổ tay ấy, lúc hắn quay lưng đi chú nghe giọng lờ mờ quen lắm — cứ như người từng sống ở xóm này rồi <color=#B83227>bỏ biệt xứ ngay sau năm lật đò</color> ấy!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n3_c3_tg` — **Chú Bảy:** "Úi giời thằng An! Chú chạy mưa sang báo tin cho mày mà mày rắc tro gạo vào người chú thế à?!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — chú Bảy không mua hàng).*
  - **Giao sai món lễ:**
    - `n3_c3_fail` — **Chú Bảy:** "Ơ chú đã bảo chú mang nước vối sang chứ có mua lễ lạt gì đâu? Cháu sao cứ thất thần thế..."
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n3_c3_ref` — **Chú Bảy:** "Ừ chú về đây. Đêm nay dù thấy <color=#B83227>ai trông quen đến mấy</color>, cháu cũng nhớ mở mắt cho tinh đấy nhé!"
  - **Trấn yểm (Sai):**
    - `n3_c3_exo_01` — **Chú Bảy:** "Trời đất ơi An! Chú Bảy bằng xương bằng thịt mà mày cũng đốt bùa trấn à?!"
    - `n3_c3_exo_02` — *(Lời dẫn chuyện)*: *Chú Bảy hốt hoảng lùi vội ra bậc cửa; lá bùa phạm người dương dội ngược luồng lạnh làm An rùng mình.*

- **Quyết định đúng:** `Refuse` | **Thưởng:** `15` HH (+`5` không bùa) | **Phạt sai:** `-1` Dương Khí.
- **Mở khóa Sổ Hóa Vàng:** `Ledger_09_BongAoNauBenCu.asset` (`journal_n3_spotted_coat`).

---

### KHÁCH 4 (`n3_04`) — CÔ SỢI *(Vong linh thợ may)*
- **File SO đề xuất:** `N3_04_CoSoi.asset` | **Loại khách:** `BenevolentSpirit` (Vong linh thiện vãng lai)
- **Ngoại hình (`appearanceNote`):** Cô gái trẻ mặc áo cánh vải phin bạc màu, gầy mảnh, đôi bàn tay trắng xanh đặt khẽ lên mép gỗ có mấy nốt kim khâu mờ, giọng nhỏ nhẹ lễ phép.
- **Vật phẩm trên quầy:** **Cuộn chỉ trắng lạnh sương** — Cuộn chỉ quấn trên ống gỗ nhỏ, mát lạnh như sương khuya nhưng sạch tinh, thoảng mùi vải hồ cũ chứ không có mùi bùn sông.
- **Suy luận không cần bùa:** Dấu hiệu vong linh thiện thanh sạch (lạnh nhẹ, không mùi bùn, lời kể hiền lành nhất quán), xin `Quần Áo Giấy` để chống lạnh tháng Bảy. *(Đúng quy tắc lore mới: chỉ cảm nhận mơ hồ hơi ấm nặng vía từ góc bàn, hoàn toàn không biết vật đó là gì).*
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n3_04_clue` | `isOnCounterItem`: `false` (ngón trỏ tay phải)
  - `clueTitle`: **Chiếc đê khâu bằng đồng cũ**
  - `clueDescription`: Chiếc đê đồng mòn bóng vì nhiều năm cầm kim khâu — một vong linh thợ may hiền lành mất sớm vì lao lực, không mang oán khí.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Vong thiện thợ may, đồ đặt quầy sạch sẽ lạnh sương, xin `Quần Áo Giấy`.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Chiếc đê khâu bằng đồng cũ* — xác nhận vong linh thiện vô hại. |
| **Soi Bóng** | `FaintSpirit` — "Bóng cô gái mảnh mai mờ nhạt như sợi khói trắng trên vách — Vong linh thiện." |
| **Ép Khai** | Khẽ mỉm cười buồn kể mình mất vì đổ bệnh bên máy khâu, tháng Bảy về qua ngõ thấy đèn dầu ấm nên ghé xin manh áo (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Rụt tay lại đầy tủi thân và sợ hãi. |
| **Hộ Thân** | Chưa mở tại Khách #4 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Cửa hàng cuối đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n3_c4_01` — **Cô Sợi:** "Chào cậu chủ nhỏ... Cả đời tôi khâu áo cho người ta, tới lúc đi rồi chỉ còn tấm áo mỏng này. Đêm 13 gió buốt quá, cậu hóa giúp tôi một bộ <color=#E8C56E>Quần Áo Giấy</color> được không?"
  - `n3_c4_02` — **Cô Sợi:** "Tôi chỉ còn cuộn chỉ trắng này đặt lại làm duyên... Ông cụ nhà cậu trước vẫn hay thương người lỡ đường."
- **Ép Khai (`epKhaiDialogues`):**
  - `n3_c4_ep` — **Cô Sợi:** "Hương dẫn hồn ấm quá... Tôi mất sớm vì lao lực trong xưởng may trên phố huyện, không phải người ở bến sông này đâu. Chỉ thấy đêm nay ngoài ngõ toàn hơi lạnh tanh, cậu cẩn thận kẻo mở nhầm cửa."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n3_c4_tg` — **Cô Sợi:** "Ôi... đừng rắc tro gạo! Tôi không có ác ý gì đâu, sao cậu lại xua đuổi tôi..."
- **Các nhánh Kết quả:**
  - **Giao đúng (`quan_ao_giay`):**
    - `n3_c4_ok` — **Cô Sợi:** "Ấm áp quá, đa tạ cậu chủ nhỏ. Góc bàn kia tỏa ra <color=#B83227>luồng vía sâu mà ấm buồn lạ lắm</color>, cứ như mang tâm nguyện của người già từng cứu người vậy... Chúc cậu bình yên qua đêm nay."
  - **Giao sai món lễ:**
    - `n3_c4_fail` — **Cô Sợi:** "Thứ này đâu khoác lên cho đỡ rét được cậu ơi... Thôi tôi xin phép đi kẻo làm phiền tiệm."
  - **Từ chối / Tiễn khách (Sai):**
    - `n3_c4_ref` — **Cô Sợi:** "Cậu không hóa áo cho tôi sao... Phải rồi, đêm 13 ai cũng sợ người cõi âm. Tôi đi đây..."
  - **Trấn yểm (Sai):**
    - `n3_c4_exo_01` — **Cô Sợi:** "Á... rát quá! Tôi chỉ là vong lành qua đường thôi mà, sao cậu nỡ đốt bùa đánh tôi..."
    - `n3_c4_exo_02` — *(Lời dẫn chuyện)*: *Bóng cô gái tan vội trong làn khói buồn; làm tổn thương vong thiện khiến ngọn nến trên quầy yếu đi rõ rệt.*

- **Quyết định đúng:** `ServeOffering` (`quan_ao_giay`) | **Thưởng:** `20` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 5 (`n3_05`) — BÀ CỤ KHĂN MỎ QUẠ
- **File SO đề xuất:** `N3_05_BaCuKhanMoQua.asset` | **Loại khách:** `EvilSpirit` (Ác linh ngụy trang bà cụ đi lễ)
- **Ngoại hình (`appearanceNote`):** Dáng người nhỏ thó trùm khăn mỏ quạ đen, mặc áo dài nâu cũ, lưng hơi khom xuống quầy, giọng nói the thé nhưng cố tỏ ra hiền hậu chậm rãi.
- **Vật phẩm trên quầy:** **Mấy đồng xu cũ bọc giấy báo** — Mẩu giấy báo thấm ướt vệt nước sẫm từ bên trong, đặt xuống quầy lập tức dậy lên mùi bùn sông tanh lợm dù bà cố lấy tay che lại.
- **Suy luận không cần bùa:**
  1. Tiền bọc giấy báo rỉ nước đen có **mùi bùn sông tanh lợm** — trái hẳn lời bà nói đi lễ chùa làng về.
  2. Miệng xin `Tiền Vàng & Nhang Đèn` nhưng mắt cứ liếc chằm chằm góc bàn tối, buột miệng thèm thuồng trước *"hơi khí nặng vía"* tỏa ra ở đó. *(Đúng quy tắc lore mới: không biết Chiếc Đò là gì, chỉ bị luồng khí mạnh thu hút).*
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n3_05_clue` | `isOnCounterItem`: `false` (dưới vạt áo & đầu ngón tay)
  - `clueTitle`: **Gót chân phù nước & móng tay đen bùn**
  - `clueDescription`: Dưới vạt áo nâu là đôi bàn chân sưng trắng không mang dép, dính bết bùn sông; các móng tay dài đen kịt mùi rong thối!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Giả bà cụ đi chùa mua `Tiền Vàng & Nhang Đèn`, nhưng tiền bọc giấy báo rỉ mùi bùn tanh, lại hỏi chuyện cúng ngoài Bến Cũ và thèm thuồng khí lạ góc bàn.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Gót chân phù nước & móng tay đen bùn*, chuyển chân dung lộ nguyên hình. |
| **Soi Bóng** | `DistortedOrNone` — "Bóng đổ lên vách không phải bà cụ còng lưng, mà là một thân hình cao lênh khênh, tóc ướt xõa kín mặt!" |
| **Ép Khai** | Giọng hiền lành vỡ tan thành tiếng cười rít khàn đặc, thừa nhận bị luồng khí nặng góc bàn kéo lên bờ (`useRevealedPortrait = true`). |
| **Tro Gạo** | `troGaoExposesCustomer = true`, `troGaoScaresCustomer = false` — Khăn mỏ quạ bốc khói xám tuột xuống, để lộ gương mặt phù nước trắng bệch (`useRevealedPortrait = true`). |
| **Hộ Thân** | Chưa mở tại Khách #5 *(dán dưới quầy; chặn `-1 Dương Khí` nếu lỡ giao lễ).* |
| **Tịnh Quán** | Chỉ dùng ở Cửa hàng cuối đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n3_c5_01` — **Bà Cụ Khăn Mỏ Quạ:** "Cháu ơi, bà đi lễ tối ngoài chùa về muộn quá. Gói giúp bà một xấp <color=#E8C56E>Tiền Vàng & Nhang Đèn</color> về cúng trong nhà nhé."
  - `n3_c5_02` — **Bà Cụ Khăn Mỏ Quạ:** "Mà tiệm nhà cháu đặt thứ gì trong góc tối kia mà <color=#B83227>khí nặng lạ quá</color>... bà đứng đây tự dưng cứ muốn bước hẳn vào trong ngó xem..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n3_c5_ep` — **Bà Cụ Khăn Mỏ Quạ:** "Khè... khè... khói hương rát quá! Bà nào đi chùa ở cái giờ này! Thứ trong góc kia tỏa <color=#B83227>hơi âm dương dày đặc</color> gọi cả bọn ta từ đáy Bến Cũ mò lên đây!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n3_c5_tg` — **Bà Cụ Khăn Mỏ Quạ:** "Áaa! Tro gạo cháy rách cả khăn của ta rồi! Thằng ranh con mắt tinh gớm!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — ác linh không được giao lễ).*
  - **Giao sai món lễ:**
    - `n3_c5_fail_01` — **Bà Cụ Khăn Mỏ Quạ:** "Hí hí... cháu ngoan lắm, đưa tay ra đây cho bà nắm nào!"
    - `n3_c5_fail_02` — *(Lời dẫn chuyện)*: *Mười đầu ngón tay lạnh buốt đen bùn bất ngờ quặp lấy cổ tay An, luồng âm khí lạnh toát tràn vào gian tiệm.*
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n3_c5_ref_01` — **Bà Cụ Khăn Mỏ Quạ:** "Hừ... chẳng thèm bán cho người già sao? Cứ ngồi đó mà chờ, lát nữa có kẻ giống người thân nhà mày tới gõ cửa đấy!"
    - `n3_c5_ref_02` — *(Lời dẫn chuyện)*: *Cái lưng khom bỗng duỗi thẳng lênh khênh rồi biến mất sau màn mưa mù ngoài ngõ.*
  - **Trấn yểm (ĐÚNG):**
    - `n3_c5_exo_01` — **Bà Cụ Khăn Mỏ Quạ:** "Áaa!! Lửa bùa thiêu cháy tóc ta rồi! Đêm 13 này mày không thoát nổi đâu!"
    - `n3_c5_exo_02` — *(Lời dẫn chuyện)*: *Ánh lửa đỏ son bùng lên làm mảnh khăn mỏ quạ cháy rụi thành tro đen; tiếng rít chói tai tắt ngấm trong gió mưa.*

- **Quyết định đúng:** `Exorcise` hoặc `Refuse` | **Thưởng:** `25` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 6 (`n3_06`) — ÔNG TÁM *(Khách huyện bên)*
- **File SO đề xuất:** `N3_06_OngTam.asset` | **Loại khách:** `LivingNormal` (Red Herring giọng trầm buồn & áo ướt vai)
- **Ngoại hình (`appearanceNote`):** Người đàn ông tầm năm mươi tuổi, mặc áo sơ mi sẫm ướt đẫm hai vai vì mưa tạt, gương mặt khắc khổ, giọng nói trầm đục chậm rãi (dễ gây cảm giác rờn rợn như vong linh).
- **Vật phẩm trên quầy:** **Tờ tiền ấm & nắm hương gãy nửa** — Tiền giấy khô ráo ấm hơi người, đặt cạnh bó hương mới mua ngoài phố bị gãy vì trượt chân trên đường đất.
- **Suy luận không cần bùa:** Dù giọng trầm buồn và vai áo ướt mưa, nhưng ông có hơi thở rõ, tiền ấm khô ráo, không mùi bùn sông, và mua `Đèn Hoa Đăng & Thẻ Đò` để sáng mai thả ngoài **bến đò huyện bên** nhân ngày giỗ em gái — hoàn toàn khớp luật Sổ Hóa Vàng!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n3_06_clue` | `isOnCounterItem`: `false` (thò mép từ túi áo ngực)
  - `clueTitle`: **Tờ vé xe khách tỉnh còn mới**
  - `clueDescription`: Vé xe khách tuyến liên huyện in ngày hôm nay `13/7` — hoàn toàn là người sống lặn lội đường xa về cúng giỗ.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Người sống từ huyện bên về giỗ em gái, xin `Đèn Hoa Đăng & Thẻ Đò` thả bến huyện sáng mai; giọng buồn nhưng lời kể rõ ràng, không dấu hiệu âm khí.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Tờ vé xe khách tỉnh còn mới* — khẳng định 100% người sống đường xa. |
| **Soi Bóng** | `Normal` — "Bóng người đàn ông đứng ngay ngắn, đổ đậm lên vách gỗ." |
| **Ép Khai** | Khẽ trầm giọng thú nhận em gái mất hồi còn trẻ trong một trận lũ ở quê ngoại, năm nào tới tháng Bảy ông cũng về thả đèn mà chẳng dám kể ai vì sợ bạn bè cười yếu lòng (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Sững người phủi vai áo, nét mặt buồn xen lẫn giận dữ. |
| **Hộ Thân** | Chưa mở tại Khách #6 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Cửa hàng cuối đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n3_c6_01` — **Ông Tám:** "Chào cậu. Tôi đi xe khách từ huyện bên sang tới đây thì trời đổ mưa, tìm mãi mới thấy tiệm còn đèn."
  - `n3_c6_02` — **Ông Tám:** "Cậu bán cho tôi một bộ <color=#E8C56E>Đèn Hoa Đăng & Thẻ Đò</color>. Mai giỗ cô em gái mất sớm, tôi định ra bến huyện thả sớm cho kịp giờ."
- **Ép Khai (`epKhaiDialogues`):**
  - `n3_c6_ep` — **Ông Tám:** "Mùi nhang gì cay mắt quá cậu... Em gái tôi mất trong trận lũ quê ngoại hồi còn con gái. Năm nào tháng Bảy tôi cũng lẳng lặng bắt xe sang thả cho nó ngọn đèn, ngại kể với ai nên giọng cứ trầm buồn thế đấy."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n3_c6_tg` — **Ông Tám:** "Này cậu trẻ! Tôi đi đường xa về cúng giỗ em gái chứ có phải ma quỷ đâu mà cậu rắc tro gạo vào người tôi?!"
- **Các nhánh Kết quả:**
  - **Giao đúng (`hoa_dang_the_do`):**
    - `n3_c6_ok` — **Ông Tám:** "Cảm ơn cậu nhiều lắm. Tiệm nhỏ mà ấm đèn, khuya rồi cậu giữ gìn sức khỏe nhé."
  - **Giao sai món lễ:**
    - `n3_c6_fail` — **Ông Tám:** "Ơ cái này đâu thả xuống sông được cậu? Thôi để mai tôi ra chợ huyện tìm mua vậy..."
  - **Từ chối / Tiễn khách (Sai):**
    - `n3_c6_ref` — **Ông Tám:** "Cậu không bán cho khách lạ sao? Tiếc quá, tôi cứ tưởng tiệm mở đêm thì ai cần cũng bán..."
  - **Trấn yểm (Sai):**
    - `n3_c6_exo_01` — **Ông Tám:** "Cậu làm trò gì thế?! Đốt bùa ném vào người sống giữa đêm hôm à?!"
    - `n3_c6_exo_02` — *(Lời dẫn chuyện)*: *Ông Tám sững sờ lùi khỏi hiên nhà rồi bước nhanh vào màn mưa; tàn bùa phạm luật phản ngược làm An lạnh buốt ngực.*

- **Quyết định đúng:** `ServeOffering` (`hoa_dang_the_do`) | **Thưởng:** `20` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 7 (`n3_07`) — CHÚ TƯ KÉO NHỊ *(Vong linh nghệ nhân hát xẩm)*
- **File SO đề xuất:** `N3_07_ChuTuKeoNhi.asset` | **Loại khách:** `BenevolentSpirit` (Vong linh thiện vãng lai — Báo động trước Khách #8)
- **Ngoại hình (`appearanceNote`):** Người đàn ông gầy gò mặc áo bà ba sờn vai, nách kẹp cây đàn nhị cũ đã đứt mất một dây, nước da tái xanh nhẹ nhưng nụ cười hiền hậu chất phác.
- **Vật phẩm trên quầy:** **Miếng nhựa thông cũ** — Mát lạnh như sương đêm nhưng thoang thoảng mùi gỗ thông thơm dịu, sạch tinh không chút bùn đất.
- **Suy luận không cần bùa:** Dấu hiệu vong linh thiện rõ ràng (lạnh nhẹ thanh sạch, lời nói chân thành ấm áp), xin `Tiền Vàng & Nhang Đèn` cho đỡ lạnh tháng Bảy. Kèm lời cảnh báo cực sát nút về cái bóng áo nâu đang đứng ngoài ngõ!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n3_07_clue` | `isOnCounterItem`: `false` (bàn tay phải đặt lên quầy)
  - `clueTitle`: **Đầu ngón tay chai sần kéo dây đàn**
  - `clueDescription`: Các vết chai cũ mảnh trên đầu ngón tay sạch sẽ, không chút bùn sông hay rong rêu — một vong linh hát xẩm hiền lành lang thang.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Vong thiện kéo nhị xin `Tiền Vàng & Nhang Đèn`. Cảnh báo quan trọng: ngoài đầu ngõ vừa có **bóng người mặc áo vải nâu đứng tập bắt chước dáng đi của một ông cụ**, lạnh lẽo mà gớm ghiếc!

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Đầu ngón tay chai sần kéo dây đàn* — xác nhận vong thiện vô hại. |
| **Soi Bóng** | `FaintSpirit` — "Bóng người ôm cây đàn nhị mờ nhạt như làn sương đêm — Vong linh thiện." |
| **Ép Khai** | Khẽ thở dài kể lúc nãy nghe bóng áo nâu kia lầm bầm nhại giọng một ông lão gọi tên *"An"* nghe rợn cả gáy (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Giật mình ôm đàn lùi lại đầy buồn bã. |
| **Hộ Thân** | Chưa mở tại Khách #7 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Cửa hàng cuối đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n3_c7_01` — **Chú Tư Kéo Nhị:** "Chào cậu chủ nhỏ. Tôi xưa hay ngồi kéo nhị ở bến chợ, tháng Bảy ghé qua xin cậu hóa giúp xấp <color=#E8C56E>Tiền Vàng & Nhang Đèn</color> lấy chút hơi ấm."
  - `n3_c7_02` — **Chú Tư Kéo Nhị:** "Mà cậu cẩn thận nhé... Nãy đi ngang đầu ngõ, tôi thấy có <color=#B83227>bóng người mặc áo vải nâu đứng trong mưa tập bắt chước dáng đi một ông cụ</color>, trông lạnh lẽo gớm ghiếc lắm!"
- **Ép Khai (`epKhaiDialogues`):**
  - `n3_c7_ep` — **Chú Tư Kéo Nhị:** "Khói hương ấm quá cậu ơi... Tôi chẳng giấu gì đâu, nãy đi qua tôi còn nghe cái bóng áo nâu ấy <color=#B83227>tập nhại giọng khàn gọi tên 'An'</color> nữa cơ! Đừng tin mặt mũi kẻ sắp gõ cửa nhé!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n3_c7_tg` — **Chú Tư Kéo Nhị:** "Ấy chết... tôi là người hát xẩm hiền lành ghé báo tin giúp cậu thôi mà, sao cậu lại vãi tro gạo đuổi tôi..."
- **Các nhánh Kết quả:**
  - **Giao đúng (`tien_vang`):**
    - `n3_c7_ok` — **Chú Tư Kéo Nhị:** "Đa tạ cậu nhiều lắm, có nén hương ấm hẳn lòng. Trong góc bàn nhà cậu có <color=#B83227>thứ gì nặng vía mà lạ lắm</color>, bảo sao mấy thứ dữ ngoài sông cứ kéo tới... Cậu giữ vững tay bùa nhé!"
  - **Giao sai món lễ:**
    - `n3_c7_fail` — **Chú Tư Kéo Nhị:** "Thứ này không hợp với kẻ hát xẩm nghèo như tôi đâu cậu ơi... Thôi tôi xin phép đi tiếp."
  - **Từ chối / Tiễn khách (Sai):**
    - `n3_c7_ref` — **Chú Tư Kéo Nhị:** "Cậu không bán cho tôi sao... Đành vậy, mưa đêm 13 lạnh quá, tôi đi đây..."
  - **Trấn yểm (Sai):**
    - `n3_c7_exo_01` — **Chú Tư Kéo Nhị:** "Á... rát quá cậu ơi! Cây đàn cũ của tôi chẳng làm hại ai đâu mà cậu nỡ trấn yểm..."
    - `n3_c7_exo_02` — *(Lời dẫn chuyện)*: *Tiếng dây đàn cũ bật đứt khe khẽ rồi bóng chú Tư tan biến trong mưa; ngọn nến Dương Khí lập tức sụt sáng.*

- **Quyết định đúng:** `ServeOffering` (`tien_vang`) | **Thưởng:** `20` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 8 (`n3_08`) — "ÔNG NỘI" *(KHÁCH ĐẶC BIỆT ĐÊM 3 — `isNight3SpecialGuest = true`)*
- **File SO đề xuất:** `N3_08_BongGiaOngNoi.asset` | **Loại khách:** `EvilSpirit` (`isNight3SpecialGuest = true`)
- **Ngoại hình (`appearanceNote`):** Hình dáng, mái tóc bạc, dáng lưng hơi còng và chiếc áo vải nâu sờn vai **giống hệt ông nội của An**. Đứng sát ô cửa, giọng ấm khàn quen thuộc đến rợn người — nhưng nếu nhìn thật kỹ: **đôi mắt không hề chớp**, gấu áo nâu ẩm sũng nước tối màu, và ở nếp rách trước ngực lấp ló một góc giấy viết mực đỏ!
- **Vật phẩm trên quầy:** **Hộp diêm sắt cũ của ông nội** — Đúng chiếc hộp diêm ông hay dùng châm đèn dầu, nhưng vỏ sắt lạnh buốt như đá, từ khe nắp rỉ ra vài giọt nước bùn đen tanh nồng.
- **Suy luận không cần bùa (3 mâu thuẫn chí mạng):**
  1. **Phá vỡ lời dặn mực đỏ của chính ông nội:** Hắn giục An *"Lấy ông xấp Tiền Vàng rồi **đóng cửa tiệm đi ngủ sớm**, mấy đêm nữa khỏi mở"* — hoàn toàn trái ngược quy tắc tối thượng ông nội dặn (*"Tiệm tuyệt đối không được đóng cửa trước Rằm tháng Bảy"*).
  2. **Không biết vật mình tự tay dán (ĐỈNH CAO CỦA QUY TẮC LORE MỚI!):** Hắn liếc sang góc bàn tối rồi hỏi với vẻ tò mò pha thèm thuồng: *"Trong góc bàn kia cháu cất thứ gì mà tỏa hơi nặng vía lạ thế... mở cửa cho ông vào xem"* — **ông nội thật là người tự tay dán chiếc đò đặt ở đó, sao lại không biết nó là gì?!**
  3. **Chú Bảy (`n3_03`) & Chú Tư (`n3_07`) đã cảnh báo** về bóng áo nâu đi gần Bến Cũ và đứng ngoài ngõ tập nhại giọng gọi tên An!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n3_08_clue` | `isOnCounterItem`: `false` (nếp rách trước ngực chiếc áo nâu)
  - `clueTitle`: **Trang giấy mực đỏ bị xé & Bùa Hộ Thân cháy xém**
  - `clueDescription`: Dưới ánh Kính Chiếu, cổ áo nâu lộ ra lớp bùn đen đặc thay vì da người! Kẹt trong túi áo trong là **một trang nhật ký bị xé viết nét mực đỏ của ông nội** cùng **1 lá Bùa Hộ Thân** đã làm cháy sém bàn tay kẻ giả dạng! *(Gợi ý rõ ràng: Hãy dùng **Bùa Ép Khai** hoặc **Bùa Tro Gạo** để vạch trần trước khi đuổi, kẻo để mất mảnh nhật ký!)*
- **Xem lại thoại (Điểm nhấn đối chiếu):** Tự xưng là ông nội về, nhưng giục An **đóng cửa tiệm sớm** (trái lời dặn mực đỏ), lại **không biết món đồ góc bàn là gì**, đặt hộp diêm rỉ bùn đen lên quầy! **PHẢI vạch trần bằng `Ép Khai` hoặc `Tro Gạo` rồi mới `Trấn yểm` / `Từ chối` để thu Trang Nhật Ký + Bùa Hộ Thân!**

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Trang giấy mực đỏ bị xé & Bùa Hộ Thân cháy xém* trong nếp áo rách, chân dung chuyển lộ nguyên hình. *(Lưu ý kỹ thuật: Kính Chiếu giúp nhìn thấy vật ông nội để lại, còn để đặt `IsExposed = true` và giật lại vật phẩm, người chơi dùng thêm **Ép Khai** hoặc **Tro Gạo**).* |
| **Soi Bóng** | `DistortedOrNone` — "Trên vách tiệm không phải bóng ông nội, mà là một khối bóng đen rũ rượi như xác chết đuối đang cố gập lưng bắt chước dáng người già!" |
| **Ép Khai** | **VẠCH TRẦN THÀNH CÔNG (`IsExposed = true`)!** Giọng ông nội vỡ vụn thành tiếng khàn rợn ướt nước; hắn rít lên thú nhận đã nhặt chiếc áo nâu của ông nội ở mép sương Bến Cũ và mượn mặt ông để lừa An mở cửa (`useRevealedPortrait = true`). |
| **Tro Gạo** | **VẠCH TRẦN THÀNH CÔNG (`troGaoExposesCustomer = true`, `IsExposed = true`)!** Hạt gạo vừa vãi ra bùng tia lửa đỏ xé toạc gương mặt giả thành lớp bùn xám lạnh lẽo (`useRevealedPortrait = true`). *(Tiết kiệm được Bùa Ép Khai cho Đêm 4!)* |
| **Hộ Thân** | **PHẦN THƯỞNG CỦA KHÁCH NÀY:** Thu được `+1 Bùa Hộ Thân` ngay khi vạch trần & xử lý đúng! |
| **Tịnh Quán** | Chỉ dùng ở Cửa hàng cuối đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n3_c8_01` — **"Ông Nội":** "An đấy à cháu... Ông về rồi đây. Mấy hôm nay để cháu trông tiệm một mình vất vả quá, lấy cho ông xấp <color=#E8C56E>Tiền Vàng & Nhang Đèn</color> rồi <color=#B83227>đóng cửa tiệm đi ngủ sớm đi</color>, đừng mở nữa."
  - `n3_c8_02` — **"Ông Nội":** "Mà này... trong góc bàn tối kia cháu mới cất thứ gì mà <color=#B83227>hơi lạnh tỏa ra nặng vía lạ quá</color>? Mở chốt cửa cho ông bước vào trong xem nào..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n3_c8_ep_01` — **Kẻ Giả Dạng Ông Nội:** "Khò... khè...! Mùi hương dẫn hồn chết tiệt làm rách cả giọng ta rồi!"
  - `n3_c8_ep_02` — **Kẻ Giả Dạng Ông Nội:** "Lão già nhà ngươi đã bỏ xác áo lại ngoài mép sương Bến Cũ rồi! Thứ trong góc kia tỏa <color=#B83227>hơi khí mạnh đến nghẹt thở</color>, ta chỉ cần mượn cái mặt lão là đủ lừa ngươi bước ra ngoài cửa!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n3_c8_tg_01` — **Kẻ Giả Dạng Ông Nội:** "Áaa!! Tro gạo cháy rách cả mặt nạ của ta rồi! Trong túi áo lão già còn cái bùa chết tiệt gì cứ thiêu bỏng ngực ta mãi!"
  - `n3_c8_tg_02` — *(Lời dẫn chuyện)*: *Lớp da mặt hiền từ của "ông nội" nứt toác rơi lả tả thành bùn xám; từ nếp rách trước ngực áo nâu lộ hẳn ra một tờ giấy mực đỏ và một lá bùa son!*
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — kẻ giả dạng tuyệt đối không được giao lễ).*
  - **Giao sai món lễ:**
    - `n3_c8_fail_01` — **Kẻ Giả Dạng Ông Nội:** "Khà khà... cháu ngoan của ông, lại gần đây ông ôm một cái nào..."
    - `n3_c8_fail_02` — *(Lời dẫn chuyện)*: *Đôi tay lạnh buốt nhớt bùn quắp chặt lấy tay An kéo mạnh ra khung cửa; An giật được tay lại nhưng hơi lạnh đã rút đi một phần Dương Khí.*
  - **Từ chối / Tiễn khách (ĐÚNG — Khi ĐÃ VẠCH TRẦN):**
    - `n3_c8_ref_exp_01` — **Kẻ Giả Dạng Ông Nội:** "Gừ... nhận ra rồi sao?! Bùa trong áo lão già bỏng quá, ta chẳng cần cái áo rách này nữa!"
    - `n3_c8_ref_exp_02` — *(Lời dẫn chuyện)*: *Hắn lột phăng chiếc áo nâu ném xuống thềm rồi tan vào màn mưa. Từ túi áo rơi ra <color=#E8C56E>Trang Nhật Ký Bị Xé của ông nội</color> và <color=#E8C56E>1 lá Bùa Hộ Thân</color> còn nguyên nét son!*
  - **Trấn yểm (ĐÚNG — Khi ĐÃ VẠCH TRẦN):**
    - `n3_c8_exo_exp_01` — **Kẻ Giả Dạng Ông Nội:** "Áaa!! Lửa bùa thiêu rụi cả hình hài ta rồi! Lão già đi rồi mà vẫn để lại bùa cản đường ta!"
    - `n3_c8_exo_exp_02` — *(Lời dẫn chuyện)*: *Ánh lửa đỏ son quét tan bóng quái dị ngoài hiên. Chỉ còn lại <color=#E8C56E>Trang Nhật Ký Bị Xé của ông nội</color> và <color=#E8C56E>1 lá Bùa Hộ Thân</color> nhẹ nhàng rơi xuống mặt quầy!*
  - **Từ chối / Trấn yểm (ĐÚNG — Khi CHƯA VẠCH TRẦN `IsExposed == false`):**
    - `n3_c8_noexp_01` — **"Ông Nội":** "Hừ... tinh mắt đấy, thế mà cũng không chịu mở cửa cho 'ông nội' à..."
    - `n3_c8_noexp_02` — *(Lời dẫn chuyện)*: *Bóng người mặc áo nâu lùi biến vào màn sương dày. An thoáng thấy một góc giấy viết mực đỏ phất phơ trong túi áo hắn trước khi khuất hẳn — giá mà vừa nãy dùng bùa vạch trần thì đã giữ lại được rồi...*

- **Quyết định đúng:** `Exorcise` hoặc `Refuse` | **Thưởng:** `40` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.
- **Phần thưởng cốt truyện khi `IsExposed == true` + xử lý đúng:**
  - `StoryFlagManager.HasDiaryPage = true` -> Mở khóa `Ledger_10_TrangNhatKyOngNoi.asset`.
  - `+1 Bùa Hộ Thân` (`TalismanType.HoThan`).

---

### KHÁCH 9 (`n3_09`) — CÔ NGUYỆT *(Khách vãng lai — Nhịp nghỉ sau cao trào)*
- **File SO đề xuất:** `N3_09_CoNguyet.asset` | **Loại khách:** `LivingNormal`
- **Ngoại hình (`appearanceNote`):** Người phụ nữ tầm bốn lăm tuổi, cầm chiếc ô vải xanh ướt mưa, thở hơi gấp, gương mặt đầy vẻ lo lắng tất tả nhưng đôi mắt ấm áp, có sinh khí rõ rệt.
- **Vật phẩm trên quầy:** **Mấy tờ tiền mới & nhánh gừng nhỏ** — Tiền khô ráo ấm hơi tay; nhánh gừng tươi thơm cay nồng (dân gian hay bỏ túi khi đi đêm tháng Bảy cho ấm bụng và tránh gió độc).
- **Suy luận không cần bùa:** Sau cú sốc Khách #8, người chơi rất dễ đa nghi! Nhưng Cô Nguyệt mang **nhánh gừng tươi**, tiền khô ấm, giọng lo lắng tự nhiên của người mẹ đi mua `Ngựa & Hình Nhân Giấy` cúng giải hạn cho con gái sắp sinh nở đúng tháng Cô Hồn -> hoàn toàn là người sống!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n3_09_clue` | `isOnCounterItem`: `false` (trong túi áo khoác mỏng)
  - `clueTitle`: **Sổ khám thai gấp gọn**
  - `clueDescription`: Cuốn sổ khám bệnh viện huyện ghi ngày dự sinh ngay cuối tháng Bảy — hoàn toàn là người mẹ lo cho con gái sắp vượt cạn.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Mang nhánh gừng tươi, tiền khô ấm, xin `Ngựa & Hình Nhân Giấy` cúng giải hạn cầu mẹ tròn con vuông cho con gái sắp sinh.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Sổ khám thai gấp gọn* — xác nhận 100% người sống vô hại. |
| **Soi Bóng** | `Normal` — "Bóng người phụ nữ cầm ô đổ rõ nét, ngay ngắn trên vách gỗ." |
| **Ép Khai** | Thú nhận thầy bói đầu làng dọa sinh vào tháng Cô Hồn hay gặp chuyện chẳng lành nên cô sợ quá lén đi mua lễ giải hạn cho con (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Hoảng vía đánh rơi nhánh gừng, cuống cuồng phủi áo. |
| **Hộ Thân** | Đã có thể dán dưới quầy (nếu nhận từ Khách #8); tự cháy chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** | Chỉ dùng ở Cửa hàng cuối đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n3_c9_01` — **Cô Nguyệt:** "May quá tiệm vẫn sáng đèn! Cháu ơi, gói giúp cô một bộ <color=#E8C56E>Ngựa & Hình Nhân Giấy</color> thật cẩn thận nhé."
  - `n3_c9_02` — **Cô Nguyệt:** "Con gái cô mấy hôm nữa tới kỳ sinh nở, rơi đúng tháng Bảy nên lòng cô cứ như lửa đốt. Cô mua về cúng giải hạn cầu mẹ tròn con vuông."
- **Ép Khai (`epKhaiDialogues`):**
  - `n3_c9_ep` — **Cô Nguyệt:** "Ôi khói gì thơm lạ thế cháu... Nói thật là chiều nay bà thầy đầu xóm phán con bé sinh tháng Cô Hồn nặng vía lắm, cô sợ con gái nghe thấy lại lo nên mới lén chạy mưa đi mua lễ cúng giùm nó thôi."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n3_c9_tg` — **Cô Nguyệt:** "Ối giời ơi! Cô đi cầu an cho con cháu sắp sinh mà cháu vãi tro gạo lên người cô thế này thì mất hết vía rồi!"
- **Các nhánh Kết quả:**
  - **Giao đúng (`ngua_nha_giay`):**
    - `n3_c9_ok` — **Cô Nguyệt:** "Cô cảm ơn cháu nhiều lắm. Cháu ngồi đây một mình trông tiệm khuya cũng vất vả quá, nhớ uống nước nóng cho ấm bụng nhé."
  - **Giao sai món lễ:**
    - `n3_c9_fail` — **Cô Nguyệt:** "Ơ cái này đâu phải bộ ngựa hình nhân giải hạn cháu ơi? Thôi mưa to quá, để sáng mai cô ghé hàng khác vậy..."
  - **Từ chối / Tiễn khách (Sai):**
    - `n3_c9_ref` — **Cô Nguyệt:** "Cháu không bán cho cô à? Tội nghiệp quá, bụng con bé đau lâm râm từ tối rồi..."
  - **Trấn yểm (Sai):**
    - `n3_c9_exo_01` — **Cô Nguyệt:** "Á! Trời đất ơi, cháu đốt bùa ném vào người sống thế này thì cô ngất mất thôi!"
    - `n3_c9_exo_02` — *(Lời dẫn chuyện)*: *Cô Nguyệt hoảng loạn quay người chạy vội ra đầu ngõ; bùa trấn phạm người dương dội ngược khói lạnh khiến An choáng váng.*

- **Quyết định đúng:** `ServeOffering` (`ngua_nha_giay`) | **Thưởng:** `15` HH (+`5` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 10 (`n3_10`) — KẺ ĐỘI NÓN CŨ *(Boss chốt Đêm 3)*
- **File SO đề xuất:** `N3_10_KeDoiNonCu.asset` | **Loại khách:** `EvilSpirit` (Ác linh ngụy trang trầm mặc, thử thách cuối đêm)
- **Ngoại hình (`appearanceNote`):** Người đàn ông đội chiếc nón lá cũ sụp thấp che quá mắt, mặc áo khoác tối màu khô mặt ngoài nhưng gấu áo nặng trĩu ướt sũng; đứng im lìm ngoài bậc cửa không nghe tiếng thở, giọng trầm đều lạnh buốt.
- **Vật phẩm trên quầy:** **Mảnh vải áo mưa cũ bọc tiền** — Bọc vải sẫm ướt rỉ nước nhờn đen, bốc mùi bùn sông đặc quánh pha mùi rong thối dù bề ngoài cộm lên giống xấp tiền lẻ.
- **Suy luận không cần bùa (độ khó Đêm 3):**
  1. Bề ngoài xin `Đèn Hoa Đăng & Thẻ Đò` để thả cho người mất trên sông — nghe **khớp hoàn toàn món lễ** để đánh lừa người chơi đọc lướt!
  2. Nhưng đọc kỹ: bọc vải đặt trên quầy rỉ nước nhờn **sặc mùi bùn sông thối**, gấu áo nặng trĩu nước, lại buột miệng nói *"mười lăm năm rồi nước vẫn chẳng cho lên bờ"* và ám chỉ khí lạ từ góc bàn sắp kéo kẻ sống sót năm xưa tìm tới! *(Đúng quy tắc lore mới: không biết Chiếc Đò là gì hay công dụng ra sao).*
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n3_10_clue` | `isOnCounterItem`: `true` (bọc vải đặt trên quầy)
  - `clueTitle`: **Bọc vải giấu vỏ ốc bùn thối rữa**
  - `clueDescription`: Dưới ánh Kính Chiếu, bên trong mảnh vải áo mưa hoàn toàn không có tờ tiền nào — chỉ là một nắm <color=#B83227>vỏ ốc mục và bùn sông đen đặc</color> đang rỉ nước tanh!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Giả mua `Đèn Hoa Đăng & Thẻ Đò` khớp luật lễ, nhưng bọc vải rỉ nước bùn thối, lại lỡ lời nói *"mười lăm năm nước vẫn không cho lên bờ"* và nhắc sáng mai có kẻ sống sót năm xưa tới tìm.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Bọc vải giấu vỏ ốc bùn thối rữa*, chân dung chuyển sang nguyên hình rợn người. |
| **Soi Bóng** | `DistortedOrNone` — "Trên vách không phải bóng một người, mà chập chờn ba bốn cánh tay đen ướt rũ đang đan vào nhau vươn qua ô cửa!" |
| **Ép Khai** | Giọng vỡ ra lạnh buốt, thừa nhận mình là oán khí đáy sông bị luồng khí nặng góc bàn kéo lên, đồng thời báo trước **đêm 14 (áp Rằm)** kẻ sống sót năm xưa sẽ tự tìm tới (`useRevealedPortrait = true`). |
| **Tro Gạo** | `troGaoExposesCustomer = true`, `troGaoScaresCustomer = false` — Vạch tro bốc khói xanh rát bỏng, vành nón bật ngửa lộ gương mặt xám ngắt phù nước (`useRevealedPortrait = true`). |
| **Hộ Thân** | Đã có thể dán dưới quầy (nếu nhận từ Khách #8); tự cháy chặn `-1 Dương Khí` nếu lỡ giao nhầm lễ cho boss này! |
| **Tịnh Quán** | Chỉ dùng ở Cửa hàng cuối đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n3_c10_01` — **Kẻ Đội Nón Cũ:** "Đêm 13 sắp tàn rồi... Bán cho tôi một bộ <color=#E8C56E>Đèn Hoa Đăng & Thẻ Đò</color> để tôi mang ra mép nước thả cho người khuất mặt."
  - `n3_c10_02` — **Kẻ Đội Nón Cũ:** "Mười lăm năm rồi mà nước Bến Cũ vẫn lạnh quá, chẳng chịu cho ai lên bờ... Trong góc bàn tiệm cậu đêm nay <color=#B83227>khí lạ tỏa nặng quá</color>, cẩn thận đêm mai có kẻ sống sót năm xưa tự tìm tới gõ cửa đấy..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n3_c10_ep` — **Kẻ Đội Nón Cũ:** "Khè... hương cháy rát cả xương cốt ta rồi! Đèn hoa đăng của ngươi làm sao soi nổi đáy sông tối om?! Ta chỉ muốn kéo thêm kẻ thế chỗ trước lúc <color=#B83227>kẻ gây họa năm xưa</color> mò tới tiệm này vào đêm áp Rằm!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n3_c10_tg` — **Kẻ Đội Nón Cũ:** "Gừ... áaa! Tro gạo cháy bỏng cả cằm ta rồi! Thằng nhóc nhà lão già giỏi gớm!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — ác linh không được giao lễ).*
  - **Giao sai món lễ:**
    - `n3_c10_fail_01` — **Kẻ Đội Nón Cũ:** "Khà khà... cầm nắm vỏ ốc của ta rồi nhé, xuống mép bến thả đèn cùng ta nào!"
    - `n3_c10_fail_02` — *(Lời dẫn chuyện)*: *Luồng hơi nước đen đặc từ dưới vành nón ập thẳng qua quầy, đẩy An lùi lại một bước, ngọn nến Dương Khí chao đảo dữ dội.*
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n3_c10_ref_01` — **Kẻ Đội Nón Cũ:** "Hừ... đóng chặt cửa thế sao. Đêm 14 áp Rằm sắp tới rồi, để xem ngươi có nhìn thấu được lòng người sống không..."
    - `n3_c10_ref_02` — *(Lời dẫn chuyện)*: *Chiếc nón lá cũ lùi khuất vào màn sương xanh rêu; mảnh vải bọc vỏ ốc bùn trên bàn tan rã thành vũng nước đen.*
  - **Trấn yểm (ĐÚNG):**
    - `n3_c10_exo_01` — **Kẻ Đội Nón Cũ:** "Áaa!! Khói bùa thiêu rã hết áo ta rồi! Nhưng <color=#B83227>đêm mai áp Rằm</color>, thứ gõ cửa nhà ngươi còn đáng sợ hơn cả ma sông đấy!"
    - `n3_c10_exo_02` — *(Lời dẫn chuyện)*: *Ánh lửa đỏ son bùng lên xé tan màn sương lạnh ngoài bậc cửa; tiếng rít khàn đục tắt lịm khi tiếng gà báo canh khuya vọng từ xa.*

- **Quyết định đúng:** `Exorcise` hoặc `Refuse` | **Thưởng:** `30` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

## 4. KIỂM TRA CÂN BẰNG PUZZLE, TÀI NGUYÊN & MẠCH CỐT TRUYỆN ĐÊM 3

### 4.1. Phân bổ hành động & 4 Món Lễ (Không có `do_khong_nguoi`)
- **Tiền Vàng & Nhang Đèn (`tien_vang`):** 1 khách (`n3_07`)
- **Quần Áo Giấy (`quan_ao_giay`):** 1 khách (`n3_04`)
- **Ngựa & Hình Nhân Giấy (`ngua_nha_giay`):** 2 khách (`n3_01`, `n3_09`)
- **Đèn Hoa Đăng & Thẻ Đò (`hoa_dang_the_do`):** 1 khách (`n3_06`)
- **Chỉ `Refuse` (Từ chối / Tiễn khách):** 2 khách (`n3_02` Chị Thơm – `GuiltyLiar`, `n3_03` Chú Bảy – `RegularCustomer`)
- **`Exorcise` hoặc `Refuse`:** 3 khách (`n3_05`, `n3_08` – Khách Đặc Biệt, `n3_10`)
- **Chiếc Đò Giấy Không Người (`do_khong_nguoi`):** `0` (ẩn hoàn toàn ở Đêm 3).

### 4.2. Cân bằng Kinh tế Hương Hỏa & Chuẩn bị cho Đêm 4
- **Tổng thưởng cơ bản (10 khách):** `15 + 25 + 15 + 20 + 25 + 20 + 20 + 40 + 15 + 30 = 225 Hương Hỏa`.
- **Tổng thưởng không dùng bùa (tối đa):** `5 + 10 + 5 + 10 + 10 + 10 + 10 + 10 + 5 + 10 = 85 Hương Hỏa`.
- **Chiến thuật bùa thông minh Đêm 3 -> Đêm 4:**
  - Người chơi có thể dùng **`Bùa Tro Gạo`** (thay vì `Ép Khai`) để vạch trần **Khách Đặc Biệt #8 (`n3_08`)**, vừa nhận trọn **Trang Nhật Ký + Bùa Hộ Thân**, vừa giữ nguyên `Bùa Ép Khai` cho **Thủ phạm Đêm 4**!
  - Nếu lỡ dùng `Ép Khai` ở Đêm 3, lượng Hương Hỏa cuối Đêm 3 (~`240–270 HH`) vẫn dư dả để mua thêm 1–2 lá `Bùa Ép Khai` (`25 HH/lá`) và 1 `Bùa Tịnh Quán` (`35 HH`) tại Cửa hàng cuối Đêm 3.

### 4.3. Móc nối trực tiếp sang Đêm 4 (14/7 – Áp Rằm & Lời Dối Trá Của Thủ Phạm)
1. **Trang Nhật Ký Bị Xé của ông nội (`n3_08`):** Chính thức hé lộ **Lễ Thế Mạng 15 năm trước**, việc **bố mẹ An đã mất trên chuyến đò**, lý do **An mất trí nhớ**, và cảnh báo kẻ thủ phạm từng chứng kiến lễ năm xưa có thể mò tới tiệm đòi thứ trên góc bàn!
2. **Gã lạ mặt quấn vải trắng kín cổ tay phải (`n3_03` Chú Bảy):** Khớp trực tiếp với manh mối **vết sẹo rách dài trên cổ tay** của Ông Năm Chèo (`n2_09`) — giúp người chơi có cơ sở cực chặt để nhận diện **Thủ phạm** khi hắn bước vào tiệm ở Đêm 4!
3. **Bùa Hộ Thân (`HoThan`) mở khóa từ Khách #8:** Giúp người chơi có thêm lớp phòng thủ quan trọng bước vào đêm có áp lực cao nhất (Đêm 4).
4. **Lời cảnh báo cuối đêm của `n3_10`:** *"Đêm mai áp Rằm, thứ gõ cửa nhà ngươi còn đáng sợ hơn cả ma sông đấy"* — tạo không khí nghẹt thở đón chờ màn đấu trí trực diện với **Thủ phạm sống sót năm xưa** ở Đêm 4.
