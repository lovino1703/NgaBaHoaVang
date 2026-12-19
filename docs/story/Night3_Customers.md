# ĐÊM 3 (13/7 ÂM LỊCH) – KẺ GIẢ DẠNG & MẢNH NHẬT KÝ

> **Tài liệu Kịch bản & Giải đố Chuẩn hóa (Narrative & Puzzle Design)**  
> **Dự án:** Ngã Ba Hóa Vàng  
> **Bám sát:** `docs/GDD.md`, `RULES.md`, `docs/handoff/coder.md`, `docs/handoff/writer.md`  
> **Trạng thái:** Bản chuẩn hóa lần 2 (đã chuyển Chú Bảy thật sang mua lễ & tiết chế thoại, giảm tần suất nhắc góc bàn xuống 1 linh hồn, chỉ in đậm vàng món lễ khách yêu cầu)

---

## 1. TỔNG QUAN ĐÊM 3

### 1.1. Thông số NightConfig (`NightConfig_03.asset`)
- **Đêm số:** `3` — **Ngày âm:** `13/7 Âm lịch` — **Tiêu đề:** `Kẻ Giả Dạng & Mảnh Nhật Ký`
- **Mục tiêu đêm (`nightObjectiveHint`):** Bước ngoặt cốt truyện. Độ ngụy trang của ác linh tăng mạnh; **Chú Bảy thật (`n3_03`) ghé mua lễ** (phá thói quen luôn Từ chối và xác nhận "Chú Bảy" Đêm 2 là giả!); xuất hiện **Vị Khách Đặc Biệt (`n3_08` – Bóng Giả Ông Nội)** mang theo vật ông nội để lại — khi **vạch trần thành công** (`Ép Khai` hoặc `Tro Gạo`) và xử lý đúng, An thu được **Trang Nhật Ký Bị Xé của ông nội** cùng **1 Bùa Hộ Thân**.
- **Không khí / Thời tiết:** Mưa rả rích nặng hơn, sương xanh rêu phủ sát ô cửa (`rainIntensity = 0.60`), ánh đèn dầu tối ấm và dễ chập chờn.
- **Số lượng khách:** **10 vị khách** (không hiển thị bộ đếm số khách còn lại trên HUD).
- **Quy tắc Lore & Định dạng (BẮT BUỘC):**
  1. **Chiếc Đò Giấy Không Người** ẩn hoàn toàn khỏi danh sách Giao Món Lễ ở Đêm 3.
  2. **Tần suất linh hồn nhắc góc bàn:** Chỉ duy nhất **1 linh hồn** trong Đêm 3 (`n3_08` – "Ông Nội") nhắc tới luồng khí lạ góc bàn — đóng vai trò manh mối suy luận chí mạng (ông nội thật là người tự dán món đồ đó, sao lại ngạc nhiên hỏi cháu cất thứ gì ở góc bàn!). Toàn bộ vong thiện và ác linh khác không nhắc tới góc bàn.
  3. **Định dạng thoại:** Không tô đỏ hay in đậm manh mối trong lời thoại; chỉ in đậm vàng (`<b><color=#E8C56E>...</color></b>`) đúng tên món lễ mà khách yêu cầu.

### 1.2. Cơ cấu 10 vị khách Đêm 3
- **Người quen đầu ngõ (`RegularCustomer`):** `1/10` — **Chú Bảy thật (`n3_03`)** đến **MUA `Tiền Vàng & Nhang Đèn`**! (Tạo cảm giác hồi hộp sau cú twist Đêm 2, buộc người chơi phải kiểm tra kỹ trước khi bán).
- **Khách lạ / Vãng lai người sống (`LivingNormal`):** `3/10` — **Anh Đạt** (`n3_01`), **Ông Tám** (`n3_06`), **Cô Nguyệt** (`n3_09`).
- **Vong linh thiện vãng lai (`BenevolentSpirit`):** `2/10` — **Cô Sợi** (`n3_04`), **Chú Tư Kéo Nhị** (`n3_07`).
- **Người sống mang tội / Kẻ nói dối (`GuiltyLiar`):** `1/10` — **Chị Thơm** (`n3_02` – chỉ `Refuse`, cấm `Exorcise`).
- **Ác linh / Kẻ giả dạng (`EvilSpirit`):** `3/10` — **Bà Cụ Khăn Mỏ Quạ** (`n3_05`), **"Ông Nội" — Khách Đặc Biệt (`n3_08`, `isNight3SpecialGuest = true`)**, và **Kẻ Đội Nón Cũ** (`n3_10`).

### 1.3. Trạng thái 6 Lá Bùa tại Đêm 3
| Lá bùa (`TalismanType`) | Nhóm | Trạng thái Đêm 3 | Ghi chú sử dụng |
| :--- | :--- | :--- | :--- |
| **Bùa Kính Chiếu** (`KinhChieu`) | Soi | Đã mở (từ Đêm 1) | Soi dấu vết ẩn; trên Khách #8 soi lộ trang nhật ký mực đỏ & bùa cháy xém trong nếp áo rách. |
| **Bùa Soi Bóng** (`SoiBong`) | Soi | Đã mở (từ Đêm 1) | Chiếu bóng lên vách (`Normal` / `FaintSpirit` / `DistortedOrNone`). |
| **Bùa Ép Khai** (`EpKhai`) | Ép khai | Đã mở (từ Đêm 1) | Buộc khai thật (`IsExposed = true`). Có thể vạch trần Khách #8, nhưng nên chế tạo thêm giữa Đêm 3->4 (giá `50 HH`) để còn ít nhất 1 lá cho Đêm 4. |
| **Bùa Tro Gạo** (`TroGao`) | Ép khai | Đã mở (từ Đêm 2) | Làm lộ sơ hở Ác linh (`IsExposed = true`) — rất lợi để vạch trần Khách #8 mà tiết kiệm được `Ép Khai` cho Đêm 4. Phạt `-10 HH` nếu dùng nhầm lên người sống/vong thiện. |
| **Bùa Hộ Thân** (`HoThan`) | Phòng thủ | **MỚI MỞ TỪ KHÁCH #8** | Chỉ mở khóa (khay bùa & chế tạo giá `80 HH`, lượt `0–1`/đêm) sau khi có `HasDiaryPage = true` từ Khách Đặc Biệt (`n3_08`). Nhận thưởng ngay `+1 lá` dán dưới quầy cho Khách #9–#10. |
| **Bùa Tịnh Quán** (`TinhQuan`) | Phòng thủ | Mở ở **Chế tạo bùa giữa hai đêm** | `isInterNightOnly = true` — chỉ chế tạo (giá `70 HH`, lượt `0–1`/đêm) và đốt giữa 2 đêm để hồi `+1 Dương Khí`, không dùng lên khách. |

### 1.4. Hội thoại mở đầu Đêm 3 (`nightIntroDialogues`)
1. `n3_intro_01` — **An:** "Đêm 13 tháng Bảy. Mưa lạnh không ngớt, sương ngoài Bến Cũ trườn qua bậc cửa dày đặc như khói."
2. `n3_intro_02` — **An:** "Lời đe dọa đêm qua cứ văng vẳng trong đầu... Nếu gặp kẻ giả dạng mang theo đồ liên quan đến ông nội, phải dùng bùa vạch trần nguyên hình trước khi đuổi mới mong giữ lại được manh mối."

### 1.5. Các trang Sổ Hóa Vàng mới trong Đêm 3 (`LedgerEntrySO`)
| Asset / `entryId` | Tab (`LedgerTabType`) | Điều kiện mở | Tiêu đề & Nội dung tóm tắt |
| :--- | :--- | :--- | :--- |
| `Ledger_09_BongAoNauBenCu.asset` (`journal_n3_spotted_coat`) | `JournalAndEvidence` | Mở sau khi xử lý đúng Khách #3 (**Chú Bảy**) | **Bóng áo nâu & Gã quấn băng cổ tay:** Chú Bảy bảo đêm 12 chú đau khớp nằm nhà không hề ra khỏi cửa. Chiều nay ở quán nước đầu cầu có gã lạ mặt quấn vải trắng kín cổ tay phải hỏi đường xuống xóm; tới chập tối chú lại thoáng thấy bóng ai mặc áo nâu giống hệt ông nội đi gần cuối ngõ. |
| `Ledger_10_TrangNhatKyOngNoi.asset` (`journal_n3_grandpa_diary`) | `JournalAndEvidence` | Mở khi **vạch trần & xử lý đúng Khách Đặc Biệt #8** (`HasDiaryPage = true`) | **Trang Nhật Ký Bị Xé của ông nội:** *"...Đêm Rằm 15 năm trước, chuyến đò chìm giữa bão, bố mẹ thằng An không qua khỏi. Ta vớt được cháu lên nhưng hơi thở nó đã cạn. Không còn cách nào khác, ta đành thắp bảy ngọn nến đỏ làm Lễ Thế Mạng đổi tuổi thọ mình giữ mạng cho cháu. Cái giá là An quên sạch đêm ấy, còn ta phải gánh món nợ âm dương. Nay hạn đã hết, ta phải đi. Chỉ tiếc kẻ gây ra tai họa năm xưa từng rình thấy ta làm lễ — nếu hắn mò tới tiệm, sống chết đừng giao thứ trên góc bàn cho hắn!"* |

---

## 2. BẢNG TỔNG HỢP NHANH 10 KHÁCH ĐÊM 3

| # | ID | Tên hiển thị | Loại khách (`CustomerType`) | Vật phẩm đặt quầy | Manh mối ẩn (`KinhChieu`) | Bóng (`SoiBong`) | Tro Gạo (`TroGao`) | Quyết định đúng | Thưởng (+Bonus) | Vai trò Puzzle / Lore |
| :-: | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :---: | :--- |
| 1 | `n3_01` | **Anh Đạt** (Thợ sửa điện) | `LivingNormal` | Đèn pin hết pin & tờ tiền ướt mưa | Thẻ công nhân điện lực & vết cháy xém găng tay cao su | `Normal` | Phạt `-10 HH` (bực/giật mình) | Giao **Ngựa & Hình Nhân Giấy** | `15` (+`5`) | **Red Herring #1:** Vừa sửa điện gần Bến Cũ, đèn pin tắt phụt dễ gây hiểu nhầm. |
| 2 | `n3_02` | **Chị Thơm** (Buôn hương dạo) | `GuiltyLiar` | Tờ tiền rách dán băng dính mờ | Mấy bó hương mốc nhét đầy trong giỏ | `Normal` | Phạt `-10 HH` (la lối ầm ĩ) | **Từ chối / Tiễn khách** *(Cấm Trấn yểm)* | `25` (+`10`) | **`GuiltyLiar` Đêm 3:** Nói sai tục món lễ (đòi Tiền Vàng thả sông dẫn đường) & gạ đổi bùa. |
| 3 | `n3_03` | **Chú Bảy** (Hàng xóm) | `RegularCustomer` | Tờ tiền ấm tay & ấm nước vối nóng | Chiếc bật lửa cũ của ông nội chú nhặt được ở đầu ngõ | `Normal` | Phạt `-10 HH` (giật mình) | Giao **Tiền Vàng & Nhang Đèn** | `15` (+`5`) | **Chú Bảy thật ĐẾN MUA LỄ!** Xác nhận đêm 2 nằm nhà (tố cú twist Đ2) & mở `Ledger_09`. |
| 4 | `n3_04` | **Cô Sợi** | `BenevolentSpirit` | Cuộn chỉ trắng lạnh sương sạch sẽ | Chiếc đê khâu đồng cũ ở ngón trỏ (không bùn tanh) | `FaintSpirit` | Phạt `-10 HH` (sợ rụt tay) | Giao **Quần Áo Giấy** | `20` (+`10`) | **Vong thiện #1:** Không nhắc góc bàn; vong thợ may hiền lành. |
| 5 | `n3_05` | **Bà Cụ Khăn Mỏ Quạ** | `EvilSpirit` | Mấy đồng xu cũ bọc giấy báo ẩm | Gót chân thâm phù nước & móng tay nhét bùn đen | `DistortedOrNone` | **Lộ sơ hở** (rít khàn) | **Trấn yểm** hoặc **Từ chối** | `25` (+`10`) | **Ác linh #1:** Ngụy trang bà cụ đi lễ chùa, không nhắc góc bàn; lỡ miệng đòi sưởi gần đèn dầu. |
| 6 | `n3_06` | **Ông Tám** (Khách huyện bên) | `LivingNormal` | Tờ tiền ấm & nắm hương gãy nửa | Tờ vé xe khách tỉnh còn mới trong túi áo | `Normal` | Phạt `-10 HH` (sững sờ) | Giao **Đèn Hoa Đăng & Thẻ Đò** | `20` (+`10`) | **Red Herring #2:** Giọng trầm buồn, áo ướt vai giống vong; người sống sang giỗ em. |
| 7 | `n3_07` | **Chú Tư Kéo Nhị** | `BenevolentSpirit` | Miếng nhựa thông cũ thơm mùi gỗ | Đầu ngón tay chai sần kéo đàn, sạch không vết bùn | `FaintSpirit` | Phạt `-10 HH` (buồn lùi lại) | Giao **Tiền Vàng & Nhang Đèn** | `20` (+`10`) | **Vong thiện #2:** Không nhắc góc bàn; cảnh báo thấy bóng áo nâu tập bắt chước dáng ông cụ ngoài ngõ. |
| 8 | `n3_08` | **"Ông Nội"** *(Khách Đặc Biệt)* | `EvilSpirit` (`isNight3SpecialGuest`) | Hộp diêm sắt cũ của ông nội rỉ nước bùn | **Mảnh giấy mực đỏ bị xé & Bùa Hộ Thân** trong nếp áo rách | `DistortedOrNone` | **Lộ sơ hở** *(Vạch trần!)* | **Vạch trần (`Ép Khai`/`Tro Gạo`) -> Trấn yểm / Từ chối** | `40` (+`10`) | **BƯỚC NGOẶT ĐÊM 3 (Linh hồn duy nhất Đ3 nhắc góc bàn):** Giục đóng cửa tiệm & không biết vật góc bàn -> Thưởng **Trang Nhật Ký + Bùa Hộ Thân**! |
| 9 | `n3_09` | **Cô Nguyệt** (Khách vãng lai) | `LivingNormal` | Tờ tiền mới khô & nhánh gừng nhỏ | Sổ khám thai gấp gọn trong túi áo | `Normal` | Phạt `-10 HH` (hoảng vía) | Giao **Ngựa & Hình Nhân Giấy** | `15` (+`5`) | **Nhịp thở sau cao trào:** Mẹ đi mua lễ giải hạn cho con gái sắp sinh tháng Cô Hồn. |
| 10 | `n3_10` | **Kẻ Đội Nón Cũ** | `EvilSpirit` | Mảnh vải áo mưa cũ bọc tiền ẩm lạnh | Trong mảnh vải toàn **vỏ ốc bùn thối rữa** thay vì tiền | `DistortedOrNone` | **Lộ sơ hở** (khói xanh) | **Trấn yểm** hoặc **Từ chối** | `30` (+`10`) | **Boss chốt Đêm 3:** Không nhắc góc bàn; khớp món lễ giả thả hoa đăng, báo trước đêm mai có kẻ sống sót tìm tới. |

---

## 3. HỒ SƠ CHI TIẾT 10 VỊ KHÁCH ĐÊM 3

> **Quy ước chung cho 2 lá bùa phòng thủ (`HoThan` & `TinhQuan`) tại Đêm 3:**
> - **Bùa Hộ Thân (`HoThan`):** Chưa mở khóa từ Khách #1–#7 (chỉ mở khóa khay bùa & chế tạo khi có `HasDiaryPage = true`). Sau khi **vạch trần & xử lý đúng Khách Đặc Biệt #8 (`n3_08`)**, nhận ngay `+1 lá` dán dưới mặt quầy cho Khách #9–#10 (tự cháy chặn `-1 Dương Khí` khi đoán sai).
> - **Bùa Tịnh Quán (`TinhQuan`):** Chỉ chế tạo và dùng tại giao diện **Chế tạo bùa giữa hai đêm** (`isInterNightOnly = true`) để hồi `+1 Dương Khí`, không dùng lên khách.

---

### KHÁCH 1 (`n3_01`) — ANH ĐẠT *(Thợ sửa điện trực đêm)*
- **File SO đề xuất:** `N3_01_AnhDat.asset` | **Loại khách:** `LivingNormal` (Red Herring ướt mưa & tắt đèn pin)
- **Ngoại hình (`appearanceNote`):** Mặc áo mưa bảo hộ màu vàng sờn ướt sũng, đầu đội mũ nhựa, mặt phờ phạc vì trực đêm mưa gió. Khi bước vào hiên, chiếc đèn pin trên tay anh chớp tắt làm khung cửa tối sầm một nhịp.
- **Vật phẩm trên quầy:** **Chiếc đèn pin hết pin & tờ tiền ướt** — Tờ tiền ẩm nước mưa, thoảng mùi sắt gỉ và cao su bảo hộ.
- **Suy luận không cần bùa:** Đèn tắt + áo mưa ướt + nhắc đi qua cột điện gần Bến Cũ rất dễ làm người chơi giật mình! Nhưng mùi trên người là sắt gỉ/dầu mỡ, tiền ấm hơi tay, và nhu cầu cúng giải hạn khớp hoàn toàn `Ngựa & Hình Nhân Giấy`.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n3_01_clue` | `isOnCounterItem`: `false` (thẻ đeo cổ & đôi găng tay kẹp thắt lưng)
  - `clueTitle`: **Thẻ công nhân điện lực & găng tay cháy xém**
  - `clueDescription`: Đôi găng cao su còn vết sém đen do tia lửa điện chiều nay — hoàn toàn là người sống vừa thoát nạn lao động.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Thợ trực điện suýt bị phóng điện trên cột gần Bến Cũ, xin mua Ngựa & Hình Nhân Giấy về giải hạn.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Thẻ công nhân điện lực & găng tay cháy xém* — hóa giải ngay nghi ngờ Red Herring. |
| **Soi Bóng** | `Normal` — "Bóng người thợ điện cao ráo đổ rõ nét và vững vàng lên vách tiệm." |
| **Ép Khai** | Thú nhận lúc trèo cột điện sát mép Bến Cũ nghe tiếng ai gọi tên dưới làn sương nên giật tay suýt chạm dây trần (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Bực bội phủi áo mưa bảo hộ. |
| **Hộ Thân** | Chưa mở tại Khách #1 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n3_c1_01` — **Anh Đạt:** "Chào chú em, đèn pin hết sạch pin đúng lúc mưa nặng hạt. Anh mới trèo sửa đường dây ngoài đoạn cột sát Bến Cũ về."
  - `n3_c1_02` — **Anh Đạt:** "Chiều nay suýt dính phóng điện một phen hồn vía lên mây. Chú gói giúp anh bộ <b><color=#E8C56E>Ngựa & Hình Nhân Giấy</color></b> về làm mâm giải hạn cho yên tâm."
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
    - `n3_c1_exo_02` — *(Lời dẫn chuyện)*: *Anh Đạt vội giật lùi ra hiên nhà; lá bùa dùng nhầm lên người dương bùng ngược khói lạnh khiến ngực tôi nhói buốt.*

- **Quyết định đúng:** `ServeOffering` (`ngua_nha_giay`) | **Thưởng:** `15` HH (+`5` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 2 (`n3_02`) — CHỊ THƠM *(Người buôn hương dạo)*
- **File SO đề xuất:** `N3_02_ChiThom.asset` | **Loại khách:** `GuiltyLiar` (Người sống nói dối trục lợi)
- **Ngoại hình (`appearanceNote`):** Người phụ nữ trạc bốn mươi, mặc áo khoác hoa, xách giỏ nhựa có nắp đậy kín, ăn nói ngọt xớt nhưng mắt liên tục đảo quanh khay bùa giấy trên quầy.
- **Vật phẩm trên quầy:** **Tờ tiền rách dán băng dính mờ** — Tiền khô ráo nhưng nhàu rách quá nửa, chị đặt hờ mép quầy rồi ngỏ ý muốn "mua chịu" hoặc xin thêm vài lá bùa.
- **Suy luận không cần bùa (2 mâu thuẫn rõ rệt):**
  1. **Sai luật Sổ Hóa Vàng:** Bịa nhà có người mất ngoài sông rồi đòi lấy `Tiền Vàng & Nhang Đèn` để *"thả trôi sông dẫn đường"* (sai hẳn công dụng — thả sông dẫn đường là `Đèn Hoa Đăng & Thẻ Đò`).
  2. **Động cơ mờ ám:** Đặt tờ tiền rách rồi đòi ghi nợ, lại gạ xin thêm bùa trên khay.
  3. **Quan trọng:** Là **người sống** -> **CHỈ `Refuse`**, CẤM `Exorcise`!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n3_02_clue` | `isOnCounterItem`: `false` (lộ qua khe hở giỏ nhựa chị xách theo)
  - `clueTitle`: **Bó hương mốc & sớ cũ trong giỏ**
  - `clueDescription`: Trong giỏ chất đầy vàng mã cũ ẩm mốc đi gom từ các tiệm nhỏ về bán lại chợ huyện — chị ta chẳng có tang chế gì!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Bịa nhà có tang nhưng nói sai món lễ thả sông, lại gạ ghi nợ và hỏi xin bùa trên khay; là người sống nên chỉ Từ chối.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Bó hương mốc & sớ cũ trong giỏ* — bóc trần ngay trò lừa buôn đồ cũ! |
| **Soi Bóng** | `Normal` — "Bóng người phụ nữ xách giỏ đổ rõ nét bình thường — đây là người sống, không phải ma quỷ!" |
| **Ép Khai** | Đỏ mặt lúng túng thú nhận nghe tin ông cụ vắng nhà nên định ghé bịa chuyện lấy chịu vàng mã với xin bùa về bán chợ huyện (`useRevealedPortrait = true`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Tro gạo không có tác dụng với người sống; chị ta chống nạnh la lối ầm ĩ. |
| **Hộ Thân** | Chưa mở tại Khách #2 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n3_c2_01` — **Chị Thơm:** "Em ơi thương chị với, nhà chị vừa có chú út gặp nạn ngoài sông. Lấy gấp giúp chị mấy xấp <b><color=#E8C56E>Tiền Vàng & Nhang Đèn</color></b> về thả trôi sông dẫn đường cho chú ấy."
  - `n3_c2_02` — **Chị Thơm:** "Chị vội quá quên mang đủ tiền, em cho chị ghi nợ ông cụ nhé... à, tiện thể kỷ niệm chị thêm vài lá bùa trên khay kia được không?"
- **Ép Khai (`epKhaiDialogues`):**
  - `n3_c2_ep` — **Chị Thơm:** "Ơ mùi khói gì mà lưỡi chị cứ líu lại... Thôi chị nhận, nhà chị chẳng có ai mất cả! Nghe đồn ông cụ đi vắng, chị tưởng em mới trông tiệm chưa biết gì nên định gạ lấy chịu đồ với xin bùa ông vẽ mang ra chợ huyện bán thôi!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n3_c2_tg` — **Chị Thơm:** "Ối giời ơi làng nước ơi! Người sống vào mua hàng mà nó rắc tro gạo bẩn hết đầu tóc tôi thế này!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — kẻ lừa đảo không được giao lễ).*
  - **Giao sai món lễ:**
    - `n3_c2_fail_01` — **Chị Thơm:** "Khà khà, dễ tính thế! Thôi cảm ơn em trai nhé, bao giờ ông cụ về chị sang trả sau!"
    - `n3_c2_fail_02` — *(Lời dẫn chuyện)*: *Chị Thơm giật vội gói vàng mã nhét vào giỏ rồi chuồn thẳng; mất đồ mà lòng tôi nặng trĩu vì phá quy tắc tiệm.*
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n3_c2_ref` — **Chị Thơm:** "Xì... trông còn trẻ măng mà khó tính chẳng kém gì ông nội mày! Không bán thì thôi, tôi đi!"
  - **Trấn yểm (Sai — phạm luật đánh người sống):**
    - `n3_c2_exo_01` — **Chị Thơm:** "Á! Đồ mất dạy, mày dám lấy bùa lửa dí vào mặt người sống à?! Tao la toáng lên cho cả ngõ biết!"
    - `n3_c2_exo_02` — *(Lời dẫn chuyện)*: *Lá bùa phạm luật người dương bùng ngược hơi lạnh táp vào mặt tôi, ngọn nến trên quầy sụt hẳn xuống.*

- **Quyết định đúng:** `Refuse` *(KHÔNG chấp nhận `Exorcise`)* | **Thưởng:** `25` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 3 (`n3_03`) — CHÚ BẢY *(Hàng xóm thật — ĐẾN MUA LỄ Đêm 3!)*
- **File SO đề xuất:** `N3_03_ChuBay.asset` | **Loại khách:** `RegularCustomer` (Chú Bảy thật mua lễ — Xác nhận cú twist Đêm 2!)
- **Ngoại hình (`appearanceNote`):** Mặc áo tơi nhựa cũ, mặt hơi mệt vì đau khớp nhưng ánh mắt ấm áp quen thuộc, tay phải cầm tiền lẻ khô ráo, tay kia xách ấm tích nước vối nóng bốc hơi.
- **Vật phẩm trên quầy:** **Tờ tiền lẻ ấm tay & ấm nước vối nóng** — Tiền thật khô ấm để trả tiền mua vàng mã, đặt cạnh ấm nước vối thơm ấm chú mang biếu thêm cho tôi.
- **Suy luận & Tâm lý cực hay:**
  - Sau cú sốc gặp **"Chú Bảy giả"** ở Đêm 2, người chơi thấy Chú Bảy tới đòi mua `Tiền Vàng & Nhang Đèn` sẽ cực kỳ hồi hộp!
  - Nhưng lần này là **Chú Bảy THẬT**: tiền khô ấm, ấm nước vối tỏa hơi nóng thơm thật, lời nói khớp hoàn toàn (thậm chí chú còn buột miệng bảo *đêm qua mưa lớn đau khớp nằm bẹp ở nhà cả tối không sang thăm mày được* — khiến người chơi rợn gáy nhớ lại đêm 2!).
  - Phá hoàn toàn thói quen *"cứ thấy Chú Bảy = Từ chối"* -> đáp án Đêm 3 là **`ServeOffering` (`tien_vang`)**!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n3_03_clue` | `isOnCounterItem`: `false` (trong túi áo ngực chú Bảy)
  - `clueTitle`: **Chiếc bật lửa cũ của ông nội**
  - `clueDescription`: Chiếc bật lửa đồng cũ ông nội luôn mang theo — chú nhặt được ở gần đầu ngõ lúc chập tối khi thấy cái bóng áo nâu đi ngang qua!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Chú Bảy thật sang mua Tiền Vàng & Nhang Đèn cúng sớm cho bà nhà chú; chú bảo đêm qua nằm nhà không sang, và kể thoáng chiều nay có gã tay quấn băng hỏi đường cùng bóng áo nâu giống ông nội ngoài cuối ngõ.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Chiếc bật lửa cũ của ông nội* trong túi chú — xác nhận là chú Bảy thật và bóng áo nâu ngoài ngõ dính dáng tới đồ ông nội. |
| **Soi Bóng** | `Normal` — "Bóng chú Bảy đổ rõ nét, ấm áp trên vách gỗ — hoàn toàn là người sống!" |
| **Ép Khai** | Nhớ thêm giọng gã quấn băng cổ tay nghe quen quen như người từng bỏ làng đi biệt tích ngay sau năm lật đò (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Giật mình suýt đánh rơi ấm nước vối. |
| **Hộ Thân** | Chưa mở tại Khách #3 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n3_c3_01` — **Chú Bảy:** "An ơi, đêm qua mưa lớn quá chú đau khớp nằm bẹp ở nhà cả tối chẳng sang thăm mày được. Tối nay đỡ hơn chút, chú mang ấm nước vối sang, tiện bán cho chú một bộ <b><color=#E8C56E>Tiền Vàng & Nhang Đèn</color></b> về thắp sớm cho bà nhà chú."
  - `n3_c3_02` — **Chú Bảy:** "À, chiều nay ngoài quán nước đầu cầu có gã lạ mặt quấn vải trắng kín cổ tay cứ hỏi đường xuống xóm mình. Tới chập tối chú lại thoáng thấy bóng ai mặc áo nâu giống hệt ông mày đi phía cuối ngõ, lạ thật đấy."
- **Ép Khai (`epKhaiDialogues`):**
  - `n3_c3_ep` — **Chú Bảy:** "Khói gì nồng thế cháu... À nhắc cái gã quấn băng cổ tay ấy, lúc hắn quay lưng đi chú nghe giọng lờ mờ quen lắm — cứ như người từng sống ở xóm này rồi bỏ biệt xứ ngay sau năm lật đò ấy."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n3_c3_tg` — **Chú Bảy:** "Úi giời thằng An! Chú Bảy thật bằng xương bằng thịt sang mua hàng mà mày rắc tro gạo vào người chú thế à?!"
- **Các nhánh Kết quả:**
  - **Giao đúng (`tien_vang`):**
    - `n3_c3_ok` — **Chú Bảy:** "Ừ, cảm ơn cháu nhé. Gói kỹ thế này đỡ ướt mưa. Thôi chú về kẻo lạnh khớp, cháu nhớ uống nước vối cho ấm bụng."
  - **Giao sai món lễ:**
    - `n3_c3_fail` — **Chú Bảy:** "Ơ chú mua tiền vàng nhang đèn thắp bàn thờ chứ đâu mua thứ này cháu ơi? Đầu óc cháu đêm nay có ổn không đấy?"
  - **Từ chối / Tiễn khách (Sai):**
    - `n3_c3_ref` — **Chú Bảy:** "Ơ chú sang mua đàng hoàng trả tiền mà cháu lại xua chú về à? Hay cháu bị ai dọa đến hoảng rồi?"
  - **Trấn yểm (Sai):**
    - `n3_c3_exo_01` — **Chú Bảy:** "Trời đất ơi An! Chú Bảy đầu ngõ mà mày cũng đốt bùa trấn à?!"
    - `n3_c3_exo_02` — *(Lời dẫn chuyện)*: *Chú Bảy hốt hoảng lùi vội ra bậc cửa; lá bùa phạm người dương dội ngược luồng lạnh làm tôi rùng mình.*

- **Quyết định đúng:** `ServeOffering` (`tien_vang`) | **Thưởng:** `15` HH (+`5` không bùa) | **Phạt sai:** `-1` Dương Khí.
- **Mở khóa Sổ Hóa Vàng:** `Ledger_09_BongAoNauBenCu.asset` (`journal_n3_spotted_coat`).

---

### KHÁCH 4 (`n3_04`) — CÔ SỢI *(Vong linh thợ may)*
- **File SO đề xuất:** `N3_04_CoSoi.asset` | **Loại khách:** `BenevolentSpirit` (Vong linh thiện vãng lai)
- **Ngoại hình (`appearanceNote`):** Cô gái trẻ mặc áo cánh vải phin bạc màu, gầy mảnh, đôi bàn tay trắng xanh đặt khẽ lên mép gỗ có mấy nốt kim khâu mờ, giọng nhỏ nhẹ lễ phép.
- **Vật phẩm trên quầy:** **Cuộn chỉ trắng lạnh sương** — Cuộn chỉ quấn trên ống gỗ nhỏ, mát lạnh như sương khuya nhưng sạch tinh, thoảng mùi vải hồ cũ.
- **Suy luận không cần bùa:** Dấu hiệu vong linh thiện thanh sạch (lạnh nhẹ, không mùi bùn, lời kể hiền lành nhất quán), xin `Quần Áo Giấy` để chống lạnh tháng Bảy; không nhắc tới góc bàn.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n3_04_clue` | `isOnCounterItem`: `false` (ngón trỏ tay phải)
  - `clueTitle`: **Chiếc đê khâu bằng đồng cũ**
  - `clueDescription`: Chiếc đê đồng mòn bóng vì nhiều năm cầm kim khâu — một vong linh thợ may hiền lành mất sớm vì lao lực, không mang oán khí.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Vong thiện thợ may, đồ đặt quầy sạch sẽ lạnh sương, xin Quần Áo Giấy.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Chiếc đê khâu bằng đồng cũ* — xác nhận vong linh thiện vô hại. |
| **Soi Bóng** | `FaintSpirit` — "Bóng cô gái mảnh mai mờ nhạt như sợi khói trắng trên vách — Vong linh thiện." |
| **Ép Khai** | Khẽ mỉm cười buồn kể mình mất vì đổ bệnh bên máy khâu, tháng Bảy về qua ngõ thấy đèn dầu ấm nên ghé xin manh áo (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Rụt tay lại đầy tủi thân và sợ hãi. |
| **Hộ Thân** | Chưa mở tại Khách #4 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n3_c4_01` — **Cô Sợi:** "Chào cậu chủ nhỏ... Cả đời tôi khâu áo cho người ta, tới lúc đi rồi chỉ còn tấm áo mỏng này. Đêm 13 gió buốt quá, cậu hóa giúp tôi một bộ <b><color=#E8C56E>Quần Áo Giấy</color></b> được không?"
  - `n3_c4_02` — **Cô Sợi:** "Tôi chỉ còn cuộn chỉ trắng này đặt lại làm duyên... Ông cụ nhà cậu trước vẫn hay thương người lỡ đường."
- **Ép Khai (`epKhaiDialogues`):**
  - `n3_c4_ep` — **Cô Sợi:** "Hương dẫn hồn ấm quá... Tôi mất sớm vì lao lực trong xưởng may trên phố huyện, không phải người ở bến sông này đâu. Chỉ thấy đêm nay ngoài ngõ toàn hơi lạnh tanh, cậu cẩn thận kẻo mở nhầm cửa."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n3_c4_tg` — **Cô Sợi:** "Ôi... đừng rắc tro gạo! Tôi không có ác ý gì đâu, sao cậu lại xua đuổi tôi..."
- **Các nhánh Kết quả:**
  - **Giao đúng (`quan_ao_giay`):**
    - `n3_c4_ok` — **Cô Sợi:** "Ấm áp quá, đa tạ cậu chủ nhỏ. Ngoài ngõ đêm nay sương đặc lắm, cậu nhớ giữ lấy ngọn đèn bình yên qua đêm nhé."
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
- **Vật phẩm trên quầy:** **Mấy đồng xu cũ bọc giấy báo** — Mẩu giấy báo thấm ướt vệt nước sẫm từ bên trong, lạnh buốt và thoảng mùi ẩm tanh khi đặt xuống bàn.
- **Suy luận không cần bùa:** Không nhắc tới góc bàn! Sơ hở nằm ở mẩu giấy báo thấm nước sẫm lạnh buốt, giọng nói the thé không đều hơi và câu hỏi lạ đời đòi mở chốt cửa bước sát vào *"hơ tay gần ngọn đèn dầu"* dù miệng bảo mới đi lễ chùa làng về.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n3_05_clue` | `isOnCounterItem`: `false` (dưới vạt áo & đầu ngón tay)
  - `clueTitle`: **Gót chân phù nước & móng tay đen bùn**
  - `clueDescription`: Dưới vạt áo nâu là đôi bàn chân sưng trắng không mang dép, dính bết bùn sông; các móng tay dài đen kịt mùi rong thối!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Giả bà cụ đi chùa mua Tiền Vàng & Nhang Đèn, giấy báo bọc tiền thấm nước sẫm lạnh và cứ gạ mở cửa bước vào sát quầy hơ tay.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Gót chân phù nước & móng tay đen bùn*, chuyển chân dung lộ nguyên hình. |
| **Soi Bóng** | `DistortedOrNone` — "Bóng đổ lên vách không phải bà cụ còng lưng, mà là một thân hình cao lênh khênh, tóc ướt xõa kín mặt!" |
| **Ép Khai** | Giọng hiền lành vỡ tan thành tiếng cười rít khàn đặc, thú nhận chỉ muốn lừa An mở cửa để kéo xuống bến (`useRevealedPortrait = true`). |
| **Tro Gạo** | `troGaoExposesCustomer = true`, `troGaoScaresCustomer = false` — Khăn mỏ quạ bốc khói xám tuột xuống, để lộ gương mặt phù nước trắng bệch (`useRevealedPortrait = true`). |
| **Hộ Thân** | Chưa mở tại Khách #5 *(dán dưới quầy; chặn `-1 Dương Khí` nếu lỡ giao lễ).* |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n3_c5_01` — **Bà Cụ Khăn Mỏ Quạ:** "Cháu ơi, bà đi lễ tối ngoài chùa về muộn quá. Gói giúp bà một xấp <b><color=#E8C56E>Tiền Vàng & Nhang Đèn</color></b> về cúng trong nhà nhé."
  - `n3_c5_02` — **Bà Cụ Khăn Mỏ Quạ:** "Ngoài hiên gió buốt quá mà tay bà cóng cứng cả rồi... cháu mở hé chốt cửa cho bà bước vào sát quầy hơ tay bên đèn dầu một lát được không?"
- **Ép Khai (`epKhaiDialogues`):**
  - `n3_c5_ep` — **Bà Cụ Khăn Mỏ Quạ:** "Khè... khè... khói hương rát quá! Bà nào đi chùa ở cái giờ này! Đêm 13 nước lạnh thấu xương, ta chỉ chờ mày mở cửa để lôi xuống Bến Cũ nằm chung thôi!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n3_c5_tg` — **Bà Cụ Khăn Mỏ Quạ:** "Áaa! Tro gạo cháy rách cả khăn của ta rồi! Thằng ranh con mắt tinh gớm!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — ác linh không được giao lễ).*
  - **Giao sai món lễ:**
    - `n3_c5_fail_01` — **Bà Cụ Khăn Mỏ Quạ:** "Hí hí... cháu ngoan lắm, đưa tay ra đây cho bà nắm nào!"
    - `n3_c5_fail_02` — *(Lời dẫn chuyện)*: *Mười đầu ngón tay lạnh buốt đen bùn bất ngờ quặp lấy cổ tay tôi, luồng âm khí lạnh toát tràn vào gian tiệm.*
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
- **Ngoại hình (`appearanceNote`):** Người đàn ông tầm năm mươi tuổi, mặc áo sơ mi sẫm ướt đẫm hai vai vì mưa tạt, gương mặt khắc khổ, giọng nói trầm đục chậm rãi.
- **Vật phẩm trên quầy:** **Tờ tiền ấm & nắm hương gãy nửa** — Tiền giấy khô ráo ấm hơi người, đặt cạnh bó hương bị gãy vì trượt chân trên đường đất.
- **Suy luận không cần bùa:** Dù giọng trầm buồn và vai áo ướt mưa, nhưng ông có hơi thở rõ, tiền ấm khô ráo, và mua `Đèn Hoa Đăng & Thẻ Đò` để sáng mai thả ngoài **bến huyện** nhân ngày giỗ em gái — hoàn toàn khớp luật Sổ Hóa Vàng!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n3_06_clue` | `isOnCounterItem`: `false` (thò mép từ túi áo ngực)
  - `clueTitle`: **Tờ vé xe khách tỉnh còn mới**
  - `clueDescription`: Vé xe khách tuyến liên huyện in ngày hôm nay `13/7` — hoàn toàn là người sống lặn lội đường xa về cúng giỗ.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Người sống từ huyện bên về giỗ em gái, xin Đèn Hoa Đăng & Thẻ Đò thả bến huyện sáng mai.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Tờ vé xe khách tỉnh còn mới* — khẳng định 100% người sống đường xa. |
| **Soi Bóng** | `Normal` — "Bóng người đàn ông đứng ngay ngắn, đổ đậm lên vách gỗ." |
| **Ép Khai** | Khẽ trầm giọng thú nhận em gái mất hồi còn trẻ trong một trận lũ ở quê ngoại, năm nào tới tháng Bảy ông cũng lẳng lặng bắt xe sang thả đèn (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Sững người phủi vai áo, nét mặt buồn xen lẫn giận dữ. |
| **Hộ Thân** | Chưa mở tại Khách #6 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n3_c6_01` — **Ông Tám:** "Chào cậu. Tôi đi xe khách từ huyện bên sang tới đây thì trời đổ mưa, tìm mãi mới thấy tiệm còn đèn."
  - `n3_c6_02` — **Ông Tám:** "Cậu bán cho tôi một bộ <b><color=#E8C56E>Đèn Hoa Đăng & Thẻ Đò</color></b>. Mai giỗ cô em gái mất sớm, tôi định ra bến huyện thả sớm cho kịp giờ."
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
    - `n3_c6_exo_02` — *(Lời dẫn chuyện)*: *Ông Tám sững sờ lùi khỏi hiên nhà rồi bước nhanh vào màn mưa; tàn bùa phạm luật phản ngược làm tôi lạnh buốt ngực.*

- **Quyết định đúng:** `ServeOffering` (`hoa_dang_the_do`) | **Thưởng:** `20` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 7 (`n3_07`) — CHÚ TƯ KÉO NHỊ *(Vong linh nghệ nhân hát xẩm)*
- **File SO đề xuất:** `N3_07_ChuTuKeoNhi.asset` | **Loại khách:** `BenevolentSpirit` (Vong linh thiện vãng lai — Báo động trước Khách #8)
- **Ngoại hình (`appearanceNote`):** Người đàn ông gầy gò mặc áo bà ba sờn vai, nách kẹp cây đàn nhị cũ đã đứt mất một dây, nước da tái xanh nhẹ nhưng nụ cười hiền hậu chất phác.
- **Vật phẩm trên quầy:** **Miếng nhựa thông cũ** — Mát lạnh như sương đêm nhưng thoang thoảng mùi gỗ thông thơm dịu, sạch tinh.
- **Suy luận không cần bùa:** Dấu hiệu vong linh thiện thanh sạch, lời nói chân thành ấm áp, xin `Tiền Vàng & Nhang Đèn`; không nhắc tới góc bàn. Kèm lời cảnh báo sát nút về cái bóng áo nâu ngoài đầu ngõ!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n3_07_clue` | `isOnCounterItem`: `false` (bàn tay phải đặt lên quầy)
  - `clueTitle`: **Đầu ngón tay chai sần kéo dây đàn**
  - `clueDescription`: Các vết chai cũ mảnh trên đầu ngón tay sạch sẽ, không chút bùn sông hay rong rêu — một vong linh hát xẩm hiền lành.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Vong thiện kéo nhị xin Tiền Vàng & Nhang Đèn; báo ngoài đầu ngõ vừa có bóng mặc áo vải nâu đứng tập bắt chước dáng đi một ông cụ.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Đầu ngón tay chai sần kéo dây đàn* — xác nhận vong thiện vô hại. |
| **Soi Bóng** | `FaintSpirit` — "Bóng người ôm cây đàn nhị mờ nhạt như làn sương đêm — Vong linh thiện." |
| **Ép Khai** | Khẽ thở dài kể lúc nãy nghe bóng áo nâu kia lầm bầm nhại giọng khàn gọi tên *"An"* nghe rợn cả gáy (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Giật mình ôm đàn lùi lại đầy buồn bã. |
| **Hộ Thân** | Chưa mở tại Khách #7 *(dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai).* |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n3_c7_01` — **Chú Tư Kéo Nhị:** "Chào cậu chủ nhỏ. Tôi xưa hay ngồi kéo nhị ở bến chợ, tháng Bảy ghé qua xin cậu hóa giúp xấp <b><color=#E8C56E>Tiền Vàng & Nhang Đèn</color></b> lấy chút hơi ấm."
  - `n3_c7_02` — **Chú Tư Kéo Nhị:** "Mà cậu cẩn thận nhé... Nãy đi ngang đầu ngõ, tôi thấy có bóng người mặc áo vải nâu đứng trong mưa tập bắt chước dáng đi một ông cụ, trông lạnh lẽo gớm ghiếc lắm."
- **Ép Khai (`epKhaiDialogues`):**
  - `n3_c7_ep` — **Chú Tư Kéo Nhị:** "Khói hương ấm quá cậu ơi... Tôi chẳng giấu gì đâu, nãy đi qua tôi còn nghe cái bóng áo nâu ấy tập nhại giọng khàn gọi tên 'An' nữa cơ! Đừng tin mặt mũi kẻ sắp gõ cửa nhé!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n3_c7_tg` — **Chú Tư Kéo Nhị:** "Ấy chết... tôi là người hát xẩm hiền lành ghé báo tin giúp cậu thôi mà, sao cậu lại vãi tro gạo đuổi tôi..."
- **Các nhánh Kết quả:**
  - **Giao đúng (`tien_vang`):**
    - `n3_c7_ok` — **Chú Tư Kéo Nhị:** "Đa tạ cậu nhiều lắm, có nén hương ấm hẳn lòng. Ngoài sông đêm 13 nhiều thứ dữ kéo lên lắm, cậu giữ vững tay bùa nhé!"
  - **Giao sai món lễ:**
    - `n3_c7_fail` — **Chú Tư Kéo Nhị:** "Thứ này không hợp với kẻ hát xẩm nghèo như tôi đâu cậu ơi... Thôi tôi xin phép đi tiếp."
  - **Từ chối / Tiễn khách (Sai):**
    - `n3_c7_ref` — **Chú Tư Kéo Nhị:** "Cậu không bán cho tôi sao... Đành vậy, mưa đêm 13 lạnh quá, tôi đi đây..."
  - **Trấn yểm (Sai):**
    - `n3_c7_exo_01` — **Chú Tư Kéo Nhị:** "Á... rát quá cậu ơi! Cây đàn cũ của tôi chẳng làm hại ai đâu mà cậu nỡ trấn yểm..."
    - `n3_c7_exo_02` — *(Lời dẫn chuyện)*: *Tiếng dây đàn cũ bật đứt khe khẽ rồi bóng chú Tư tan biến trong mưa; ngọn nến Dương Khí lập tức sụt sáng.*

- **Quyết định đúng:** `ServeOffering` (`tien_vang`) | **Thưởng:** `20` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 8 (`n3_08`) — "ÔNG NỘI" *(KHÁCH ĐẶC BIỆT ĐÊM 3 — Linh hồn duy nhất Đ3 nhắc góc bàn)*
- **File SO đề xuất:** `N3_08_BongGiaOngNoi.asset` | **Loại khách:** `EvilSpirit` (`isNight3SpecialGuest = true`)
- **Ngoại hình (`appearanceNote`):** Hình dáng, mái tóc bạc, dáng lưng hơi còng và chiếc áo vải nâu sờn vai giống hệt ông nội. Giọng ấm khàn quen thuộc đến rợn người — nhưng nhìn kỹ: đôi mắt không hề chớp, gấu áo nâu ẩm sũng, và ở nếp rách trước ngực lấp ló một góc giấy viết mực đỏ!
- **Vật phẩm trên quầy:** **Hộp diêm sắt cũ của ông nội** — Đúng chiếc hộp diêm ông hay dùng châm đèn dầu, nhưng vỏ sắt lạnh buốt, khe nắp rỉ nước sẫm ẩm lạnh.
- **Suy luận không cần bùa (3 mâu thuẫn chí mạng):**
  1. **Phá vỡ lời dặn mực đỏ của chính ông nội:** Giục An lấy `Tiền Vàng & Nhang Đèn` rồi *"đóng cửa tiệm đi ngủ sớm, đừng mở nữa"*.
  2. **Không biết món đồ mình tự dán:** Là **linh hồn duy nhất Đêm 3** hỏi tò mò về hơi lạnh nặng vía từ góc bàn tối — ông nội thật sao lại không biết món đồ mình tự tay dán đặt ở đó!
  3. **Khớp tin báo từ Chú Bảy (`n3_03`) & Chú Tư (`n3_07`)** về bóng áo nâu tập bắt chước dáng ông cụ ngoài ngõ!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n3_08_clue` | `isOnCounterItem`: `false` (nếp rách trước ngực chiếc áo nâu)
  - `clueTitle`: **Trang giấy mực đỏ bị xé & Bùa Hộ Thân cháy xém**
  - `clueDescription`: Dưới ánh Kính Chiếu, cổ áo nâu lộ ra lớp bùn đen đặc thay vì da người! Kẹt trong túi áo trong là một trang nhật ký bị xé viết nét mực đỏ của ông nội cùng một lá Bùa Hộ Thân đã làm cháy sém bàn tay kẻ giả dạng!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Tự xưng ông nội nhưng giục đóng cửa tiệm sớm và không biết món đồ góc bàn là gì -> **Vạch trần bằng `Ép Khai` hoặc `Tro Gạo` rồi mới `Trấn yểm` / `Từ chối`** để thu Trang Nhật Ký + Bùa Hộ Thân!

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Trang giấy mực đỏ bị xé & Bùa Hộ Thân cháy xém* trong nếp áo rách, chuyển chân dung lộ nguyên hình *(để đặt `IsExposed = true` và giật lại vật phẩm cần dùng thêm `Ép Khai` hoặc `Tro Gạo`).* |
| **Soi Bóng** | `DistortedOrNone` — "Trên vách tiệm không phải bóng ông nội, mà là một khối bóng đen rũ rượi như xác chết đuối đang cố gập lưng bắt chước dáng người già!" |
| **Ép Khai** | **VẠCH TRẦN THÀNH CÔNG (`IsExposed = true`)!** Giọng ông nội vỡ vụn thành tiếng khàn rợn ướt nước; hắn thú nhận nhặt chiếc áo nâu của ông nội ở mép sương Bến Cũ và mượn mặt ông để lừa An mở cửa (`useRevealedPortrait = true`). |
| **Tro Gạo** | **VẠCH TRẦN THÀNH CÔNG (`troGaoExposesCustomer = true`, `IsExposed = true`)!** Hạt gạo vừa vãi ra bùng tia lửa đỏ xé toạc gương mặt giả thành lớp bùn xám (`useRevealedPortrait = true`). *(Tiết kiệm được `Ép Khai` cho Đêm 4!)* |
| **Hộ Thân** | **PHẦN THƯỞNG CỦA KHÁCH NÀY:** Thu được `+1 Bùa Hộ Thân` ngay khi vạch trần & xử lý đúng! |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n3_c8_01` — **"Ông Nội":** "An đấy à cháu... Ông về rồi đây. Mấy hôm nay để cháu trông tiệm một mình vất vả quá, lấy cho ông xấp <b><color=#E8C56E>Tiền Vàng & Nhang Đèn</color></b> rồi đóng cửa tiệm đi ngủ sớm đi, đừng mở nữa."
  - `n3_c8_02` — **"Ông Nội":** "Mà này... trong góc bàn tối kia cháu mới cất thứ gì mà hơi lạnh tỏa ra nặng vía lạ quá? Mở chốt cửa cho ông bước vào trong xem nào..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n3_c8_ep_01` — **Kẻ Giả Dạng Ông Nội:** "Khò... khè...! Mùi hương dẫn hồn chết tiệt làm rách cả giọng ta rồi!"
  - `n3_c8_ep_02` — **Kẻ Giả Dạng Ông Nội:** "Lão già nhà ngươi đã bỏ xác áo lại ngoài mép sương Bến Cũ rồi! Thứ trong góc kia tỏa hơi khí mạnh đến nghẹt thở, ta chỉ cần mượn cái mặt lão là đủ lừa ngươi bước ra ngoài cửa!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n3_c8_tg_01` — **Kẻ Giả Dạng Ông Nội:** "Áaa!! Tro gạo cháy rách cả mặt nạ của ta rồi! Trong túi áo lão già còn cái bùa chết tiệt gì cứ thiêu bỏng ngực ta mãi!"
  - `n3_c8_tg_02` — *(Lời dẫn chuyện)*: *Lớp da mặt hiền từ của "ông nội" nứt toác rơi lả tả thành bùn xám; từ nếp rách trước ngực áo nâu lộ hẳn ra một tờ giấy mực đỏ và một lá bùa son!*
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — kẻ giả dạng tuyệt đối không được giao lễ).*
  - **Giao sai món lễ:**
    - `n3_c8_fail_01` — **Kẻ Giả Dạng Ông Nội:** "Khà khà... cháu ngoan của ông, lại gần đây ông ôm một cái nào..."
    - `n3_c8_fail_02` — *(Lời dẫn chuyện)*: *Đôi tay lạnh buốt nhớt bùn quắp chặt lấy tay tôi kéo mạnh ra khung cửa; tôi giật được tay lại nhưng hơi lạnh đã rút đi một phần Dương Khí.*
  - **Từ chối / Tiễn khách (ĐÚNG — Khi ĐÃ VẠCH TRẦN):**
    - `n3_c8_ref_exp_01` — **Kẻ Giả Dạng Ông Nội:** "Gừ... nhận ra rồi sao?! Bùa trong áo lão già bỏng quá, ta chẳng cần cái áo rách này nữa!"
    - `n3_c8_ref_exp_02` — *(Lời dẫn chuyện)*: *Hắn lột phăng chiếc áo nâu ném xuống thềm rồi tan vào màn mưa. Từ túi áo rơi ra Trang Nhật Ký Bị Xé của ông nội và 1 lá Bùa Hộ Thân còn nguyên nét son!*
  - **Trấn yểm (ĐÚNG — Khi ĐÃ VẠCH TRẦN):**
    - `n3_c8_exo_exp_01` — **Kẻ Giả Dạng Ông Nội:** "Áaa!! Lửa bùa thiêu rụi cả hình hài ta rồi! Lão già đi rồi mà vẫn để lại bùa cản đường ta!"
    - `n3_c8_exo_exp_02` — *(Lời dẫn chuyện)*: *Ánh lửa đỏ son quét tan bóng quái dị ngoài hiên. Chỉ còn lại Trang Nhật Ký Bị Xé của ông nội và 1 lá Bùa Hộ Thân nhẹ nhàng rơi xuống mặt quầy!*
  - **Từ chối / Trấn yểm (ĐÚNG — Khi CHƯA VẠCH TRẦN `IsExposed == false`):**
    - `n3_c8_noexp_01` — **"Ông Nội":** "Hừ... tinh mắt đấy, thế mà cũng không chịu mở cửa cho 'ông nội' à..."
    - `n3_c8_noexp_02` — *(Lời dẫn chuyện)*: *Bóng người mặc áo nâu lùi biến vào màn sương dày. Tôi thoáng thấy một góc giấy viết mực đỏ phất phơ trong túi áo hắn trước khi khuất hẳn — giá mà vừa nãy dùng bùa vạch trần thì đã giữ lại được rồi...*

- **Quyết định đúng:** `Exorcise` hoặc `Refuse` | **Thưởng:** `40` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.
- **Phần thưởng cốt truyện khi `IsExposed == true` + xử lý đúng:**
  - `StoryFlagManager.HasDiaryPage = true` -> Mở khóa `Ledger_10_TrangNhatKyOngNoi.asset`.
  - `+1 Bùa Hộ Thân` (`TalismanType.HoThan`).

---

### KHÁCH 9 (`n3_09`) — CÔ NGUYỆT *(Khách vãng lai — Nhịp nghỉ sau cao trào)*
- **File SO đề xuất:** `N3_09_CoNguyet.asset` | **Loại khách:** `LivingNormal`
- **Ngoại hình (`appearanceNote`):** Người phụ nữ tầm bốn lăm tuổi, cầm chiếc ô vải xanh ướt mưa, thở hơi gấp, gương mặt lo lắng tất tả nhưng ánh mắt ấm áp có sinh khí.
- **Vật phẩm trên quầy:** **Mấy tờ tiền mới & nhánh gừng nhỏ** — Tiền khô ráo ấm hơi tay; nhánh gừng tươi thơm cay nồng.
- **Suy luận không cần bùa:** Mang nhánh gừng tươi, tiền khô ấm, giọng lo lắng tự nhiên của người mẹ mua `Ngựa & Hình Nhân Giấy` giải hạn cầu mẹ tròn con vuông cho con gái sắp sinh -> hoàn toàn là người sống.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n3_09_clue` | `isOnCounterItem`: `false` (trong túi áo khoác mỏng)
  - `clueTitle`: **Sổ khám thai gấp gọn**
  - `clueDescription`: Cuốn sổ khám bệnh viện huyện ghi ngày dự sinh ngay cuối tháng Bảy — hoàn toàn là người mẹ lo cho con gái sắp vượt cạn.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Mang nhánh gừng tươi, tiền khô ấm, xin Ngựa & Hình Nhân Giấy cúng giải hạn cho con gái sắp sinh.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Sổ khám thai gấp gọn* — xác nhận 100% người sống vô hại. |
| **Soi Bóng** | `Normal` — "Bóng người phụ nữ cầm ô đổ rõ nét, ngay ngắn trên vách gỗ." |
| **Ép Khai** | Thú nhận bà thầy đầu xóm phán con bé sinh tháng Cô Hồn nặng vía nên cô lén chạy mưa đi mua lễ cúng giùm con (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Hoảng vía đánh rơi nhánh gừng, cuống cuồng phủi áo. |
| **Hộ Thân** | Đã có thể dán dưới quầy (nếu nhận từ Khách #8); tự cháy chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n3_c9_01` — **Cô Nguyệt:** "May quá tiệm vẫn sáng đèn! Cháu ơi, gói giúp cô một bộ <b><color=#E8C56E>Ngựa & Hình Nhân Giấy</color></b> thật cẩn thận nhé."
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
    - `n3_c9_exo_02` — *(Lời dẫn chuyện)*: *Cô Nguyệt hoảng loạn quay người chạy vội ra đầu ngõ; bùa trấn phạm người dương dội ngược khói lạnh khiến tôi choáng váng.*

- **Quyết định đúng:** `ServeOffering` (`ngua_nha_giay`) | **Thưởng:** `15` HH (+`5` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 10 (`n3_10`) — KẺ ĐỘI NÓN CŨ *(Boss chốt Đêm 3)*
- **File SO đề xuất:** `N3_10_KeDoiNonCu.asset` | **Loại khách:** `EvilSpirit` (Ác linh ngụy trang trầm mặc cuối Đêm 3)
- **Ngoại hình (`appearanceNote`):** Người đàn ông đội chiếc nón lá cũ sụp thấp che quá mắt, mặc áo khoác tối màu khô mặt ngoài nhưng gấu áo nặng trĩu nước; đứng im lìm ngoài bậc cửa, giọng trầm đều lạnh buốt.
- **Vật phẩm trên quầy:** **Mảnh vải áo mưa cũ bọc tiền** — Bọc vải sẫm ẩm lạnh, cộm lên bên trong như xấp tiền lẻ, thoảng mùi ẩm sâu khó chịu.
- **Suy luận không cần bùa (độ khó Đêm 3):** Không nhắc tới góc bàn và khớp hoàn toàn món lễ `Đèn Hoa Đăng & Thẻ Đò`! Sơ hở nằm ở chiếc bọc vải ẩm lạnh bất thường, thái độ đứng im không cởi nón và lời buột miệng lạnh gáy *"mười lăm năm rồi mà nước Bến Cũ vẫn chẳng cho ai lên bờ"*.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n3_10_clue` | `isOnCounterItem`: `true` (bọc vải đặt trên quầy)
  - `clueTitle`: **Bọc vải giấu vỏ ốc bùn thối rữa**
  - `clueDescription`: Dưới ánh Kính Chiếu, bên trong mảnh vải áo mưa hoàn toàn không có tờ tiền nào — chỉ là một nắm vỏ ốc mục và bùn sông đen đặc đang rỉ nước tanh!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Giả mua Đèn Hoa Đăng & Thẻ Đò khớp luật lễ, nhưng bọc vải ẩm lạnh bất thường, lại lỡ lời nói *"mười lăm năm nước vẫn chẳng cho ai lên bờ"* và nhắc đêm mai có kẻ sống sót năm xưa tới tìm.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Bọc vải giấu vỏ ốc bùn thối rữa*, chân dung chuyển sang nguyên hình rợn người. |
| **Soi Bóng** | `DistortedOrNone` — "Trên vách không phải bóng một người, mà chập chờn ba bốn cánh tay đen ướt rũ đang đan vào nhau vươn qua ô cửa!" |
| **Ép Khai** | Giọng vỡ ra lạnh buốt, thừa nhận chỉ muốn kéo thêm người thế chỗ trước khi kẻ gây họa năm xưa mò tới tiệm vào đêm áp Rằm (`useRevealedPortrait = true`). |
| **Tro Gạo** | `troGaoExposesCustomer = true`, `troGaoScaresCustomer = false` — Vạch tro bốc khói xanh rát bỏng, vành nón bật ngửa lộ gương mặt xám ngắt phù nước (`useRevealedPortrait = true`). |
| **Hộ Thân** | Đã có thể dán dưới quầy (nếu nhận từ Khách #8); tự cháy chặn `-1 Dương Khí` nếu lỡ giao nhầm lễ! |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n3_c10_01` — **Kẻ Đội Nón Cũ:** "Đêm 13 sắp tàn rồi... Bán cho tôi một bộ <b><color=#E8C56E>Đèn Hoa Đăng & Thẻ Đò</color></b> để tôi mang ra mép nước thả cho người khuất mặt."
  - `n3_c10_02` — **Kẻ Đội Nón Cũ:** "Mười lăm năm rồi mà nước Bến Cũ vẫn lạnh quá, chẳng chịu cho ai lên bờ... Đêm mai áp Rằm rồi, cẩn thận có kẻ sống sót năm xưa tự tìm tới gõ cửa đấy..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n3_c10_ep` — **Kẻ Đội Nón Cũ:** "Khè... hương cháy rát cả xương cốt ta rồi! Đèn hoa đăng của ngươi làm sao soi nổi đáy sông tối om?! Ta chỉ muốn kéo thêm kẻ thế chỗ trước lúc kẻ gây họa năm xưa mò tới tiệm này vào đêm áp Rằm!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n3_c10_tg` — **Kẻ Đội Nón Cũ:** "Gừ... áaa! Tro gạo cháy bỏng cả cằm ta rồi! Thằng nhóc nhà lão già giỏi gớm!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — ác linh không được giao lễ).*
  - **Giao sai món lễ:**
    - `n3_c10_fail_01` — **Kẻ Đội Nón Cũ:** "Khà khà... cầm nắm vỏ ốc của ta rồi nhé, xuống mép bến thả đèn cùng ta nào!"
    - `n3_c10_fail_02` — *(Lời dẫn chuyện)*: *Luồng hơi nước đen đặc từ dưới vành nón ập thẳng qua quầy, đẩy tôi lùi lại một bước, ngọn nến Dương Khí chao đảo dữ dội.*
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n3_c10_ref_01` — **Kẻ Đội Nón Cũ:** "Hừ... đóng chặt cửa thế sao. Đêm 14 áp Rằm sắp tới rồi, để xem ngươi có nhìn thấu được lòng người sống không..."
    - `n3_c10_ref_02` — *(Lời dẫn chuyện)*: *Chiếc nón lá cũ lùi khuất vào màn sương xanh rêu; mảnh vải bọc vỏ ốc bùn trên bàn tan rã thành vũng nước đen.*
  - **Trấn yểm (ĐÚNG):**
    - `n3_c10_exo_01` — **Kẻ Đội Nón Cũ:** "Áaa!! Khói bùa thiêu rã hết áo ta rồi! Nhưng đêm mai áp Rằm, thứ gõ cửa nhà ngươi còn đáng sợ hơn cả ma sông đấy!"
    - `n3_c10_exo_02` — *(Lời dẫn chuyện)*: *Ánh lửa đỏ son bùng lên xé tan màn sương lạnh ngoài bậc cửa; tiếng rít khàn đục tắt lịm khi tiếng gà báo canh khuya vọng từ xa.*

- **Quyết định đúng:** `Exorcise` hoặc `Refuse` | **Thưởng:** `30` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

## 4. KIỂM TRA CÂN BẰNG PUZZLE & MẠCH CỐT TRUYỆN ĐÊM 3

### 4.1. Phân bổ hành động & 4 Món Lễ (Không có `do_khong_nguoi`)
- **Tiền Vàng & Nhang Đèn (`tien_vang`):** 2 khách (`n3_03` Chú Bảy thật mua lễ!, `n3_07` Chú Tư Kéo Nhị)
- **Quần Áo Giấy (`quan_ao_giay`):** 1 khách (`n3_04`)
- **Ngựa & Hình Nhân Giấy (`ngua_nha_giay`):** 2 khách (`n3_01`, `n3_09`)
- **Đèn Hoa Đăng & Thẻ Đò (`hoa_dang_the_do`):** 1 khách (`n3_06`)
- **Chỉ `Refuse` (`GuiltyLiar`):** 1 khách (`n3_02` Chị Thơm — cấm `Exorcise`)
- **`Exorcise` hoặc `Refuse` (`EvilSpirit`):** 3 khách (`n3_05`, `n3_08` – Khách Đặc Biệt, `n3_10`)
- **Chiếc Đò Giấy Không Người (`do_khong_nguoi`):** `0` (ẩn hoàn toàn ở Đêm 3).

### 4.2. Cân bằng Kinh tế Hương Hỏa & Chiến thuật Đêm 3 -> Đêm 4
- **Tổng thưởng cơ bản (10 khách):** `15 + 25 + 15 + 20 + 25 + 20 + 20 + 40 + 15 + 30 = 225 Hương Hỏa` (tối đa `+85` HH thưởng không dùng bùa, cộng thêm `+10` HH mỗi lần Trấn yểm đúng 3 ác linh = tối đa `+30` HH).
- Theo bảng giá chế tạo giữa hai đêm mới (`KinhChieu/SoiBong: 30 HH`, `TroGao: 40 HH`, `EpKhai: 50 HH`, `TinhQuan: 70 HH`, `HoThan: 80 HH`; số lượt chế tạo ngẫu nhiên `0–3` / `0–1`), dùng **`Bùa Tro Gạo`** vạch trần Khách Đặc Biệt #8 (`n3_08`) giúp nhận trọn **Trang Nhật Ký + Bùa Hộ Thân** (đồng thời mở khóa chế tạo `HoThan`) mà vẫn giữ nguyên `Bùa Ép Khai` cho Đêm 4.
