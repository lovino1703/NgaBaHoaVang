# ĐÊM 4 (14/7 ÂM LỊCH) – ÁP RẰM & LỜI DỐI TRÁ CỦA THỦ PHẠM

> **Tài liệu Kịch bản & Giải đố Chuẩn hóa (Narrative & Puzzle Design)**  
> **Dự án:** Ngã Ba Hóa Vàng  
> **Bám sát:** `docs/GDD.md`, `RULES.md`, `docs/handoff/coder.md`, `docs/handoff/writer.md`  
> **Trạng thái:** Bản chuẩn hóa lần 3 (đã cập nhật động cơ Hướng 1 của Thủ phạm, tiết chế Chú Bảy, giảm tần suất linh hồn nhắc góc bàn xuống 1 khách và chỉ in đậm vàng món lễ khách yêu cầu)

---

## 1. TỔNG QUAN ĐÊM 4

### 1.1. Thông số NightConfig (`NightConfig_04.asset`)
- **Đêm số:** `4` — **Ngày âm:** `14/7 Âm lịch` — **Tiêu đề:** `Áp Rằm & Lời Dối Trá Của Thủ Phạm`
- **Mục tiêu đêm (`nightObjectiveHint`):** Đêm bản lề có độ khó quan sát và áp lực tài nguyên cao nhất. Người chơi phải tỉnh táo phân biệt người sống – kẻ nói dối – ác linh ngụy trang cấp cao, giữ lại ít nhất 1 lá `Bùa Ép Khai` cho vị khách cuối cùng (**Ông Ba Hào – Kẻ thủ phạm vụ chìm đò 15 năm trước**) để vạch trần lời dối trá về Lễ Thế Mạng và thu **Chứng cứ tội phạm + Công thức chế tạo Chiếc Đò Siêu Thoát**.
- **Không khí / Thời tiết:** Mưa nặng hạt kèm sấm xa, gió sông rít qua khe cửa (`rainIntensity = 0.78`), sương xanh rêu dày đặc, ánh đèn dầu rung mạnh liên hồi.
- **Số lượng khách:** **10 vị khách** (không hiển thị bộ đếm số khách còn lại trên HUD).
- **Quy tắc Lore & Định dạng (BẮT BUỘC):**
  1. **Chiếc Đò Giấy Không Người:** Ẩn hoàn toàn với 9 vị khách đầu (`n4_01`–`n4_09`). **CHỈ XUẤT HIỆN** vào đúng lượt **Khách #10 (`n4_10` – Ông Ba Hào)** khi hắn hỏi mượn và **chưa bị vạch trần bằng `Bùa Ép Khai`** (không ghi chữ `(CẤM GIAO)` lên nút chọn). Ngay khi dùng `Bùa Ép Khai` vạch trần, hệ thống **ẩn hoàn toàn** lựa chọn giao chiếc đò / đồng ý làm lễ!
  2. **Tần suất linh hồn nhắc góc bàn:** Chỉ duy nhất **1 linh hồn** trong Đêm 4 (`n4_07` – Cụ Bà Lạc Cháu, thoáng 1 câu sau khi giao đúng lễ) cảm nhận mơ hồ hơi vía sâu buồn trong góc bàn. Toàn bộ ác linh (`n4_02`, `n4_06`, `n4_09`) đều không nhắc tới góc bàn. *(Riêng Ông Ba Hào #10 là người sống — thủ phạm từng rình thấy ông nội làm lễ 15 năm trước nên gọi thẳng tên Chiếc Đò Giấy Không Người).*
  3. **Định dạng thoại:** Không tô đỏ hay in đậm manh mối trong lời thoại; chỉ in đậm vàng (`<b><color=#E8C56E>...</color></b>`) đúng tên món lễ / vật phẩm mà khách yêu cầu.

### 1.2. Cơ cấu 10 vị khách Đêm 4
- **Người quen đầu ngõ (`RegularCustomer`):** `1/10` — **Chú Bảy** (`n4_04`), ghé ngắn mang bó ngải cứu sang, nhắc trời sắp nổi giông lớn như năm xưa rồi vội về (không báo trước sự xuất hiện của thủ phạm và không gợi ý bùa).
- **Khách lạ / Vãng lai người sống (`LivingNormal`):** `3/10` — **Anh Quân** (`n4_01`), **Bà Sáu Bến Mới** (`n4_05`), **Chị Hoa** (`n4_08`).
- **Vong linh thiện vãng lai (`BenevolentSpirit`):** `1/10` — **Cụ Bà Lạc Cháu** (`n4_07`).
- **Người sống mang tội / Kẻ nói dối (`GuiltyLiar`):** `2/10` — **Ông Hai Phán** (`n4_03` – mồi nhử tiêu hao `Bùa Ép Khai`) và **Ông Ba Hào** (`n4_10` – **Thủ phạm 15 năm trước**, `isNight4Culprit = true`).
- **Ác linh / Kẻ giả dạng (`EvilSpirit`):** `3/10` — **Người Phụ Nữ Bế Gói Vải** (`n4_02`), **Gã Thương Lái Áo Đen** (`n4_06`), **Kẻ Kéo Lưới Đêm** (`n4_09`).

### 1.3. Trạng thái 6 Lá Bùa tại Đêm 4
| Lá bùa (`TalismanType`) | Nhóm | Trạng thái Đêm 4 | Ghi chú chiến thuật |
| :--- | :--- | :--- | :--- |
| **Bùa Kính Chiếu** (`KinhChieu`) | Soi | Đã mở | Soi dấu vết ẩn; trên **Khách #10** soi lộ dao bấm gỉ khắc tên "Hào", mặt dây chuyền bạc cũ của mẹ & giấy ghi chép Lễ Thế Mạng trong bọc vải, nhưng không tự ẩn nút làm lễ — vẫn cần `Ép Khai`. |
| **Bùa Soi Bóng** (`SoiBong`) | Soi | Đã mở | Phân biệt `Normal` / `FaintSpirit` / `DistortedOrNone`. Trên **Khách #10** hiện bóng `Normal` (người sống!). |
| **Bùa Ép Khai** (`EpKhai`) | Ép khai | **QUAN TRỌNG NHẤT ĐÊM 4** | **BẮT BUỘC giữ ít nhất 1 lá cho Khách #10 (Ông Ba Hào)** để vạch trần lễ thế mạng, ẩn lựa chọn đồng ý làm lễ và thu **Chứng cứ + Công thức Đò Siêu Thoát**. |
| **Bùa Tro Gạo** (`TroGao`) | Ép khai | Đã mở | Vạch trần Ác linh (`n4_02`, `n4_06`, `n4_09`) để tiết kiệm `Ép Khai`. **KHÔNG vạch trần được Thủ phạm #10** (vì là người sống -> phạt `-10 HH`). |
| **Bùa Hộ Thân** (`HoThan`) | Phòng thủ | Đã mở **chỉ khi `HasDiaryPage == true`** (từ `n3_08` Đêm 3) | Dán dưới quầy, tự cháy chặn `-1 Dương Khí` khi đoán sai *(nếu chưa vạch trần `n3_08` ở Đêm 3 thì cả khay bùa lẫn chế tạo giữa đêm đều chưa mở; không ngăn được hành động tự nguyện chọn `Đồng ý làm lễ` ở #10).* |
| **Bùa Tịnh Quán** (`TinhQuan`) | Phòng thủ | Chế tạo bùa giữa hai đêm | `isInterNightOnly = true` — chế tạo (giá `70 HH`, lượt `0–1`/đêm) và đốt giữa 2 đêm để hồi `+1 Dương Khí`, không dùng lên khách. |

### 1.4. Hội thoại mở đầu Đêm 4 (`nightIntroDialogues`)
1. `n4_intro_01` — **An:** "Đêm 14 tháng Bảy — đêm áp Rằm. Tiếng sấm ì ầm ngoài sông, gió mưa thổi thốc từng cơn như muốn đẩy tung cánh cửa tiệm."
2. `n4_intro_02` — **An:** "Đêm áp Rằm rồi mà lòng cứ bồn chồn không yên, gió lạnh ngoài bến càng lúc càng nặng. Phải tính toán từng lá bùa thật kỹ mới được."

### 1.5. Các trang Sổ Hóa Vàng mới trong Đêm 4 (`LedgerEntrySO`)
| Asset / `entryId` | Tab (`LedgerTabType`) | Điều kiện mở | Tiêu đề & Nội dung tóm tắt |
| :--- | :--- | :--- | :--- |
| `Ledger_11_LoiCanhBaoDemApRam.asset` (`journal_n4_culprit_approaching`) | `JournalAndEvidence` | Mở sau khi xử lý đúng Khách #4 (**Chú Bảy**) | **Đêm giông áp Rằm:** Chú Bảy mang ngải cứu sang đặt cạnh cửa cho tôi tránh gió độc, bảo bầu trời đêm 14 vần vũ nặng nề y hệt đêm bão mười lăm năm trước. *(Nếu đã dùng Bùa Ép Khai lên Chú Bảy, biết thêm người quen cũ trong xóm từng dính nợ cờ bạc rồi biệt tích sau đêm lật đò tên là Ba Hào).* |
| `Ledger_12_ChungCuVaCongThuc.asset` (`journal_n4_evidence_and_recipe`) | `JournalAndEvidence` | Mở ngay khi dùng **`Bùa Ép Khai`** vạch trần **Khách #10 (Ông Ba Hào)** (`HasEvidence = true`) | **Vật chứng Tội ác & Tờ ghi chép của ông nội:** Thu được con dao bấm gỉ khắc tên "Hào", chiếc mặt dây chuyền bạc cũ của mẹ tôi (hắn cướp cùng túi tiền hàng phiên chợ Rằm 15 năm trước và giữ làm vật dẫn cho lễ thế mạng) cùng tập giấy ghi chép tội lỗi đủ làm bằng chứng báo công an. Kẹp bên trong là tờ giấy chép dở nét chữ ông nội viết về công thức cải biến Chiếc Đò Giấy Không Người — kết hợp Đèn Hoa Đăng, Thẻ Đò và nét mực son của chính tôi, nạn nhân sống sót năm xưa. |

---

## 2. BẢNG TỔNG HỢP NHANH 10 KHÁCH ĐÊM 4

| # | ID | Tên hiển thị | Loại khách (`CustomerType`) | Vật phẩm đặt quầy | Manh mối ẩn (`KinhChieu`) | Bóng (`SoiBong`) | Tro Gạo (`TroGao`) | Quyết định đúng | Thưởng (+Bonus) | Vai trò Puzzle / Lore |
| :-: | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :---: | :--- |
| 1 | `n4_01` | **Anh Quân** (Khách về quê Rằm) | `LivingNormal` | Tờ tiền ướt mưa & chìa khóa xe máy | Vỉ thuốc cảm cúm & giấy đăng ký xe trong túi áo | `Normal` | Phạt `-10 HH` (giật mình) | Giao **Tiền Vàng & Nhang Đèn** | `15` (+`5`) | **Red Herring #1:** Tay lạnh, giọng khàn vì dầm mưa cảm lạnh. |
| 2 | `n4_02` | **Người Phụ Nữ Bế Gói Vải** | `EvilSpirit` | Vòng bạc trẻ con xỉn đen dính bùn | Trong bọc vải không có trẻ con — chỉ là **bó rong đen & gỗ mục**! | `DistortedOrNone` | **Lộ sơ hở** (bọc vải bốc khói) | **Trấn yểm** hoặc **Từ chối** | `25` (+`10`) | **Ác linh #1:** Không nhắc góc bàn; giả người mẹ bế con đòi vào sưởi đèn. |
| 3 | `n4_03` | **Ông Hai Phán** (Thầy bói chợ huyện) | `GuiltyLiar` | Tờ tiền cũ & chiếc la bàn nhỏ | Sổ ghi giá chặt chém cúng Rằm & danh thiếp thầy bói rởm | `Normal` | Phạt `-10 HH` (làm ầm lên) | **Từ chối / Tiễn khách** *(Cấm Trấn yểm)* | `25` (+`10`) | **Mồi nhử đốt `Ép Khai`!** Đòi sai luật lễ (Quần Áo Giấy để giải hạn đường xa) — giải được bằng Sổ/Kính Chiếu! |
| 4 | `n4_04` | **Chú Bảy** (Hàng xóm) | `RegularCustomer` | Nắm ngải cứu khô & bó tỏi | Lọ dầu gió xanh & tờ lịch cũ trong túi áo | `Normal` | Phạt `-10 HH` (trách nhẹ) | **Từ chối / Tiễn khách** | `15` (+`5`) | **Người quen duy nhất Đ4 (đã tiết chế):** Ghé đưa bó ngải cứu, nhắc cơn giông giống đêm bão xưa; không báo trước thủ phạm. |
| 5 | `n4_05` | **Bà Sáu Bến Mới** (Bán nước bến đò) | `LivingNormal` | Tiền lẻ bọc nilon khô & quả cau tươi | Chùm chìa khóa quán nước có móc nhựa đỏ mới tinh | `Normal` | Phạt `-10 HH` (hoảng vía) | Giao **Đèn Hoa Đăng & Thẻ Đò** | `20` (+`10`) | **Red Herring #2:** Làm nghề bến đò thật (Bến Mới, không phải Bến Cũ). |
| 6 | `n4_06` | **Gã Thương Lái Áo Đen** | `EvilSpirit` | Đồng bạc hoa xòe lạnh đóng sương | Cổ áo trong hở vết dây thừng siết tím đen & bùn sông | `DistortedOrNone` | **Lộ sơ hở** (bốc khói đen) | **Trấn yểm** hoặc **Từ chối** | `30` (+`10`) | **Ác linh #2 (Tinh vi):** Không nhắc góc bàn; khớp món lễ Ngựa Giấy, lỡ lời đi thuyền 15 năm chưa cập bến. |
| 7 | `n4_07` | **Cụ Bà Lạc Cháu** | `BenevolentSpirit` | Trâm cài bằng xương cũ thơm mùi bồ kết | Mặt trâm sạch bóng thoảng hương bồ kết, không chút bùn | `FaintSpirit` | Phạt `-10 HH` (buồn rụt tay) | Giao **Quần Áo Giấy** | `25` (+`10`) | **Vong thiện duy nhất Đ4 (Linh hồn duy nhất Đ4 nhắc góc bàn):** Kể dưới Bến Cũ nhiều tiếng cha mẹ khóc gọi con. |
| 8 | `n4_08` | **Chị Hoa** (Khách vãng lai) | `LivingNormal` | Tiền mới ấm & điện thoại màn hình sáng | Tin nhắn chồng dặn mua lễ bình an đi làm xa sau Rằm | `Normal` | Phạt `-10 HH` (hoảng hốt) | Giao **Ngựa & Hình Nhân Giấy** | `20` (+`10`) | **Red Herring #3:** Hớt hải nói tránh vì kiêng đêm áp Rằm, có điện thoại & tiền ấm. |
| 9 | `n4_09` | **Kẻ Kéo Lưới Đêm** | `EvilSpirit` | Phao gỗ mục nát dính rong rêu thối | Mắt lưới mục quấn chặt cổ tay trương trắng bệch đầy bùn | `DistortedOrNone` | **Lộ sơ hở** (lưới cháy khét) | **Trấn yểm** hoặc **Từ chối** | `30` (+`10`) | **Ác linh #3 (Trước Boss):** Ác linh hung tợn đêm áp Rằm, không báo trước khách kế tiếp. |
| 10 | `n4_10` | **Ông Ba Hào** (Người quen cũ) | `GuiltyLiar` (`isNight4Culprit`) | Sơ đồ "Lễ Tìm Người Thân" giả & bọc vải vật dẫn | **Dao bấm gỉ khắc tên "Hào" & mặt dây chuyền bạc cũ của mẹ** | `Normal` | Phạt `-10 HH` *(KHÔNG vạch trần được!)* | **Nhánh 1 (Dùng `Ép Khai`):** Vạch trần -> **Từ chối** *(thu Chứng cứ + Tờ ghi chép)* / **Nhánh 2 (Không vạch trần):** **Từ chối** hoặc **Đồng ý làm lễ** *(Bad Ending 2)* | `50` (+`0`) | **CAO TRÀO ĐÊM 4:** Xuất hiện bất ngờ cuối đêm; người quen cũ nợ cờ bạc cướp tiền chợ Rằm rồi cắt dây diệt khẩu; người duy nhất ngoài ông cháu gọi tên Chiếc Đò Giấy Không Người! |

---

## 3. HỒ SƠ CHI TIẾT 10 VỊ KHÁCH ĐÊM 4

> **Quy ước chung cho 2 lá bùa phòng thủ (`HoThan` & `TinhQuan`) tại Đêm 4:**
> - **Bùa Hộ Thân (`HoThan`):** Chỉ mở khóa (khay bùa & chế tạo) khi đã có `HasDiaryPage == true` từ Đêm 3. Dán sẵn dưới quầy (không dùng trực tiếp lên khách), tự động cháy chặn `-1 Dương Khí` khi chốt sai *(không chặn được việc tự nguyện chọn `Đồng ý làm lễ` ở Khách #10).*
> - **Bùa Tịnh Quán (`TinhQuan`):** Chỉ chế tạo và dùng tại giao diện **Chế tạo bùa giữa hai đêm** (`isInterNightOnly = true`) để hồi `+1 Dương Khí`, không dùng lên khách.

---

### KHÁCH 1 (`n4_01`) — ANH QUÂN *(Khách về quê cúng Rằm)*
- **File SO đề xuất:** `N4_01_AnhQuan.asset` | **Loại khách:** `LivingNormal` (Red Herring tay lạnh & giọng khàn do dầm mưa)
- **Ngoại hình (`appearanceNote`):** Thanh niên tầm ba mươi mặc áo gió ướt sũng vai, run nhẹ vì lạnh, hai bàn tay trắng tái vì đi xe máy dầm mưa đường xa, giọng khàn đục hơi ngạt mũi.
- **Vật phẩm trên quầy:** **Tờ tiền ướt mưa & chìa khóa xe máy** — Chìa khóa sắt thoảng mùi xăng dầu xe máy quen thuộc.
- **Suy luận không cần bùa:** Tay lạnh và giọng khàn dễ gây hiểu nhầm đầu Đêm 4, nhưng anh ho/thở rõ, chìa khóa mùi xăng dầu và mua `Tiền Vàng & Nhang Đèn` phụ mẹ cúng Rằm sáng mai -> người sống.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n4_01_clue` | `isOnCounterItem`: `false` (túi áo khoác ngoài)
  - `clueTitle`: **Vỉ thuốc cảm cúm & giấy đăng ký xe**
  - `clueDescription`: Vỉ thuốc cảm đã uống dở hai viên cùng giấy tờ xe biển tỉnh — đúng là người chạy xe đường xa về quê ăn Rằm bị cảm lạnh.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Chạy xe máy về quê cúng Rằm bị cảm lạnh, xin Tiền Vàng & Nhang Đèn.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Vỉ thuốc cảm cúm & giấy đăng ký xe* — hóa giải nghi ngờ Red Herring. |
| **Soi Bóng** | `Normal` — "Bóng thanh niên mặc áo mưa đổ rõ nét lên vách tiệm — người sống hoàn toàn." |
| **Ép Khai** | Khịt mũi thú nhận lúc chiều tạt qua quán nhậu với bạn cũ nên mới về muộn dính trận mưa lớn, sợ mẹ cằn nhằn (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Ho sặc sụa vì tro bay vào mũi, giật mình lùi lại. |
| **Hộ Thân** | Dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n4_c1_01` — **Anh Quân:** "Khụ... chào em. Anh chạy xe từ thành phố về quê ăn Rằm, dính trận mưa ngang đê nên tay lạnh cóng, giọng khàn cả đi."
  - `n4_c1_02` — **Anh Quân:** "Lấy giúp anh một bộ <b><color=#E8C56E>Tiền Vàng & Nhang Đèn</color></b> nhé, sáng mai mẹ anh dậy sớm bày mâm cúng Rằm tháng Bảy."
- **Ép Khai (`epKhaiDialogues`):**
  - `n4_c1_ep` — **Anh Quân:** "Khụ... khói hương gì sộc lên cay mũi quá! Thật ra anh tạt vào ngồi lai rai với mấy thằng bạn cấp ba nên về trễ gặp mưa dông, giấu sợ mẹ mắng thôi chứ có chuyện gì đâu!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n4_c1_tg` — **Anh Quân:** "Khụ khụ! Này em ơi, anh đang cảm lạnh mà em vãi tro gạo bay mù cả mũi thế này thì chịu sao nổi?!"
- **Các nhánh Kết quả:**
  - **Giao đúng (`tien_vang`):**
    - `n4_c1_ok` — **Anh Quân:** "Cảm ơn em nhé. Đêm áp Rằm mưa gió rét thật, em ngồi trông tiệm nhớ mặc thêm áo kẻo ốm giống anh."
  - **Giao sai món lễ:**
    - `n4_c1_fail` — **Anh Quân:** "Ơ cái này đâu phải tiền vàng nhang đèn đâu em? Thôi khuya quá rồi, để mai anh chạy ra chợ xã mua vậy..."
  - **Từ chối / Tiễn khách (Sai):**
    - `n4_c1_ref` — **Anh Quân:** "Ủa không bán cho anh à? Nhìn anh ướt lướt thướt quá nên em sợ đấy hả?"
  - **Trấn yểm (Sai):**
    - `n4_c1_exo_01` — **Anh Quân:** "Á! Em bị làm sao thế, đốt bùa dí vào mặt người sống giữa đêm mưa à?!"
    - `n4_c1_exo_02` — *(Lời dẫn chuyện)*: *Anh Quân hốt hoảng chạy vụt ra xe phóng đi; lá bùa phạm người dương dội ngược khói lạnh khiến tôi choáng váng.*

- **Quyết định đúng:** `ServeOffering` (`tien_vang`) | **Thưởng:** `15` HH (+`5` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 2 (`n4_02`) — NGƯỜI PHỤ NỮ BẾ GÓI VẢI
- **File SO đề xuất:** `N4_02_NguoiBeGoiVai.asset` | **Loại khách:** `EvilSpirit` (Ác linh ngụy trang người mẹ bế con)
- **Ngoại hình (`appearanceNote`):** Người phụ nữ mặc áo dài sẫm gọn gàng phần vai, ôm khư khư một bọc vải hoa trước ngực như đang ru con ngủ, giọng nói dịu nhẹ nhưng đều đều không hề ngắt hơi.
- **Vật phẩm trên quầy:** **Chiếc vòng bạc trẻ con xỉn đen** — Vòng bạc nhỏ đã đen kịt lạnh buốt; ngay dưới mép bọc vải cô ta ôm còn rỉ từng giọt nước sẫm xuống mặt gỗ.
- **Suy luận không cần bùa:** Không nhắc tới góc bàn! Sơ hở nằm ở bọc vải ôm trước ngực rỉ nước sẫm lạnh buốt không có tiếng thở trẻ con, vòng bạc đen xỉn dính bùn lạnh và lời gạ mở chốt cửa bước vào bên trong sưởi đèn!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n4_02_clue` | `isOnCounterItem`: `false` (bên trong bọc vải ôm trước ngực)
  - `clueTitle`: **Bọc vải giấu bó rong đen & khúc gỗ mục**
  - `clueDescription`: Dưới ánh Kính Chiếu, trong tấm vải hoa hoàn toàn không có đứa bé nào — chỉ là một khúc gỗ ván mục quấn đầy rong sông đen kịt đang rỉ nước tanh!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Giả mẹ bế con mua Quần Áo Giấy, nhưng bọc vải rỉ nước lạnh không chút động tĩnh và cứ xin mở cửa bước vào trong tiệm.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Bọc vải giấu bó rong đen & khúc gỗ mục*, chân dung chuyển sang nguyên hình rợn người. |
| **Soi Bóng** | `DistortedOrNone` — "Trên vách hiện ra bóng người phụ nữ cổ ngoẹo hẳn sang một bên, còn bọc vải trước ngực lại rủ xuống thành hàng chục sợi rong đen!" |
| **Ép Khai** | Cất tiếng cười khàn vỡ giọng thú nhận chỉ muốn mượn hơi ấm trong tiệm và kéo người sống xuống bến (`useRevealedPortrait = true`). |
| **Tro Gạo** | `troGaoExposesCustomer = true`, `troGaoScaresCustomer = false` — Bọc vải vừa trúng hạt gạo đã xèo khói đen rơi toạch xuống lộ khúc gỗ mục (`useRevealedPortrait = true`). |
| **Hộ Thân** | Dán dưới quầy; chặn `-1 Dương Khí` nếu lỡ giao lễ. |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n4_c2_01` — **Người Phụ Nữ Bế Gói Vải:** "Cậu chủ ơi... mưa đêm 14 lạnh quá, con tôi run mãi không ngủ được. Cậu bán giúp tôi bộ <b><color=#E8C56E>Quần Áo Giấy</color></b> thật ấm nhé."
  - `n4_c2_02` — **Người Phụ Nữ Bế Gói Vải:** "Ngoài hiên gió tạt mạnh quá... cậu mở chốt cửa cho mẹ con tôi bước vào bên trong đứng cạnh đèn dầu sưởi ấm một lát được không?"
- **Ép Khai (`epKhaiDialogues`):**
  - `n4_c2_ep` — **Người Phụ Nữ Bế Gói Vải:** "Hí... khè...! Hương gì bỏng rát cả mắt ta thế này! Làm gì có đứa bé nào... ta chỉ muốn bước qua bậc cửa để hút hơi ấm nhà ngươi thôi!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n4_c2_tg` — **Người Phụ Nữ Bế Gói Vải:** "Áaa!! Tro gạo cháy rách cả khăn bọc của ta rồi! Thằng ranh con độc ác!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — ác linh không được giao lễ).*
  - **Giao sai món lễ:**
    - `n4_c2_fail_01` — **Người Phụ Nữ Bế Gói Vải:** "Khà khà... đưa tay ra đây, bế giúp 'con' ta một chút nào..."
    - `n4_c2_fail_02` — *(Lời dẫn chuyện)*: *Bó rong đen trong bọc vải bung ra quấn lạnh buốt lấy cổ tay tôi, rút mạnh một luồng Dương Khí.*
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n4_c2_ref_01` — **Người Phụ Nữ Bế Gói Vải:** "Hừ... không cho vào thì thôi. Đêm áp Rằm rồi, còn nhiều kẻ đứng ngoài ngõ chờ cửa tiệm ngươi lắm..."
    - `n4_c2_ref_02` — *(Lời dẫn chuyện)*: *Bóng người ôm bọc vải lùi khuất vào màn mưa mù, để lại vệt nước đen tanh trên thềm gỗ.*
  - **Trấn yểm (ĐÚNG):**
    - `n4_c2_exo_01` — **Người Phụ Nữ Bế Gói Vải:** "Áaa!! Lửa bùa thiêu rụi cả bọc rong của ta rồi!"
    - `n4_c2_exo_02` — *(Lời dẫn chuyện)*: *Ánh lửa đỏ son bùng lên đốt tan tấm vải hoa; tiếng rít ghê rợn tan biến giữa tiếng sấm xa.*

- **Quyết định đúng:** `Exorcise` hoặc `Refuse` | **Thưởng:** `25` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 3 (`n4_03`) — ÔNG HAI PHÁN *(Thầy bói chợ huyện — Bẫy dụ đốt Bùa Ép Khai!)*
- **File SO đề xuất:** `N4_03_OngHaiPhan.asset` | **Loại khách:** `GuiltyLiar` (Người sống nói dối trục lợi)
- **Ngoại hình (`appearanceNote`):** Ông lão béo lùn mặc áo dài gấm sờn, đeo kính lão trễ xuống mũi, tay phe phẩy quạt giấy, nói năng hoa mỹ kiểu thầy bà nhưng mắt liên tục định giá từng chồng vàng mã trong tiệm.
- **Vật phẩm trên quầy:** **Tờ tiền cũ & chiếc la bàn nhựa** — Tiền khô ráo ấm hơi người, chiếc la bàn nhựa rẻ tiền kim còn kẹt cứng.
- **Suy luận không cần bùa (GIẢI ĐƯỢC KHÔNG CẦN ĐỐT `Ép Khai`!):**
  1. **Sai luật Sổ Hóa Vàng:** Tự xưng thầy phong thủy nhưng đòi mua `Quần Áo Giấy` để *"cúng giải hạn đi đường xa"* (sai công dụng — giải hạn đường xa là `Ngựa & Hình Nhân Giấy`).
  2. **Mưu đồ trục lợi:** Hù dọa khí tiệm xấu để gạ mua thanh lý rẻ toàn bộ hàng tồn mang ra chợ Rằm bán chặt chém.
  3. **Quan trọng:** Là **người sống** -> **CHỈ `Refuse`**, CẤM `Exorcise`, rắc `TroGao` bị phạt `-10 HH`.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n4_03_clue` | `isOnCounterItem`: `true` (cuốn sổ nhỏ kẹp dưới tờ tiền đặt trên quầy)
  - `clueTitle`: **Sổ ghi giá chặt chém cúng Rằm**
  - `clueDescription`: Trang sổ chằng chịt con số thu mua vàng mã giá rẻ mạt từ các tiệm nhỏ rồi bán lại gấp năm lần dịp Rằm tháng Bảy — đúng tay thầy bói rởm lừa đảo!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Tự xưng thầy phong thủy nhưng nói sai luật Sổ Hóa Vàng (Quần Áo Giấy để giải hạn đường xa), lại hù dọa gạ mua rẻ hàng tồn; là người sống nên chỉ Từ chối.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Sổ ghi giá chặt chém cúng Rằm* — vạch mặt ngay mà không tốn `Ép Khai`! |
| **Soi Bóng** | `Normal` — "Bóng ông lão cầm quạt đổ đậm và tròn trịa lên vách — đây là người sống, không phải ma!" |
| **Ép Khai** | Đỏ mặt thú nhận chẳng biết xem bói gì, chỉ tranh thủ ông cụ đi vắng sang hù thằng cháu non để gom hàng giá rẻ bán phiên Rằm (`useRevealedPortrait = true`). *(Dùng ở đây sẽ hao mất 1 lá `Ép Khai` quý giá của Đêm 4).* |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Giật nảy mình đập quạt rầm rầm chửi An hỗn láo. |
| **Hộ Thân** | Dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n4_c3_01` — **Ông Hai Phán:** "Chà chà, cậu cháu trông tiệm đấy à? Ta là thầy Hai Phán ở chợ huyện. Lấy gấp cho ta năm bộ <b><color=#E8C56E>Quần Áo Giấy</color></b> về cúng giải hạn đi đường xa cho khách quý."
  - `n4_c3_02` — **Ông Hai Phán:** "Mà ta bấm quẻ thấy tiệm cậu đêm nay phạm sát nặng lắm, không trụ nổi qua Rằm đâu! Thôi để ta mua thanh lý rẻ toàn bộ vàng mã trong này giúp cậu cho nhẹ nợ nhé!"
- **Ép Khai (`epKhaiDialogues`):**
  - `n4_c3_ep` — **Ông Hai Phán:** "Khụ... mùi hương gì mà tim tôi đập thình thịch thế này! Thôi tôi thú thật: tôi có biết bấm quẻ gì đâu, thấy ông cụ mất tích nên định sang hù cậu một trận để gom hết hàng rẻ về chợ Rằm bán ăn chênh lệch thôi!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n4_c3_tg` — **Ông Hai Phán:** "Á à! Mày dám vãi tro gạo lên áo gấm của thầy Hai Phán này à?! Người sống đàng hoàng mà mày dám làm càn thế hả?!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — kẻ lừa đảo không được bán lễ).*
  - **Giao sai món lễ:**
    - `n4_c3_fail_01` — **Ông Hai Phán:** "Ha ha, đúng là trẻ người non dạ! Cảm ơn cậu bán rẻ nhé, mai ra chợ huyện ta bán gấp năm lần!"
    - `n4_c3_fail_02` — *(Lời dẫn chuyện)*: *Ông Hai Phán ôm vội gói hàng cười hả hê bỏ đi; phạm luật tiệm làm lòng tôi nặng trĩu và hao hụt tinh thần.*
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n4_c3_ref` — **Ông Hai Phán:** "Hừ! Cứng đầu y hệt lão già nhà mày! Rồi xem đêm 14 này mày có giữ nổi cái tiệm này không!"
  - **Trấn yểm (Sai — phạm luật đánh người sống):**
    - `n4_c3_exo_01` — **Ông Hai Phán:** "Ối làng nước ơi! Thằng nhóc tiệm vàng mã đốt bùa đánh người sống này! Tao kiện mày ra xã!"
    - `n4_c3_exo_02` — *(Lời dẫn chuyện)*: *Lá bùa phạm luật người dương dội ngược khói lạnh táp thẳng vào mặt tôi, ngọn nến trên quầy sụt yếu đi rõ rệt.*

- **Quyết định đúng:** `Refuse` *(KHÔNG chấp nhận `Exorcise`)* | **Thưởng:** `25` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 4 (`n4_04`) — CHÚ BẢY *(Hàng xóm đầu ngõ — Đã tiết chế thoại)*
- **File SO đề xuất:** `N4_04_ChuBay.asset` | **Loại khách:** `RegularCustomer`
- **Ngoại hình (`appearanceNote`):** Mặc áo mưa rách vai, thở hơi gấp vì vừa chạy mưa từ đầu ngõ xuống, tay nắm chặt bó ngải cứu khô với mấy củ tỏi, giọng gấp gáp nhưng ấm áp quen thuộc.
- **Vật phẩm trên quầy:** **Nắm ngải cứu khô & bó tỏi** — Đồ dân gian trừ gió lạnh chú Bảy mang sang đặt cạnh cửa cho tôi; chú không hỏi mua vàng mã.
- **Suy luận không cần bùa:** Chú Bảy thật ghé nhanh gửi bó ngải cứu, **không hỏi mua món lễ nào** -> chọn `Từ chối / Tiễn khách` lịch sự.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n4_04_clue` | `isOnCounterItem`: `false` (trong túi áo ngực chú Bảy)
  - `clueTitle`: **Lọ dầu gió xanh & tờ lịch cũ**
  - `clueDescription`: Lọ dầu gió quen thuộc chú luôn bỏ túi mỗi khi trở trời đau khớp — hoàn toàn là người hàng xóm thật sự lo cho tôi giữa đêm giông.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Chú Bảy chỉ mang ngải cứu sang không mua hàng -> Từ chối / Tiễn khách; nhắc trời đêm 14 sắp đổ giông lớn y hệt năm xưa.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi thấy *Lọ dầu gió xanh & tờ lịch cũ* — khẳng định chú Bảy thật lo cho tôi giữa đêm mưa gió. |
| **Soi Bóng** | `Normal` — "Bóng chú Bảy đổ rõ nét, hơi run rẩy vì vừa chạy mưa." |
| **Ép Khai** | Chú sực nhớ tên người quen cũ trong xóm từng vướng nợ cờ bạc rồi biệt tích đúng sau đêm lật đò là **"Ba Hào"** (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Giật mình đánh rơi bó ngải cứu. |
| **Hộ Thân** | Dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n4_c4_01` — **Chú Bảy:** "An ơi, trời sắp đổ cơn giông lớn rồi. Chú hái vội nắm ngải cứu khô với mấy củ tỏi mang sang cháu để cạnh cửa cho đỡ gió độc."
  - `n4_c4_02` — **Chú Bảy:** "Mây đen ngoài sông vần vũ nặng nề quá, trông y hệt bầu trời đêm bão mười lăm năm trước... Thôi cháu cất bó ngải đi, mưa nặng hạt quá chú chạy về kẻo ướt hết."
- **Ép Khai (`epKhaiDialogues`):**
  - `n4_c4_ep` — **Chú Bảy:** "Ấy chết, khói hương gì sộc lên thế cháu?! Mà nhìn trời giông đêm nay chú lại sực nhớ hồi xưa có gã Ba Hào quen thân với bố mẹ cháu, vướng nợ cờ bạc rồi tự dưng biệt tích đúng sau đêm lật đò ấy."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n4_c4_tg` — **Chú Bảy:** "Úi giời thằng An! Đêm 14 căng thẳng quá mày cuống tay rắc tro gạo lên cả chú Bảy rồi à?!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — chú Bảy không mua hàng).*
  - **Giao sai món lễ:**
    - `n4_c4_fail` — **Chú Bảy:** "Ơ chú mang ngải cứu sang gửi cháu chứ có mua vàng mã đâu? Cháu cất đi, đêm nay gió mưa lớn quá rồi..."
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n4_c4_ref` — **Chú Bảy:** "Ừ, chú chạy về đây. Gió rít mạnh lắm, cháu nhớ cài chốt cửa cẩn thận nhé!"
  - **Trấn yểm (Sai):**
    - `n4_c4_exo_01` — **Chú Bảy:** "Trời đất ơi An! Chú Bảy đây mà mày cũng đốt bùa trấn à?!"
    - `n4_c4_exo_02` — *(Lời dẫn chuyện)*: *Chú Bảy hốt hoảng chạy vội khỏi hiên; bùa trấn phạm người dương dội ngược khói lạnh làm tôi hoa mắt.*

- **Quyết định đúng:** `Refuse` | **Thưởng:** `15` HH (+`5` không bùa) | **Phạt sai:** `-1` Dương Khí.
- **Mở khóa Sổ Hóa Vàng:** `Ledger_11_LoiCanhBaoDemApRam.asset` (`journal_n4_culprit_approaching`).

---

### KHÁCH 5 (`n4_05`) — BÀ SÁU BẾN MỚI *(Bán nước bến đò mới)*
- **File SO đề xuất:** `N4_05_BaSauBenMoi.asset` | **Loại khách:** `LivingNormal` (Red Herring nghề bến đò & áo mưa ướt)
- **Ngoại hình (`appearanceNote`):** Bà lão trạc sáu mươi khoác áo mưa nilon mỏng ướt mưa, tay xách giỏ đựng trầu cau, gương mặt hồng hào nhanh nhẹn dù trời khuya gió lớn.
- **Vật phẩm trên quầy:** **Tiền lẻ bọc túi nilon khô & quả cau tươi** — Tiền khô ráo ấm hơi tay, quả cau xanh tươi còn cuống non thơm mát.
- **Suy luận không cần bùa:** Làm nghề ở **Bến Mới** (khác Bến Cũ), có quả cau tươi đầy sinh khí, tiền khô ấm, mua `Đèn Hoa Đăng & Thẻ Đò` thả đầu bến sáng Rằm -> người sống!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n4_05_clue` | `isOnCounterItem`: `false` (treo bên hông túi áo)
  - `clueTitle`: **Chùm chìa khóa quán nước móc nhựa đỏ**
  - `clueDescription`: Chùm chìa khóa inox sáng bóng gắn chiếc móc nhựa đỏ ghi *"Quán nước Bến Mới"* — hoàn toàn là người sống.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Bà bán nước ở Bến Mới, đặt tiền khô với quả cau tươi, xin mua Đèn Hoa Đăng & Thẻ Đò thả bến sáng Rằm.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Chùm chìa khóa quán nước móc nhựa đỏ* — xác nhận 100% người sống. |
| **Soi Bóng** | `Normal` — "Bóng bà lão khoác áo mưa đổ rõ nét lên vách tiệm." |
| **Ép Khai** | Khẽ cười kể hồi tối có mấy anh lái đò bảo khúc Bến Cũ dưới này sương lên xanh rờn nên bà hơi run, mua thêm đèn thả cho yên tâm (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Hoảng vía đánh rơi quả cau tươi, lắp bắp trách An. |
| **Hộ Thân** | Dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n4_c5_01` — **Bà Sáu:** "Cháu ơi, bán giúp bác mấy bộ <b><color=#E8C56E>Đèn Hoa Đăng & Thẻ Đò</color></b> nhé. Bác mở quán nước trên Bến Mới, tiện đường đi chợ đêm về tạt vào."
  - `n4_c5_02` — **Bà Sáu:** "Mai Rằm tháng Bảy rồi, sớm ra bác thả mấy ngọn đèn đầu bến mới cầu khách qua sông ai cũng thượng lộ bình an."
- **Ép Khai (`epKhaiDialogues`):**
  - `n4_c5_ep` — **Bà Sáu:** "Ôi khói gì cay mắt thế cháu... Thật ra lúc chập tối mấy anh lái đò bảo khúc Bến Cũ dưới này sương lên xanh rờn kỳ lắm, bác nghe cũng rờn rợn nên mới mua thêm mấy bộ đèn thả cho vững bụng thôi."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n4_c5_tg` — **Bà Sáu:** "Ối giời ơi! Bác từ Bến Mới lội mưa xuống mua hàng mà cháu rắc tro gạo làm rơi cả cau của bác thế này!"
- **Các nhánh Kết quả:**
  - **Giao đúng (`hoa_dang_the_do`):**
    - `n4_c5_ok` — **Bà Sáu:** "Bác cảm ơn cháu nhé. Trời sắp đổ cơn giông lớn rồi đấy, cháu khép bớt cánh cửa kẻo gió tạt tắt đèn."
  - **Giao sai món lễ:**
    - `n4_c5_fail` — **Bà Sáu:** "Ơ cháu lấy nhầm rồi, bác mua đèn hoa đăng với thẻ đò cơ mà... Thôi mưa lớn quá, để mai bác kiếm chỗ khác vậy."
  - **Từ chối / Tiễn khách (Sai):**
    - `n4_c5_ref` — **Bà Sáu:** "Cháu không bán cho bác à? Thấy bác nhắc chuyện bến đò nên cháu tưởng ma sông chắc?"
  - **Trấn yểm (Sai):**
    - `n4_c5_exo_01` — **Bà Sáu:** "Á! Lạy trời lạy Phật, cháu đốt bùa ném vào người sống thế này thì bác đứt hơi mất!"
    - `n4_c5_exo_02` — *(Lời dẫn chuyện)*: *Bà Sáu hốt hoảng ôm giỏ chạy vội ra đường lớn; lá bùa dùng sai người dương bùng ngược hơi lạnh làm tôi lảo đảo.*

- **Quyết định đúng:** `ServeOffering` (`hoa_dang_the_do`) | **Thưởng:** `20` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 6 (`n4_06`) — GÃ THƯƠNG LÁI ÁO ĐEN
- **File SO đề xuất:** `N4_06_GaThuongLai.asset` | **Loại khách:** `EvilSpirit` (Ác linh ngụy trang tinh vi cấp cao)
- **Ngoại hình (`appearanceNote`):** Dáng vẻ chững chạc như một thương lái buôn thuyền mặc áo khoác đen cài kín cổ, đứng lùi nửa bước ngoài hiên, nói năng điềm tĩnh lịch sự nhưng đôi mắt đen kịt hầu như không chớp.
- **Vật phẩm trên quầy:** **Đồng bạc hoa xòe cũ xỉn đen** — Đồng bạc cổ lạnh buốt làm đọng lớp sương trắng mờ trên mặt bàn gỗ, kẽ khắc bám vụn cát đen.
- **Suy luận không cần bùa (độ khó Đêm 4):** Không nhắc góc bàn và khớp hoàn toàn món lễ `Ngựa & Hình Nhân Giấy`! Sơ hở nằm ở đồng bạc cổ lạnh đóng sương trên bàn và câu lỡ lời rợn người: *"tôi xuôi thuyền qua khúc Bến Cũ này mười lăm năm rồi mà mãi chẳng cập được bến"*.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n4_06_clue` | `isOnCounterItem`: `false` (sau cổ áo khoác đen cài kín)
  - `clueTitle`: **Vết dây thừng siết tím đen & bùn sông**
  - `clueDescription`: Dưới cổ áo cài kín là vết hằn dây thừng tím đen sâu hoắm còn nhét đầy bùn sông đặc — một ác linh chết đuối ngụy trang cực khéo!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Giả thương lái mua Ngựa & Hình Nhân Giấy, đặt đồng bạc lạnh đóng sương và lỡ lời *"mười lăm năm chưa cập được bến"*.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Vết dây thừng siết tím đen & bùn sông*, chân dung lập tức lộ nguyên hình. |
| **Soi Bóng** | `DistortedOrNone` — "Trên vách gỗ KHÔNG hề có bóng người đứng thẳng — chỉ hiện một cái bóng treo lủng lẳng quấn đầy dây thừng đen!" |
| **Ép Khai** | Vỡ giọng khàn đặc thú nhận muốn kéo thêm người xuống thuyền cùng mình đêm áp Rằm (`useRevealedPortrait = true`). *(Gợi ý: nên dùng `TroGao` để tiết kiệm `EpKhai`!)* |
| **Tro Gạo** | `troGaoExposesCustomer = true`, `troGaoScaresCustomer = false` — Cổ áo đen bốc khói xám khét lẹt, hắn gầm lên lùi lại lộ vết dây siết trên cổ (`useRevealedPortrait = true`). |
| **Hộ Thân** | Dán dưới quầy; chặn `-1 Dương Khí` nếu lỡ giao lễ. |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n4_c6_01` — **Gã Thương Lái Áo Đen:** "Chào cậu chủ tiệm. Tôi là thương lái đi thuyền đêm, ghé xin mua một bộ <b><color=#E8C56E>Ngựa & Hình Nhân Giấy</color></b> cúng cầu bình an đường xa."
  - `n4_c6_02` — **Gã Thương Lái Áo Đen:** "Lạ thật... tôi xuôi thuyền qua khúc Bến Cũ này mười lăm năm rồi mà mãi chẳng cập được bến. Cậu gói nhanh cho tôi kịp con nước đêm nay nhé."
- **Ép Khai (`epKhaiDialogues`):**
  - `n4_c6_ep` — **Gã Thương Lái Áo Đen:** "Khè... hương dẫn hồn rát buốt cổ họng ta rồi! Thuyền bè nào ở đáy sông tối om?! Đêm áp Rằm nước xoáy dữ quá, ta ngoi lên đòi một mạng người xuống đi cùng cho đỡ lạnh!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n4_c6_tg` — **Gã Thương Lái Áo Đen:** "Gừ... áaa! Tro gạo cháy bỏng cả vết dây trên cổ ta rồi! Thằng nhóc ranh con!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — ác linh không được giao lễ).*
  - **Giao sai món lễ:**
    - `n4_c6_fail_01` — **Gã Thương Lái Áo Đen:** "Khà khà... nhận đồng bạc đáy sông của ta rồi thì xuống thuyền đi chung nhé!"
    - `n4_c6_fail_02` — *(Lời dẫn chuyện)*: *Luồng hơi lạnh đóng băng từ tay áo đen quật thẳng qua quầy khiến ngọn nến Dương Khí chao đảo dữ dội.*
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n4_c6_ref_01` — **Gã Thương Lái Áo Đen:** "Hừ... tinh mắt đấy. Cứ giữ chặt cái tiệm này đi, đêm áp Rằm gió sông còn thổi mạnh nữa..."
    - `n4_c6_ref_02` — *(Lời dẫn chuyện)*: *Bóng áo đen lùi tan vào màn sương sông; đồng bạc trên bàn biến thành một mảnh vỏ hến mục ướt bùn.*
  - **Trấn yểm (ĐÚNG):**
    - `n4_c6_exo_01` — **Gã Thương Lái Áo Đen:** "Áaa!! Khói bùa thiêu đứt cả dây thừng của ta rồi! Hẹn gặp ngươi dưới sông vào đêm Rằm!"
    - `n4_c6_exo_02` — *(Lời dẫn chuyện)*: *Tia lửa đỏ son bùng lên đẩy bật gã thương lái ra khỏi hiên; tiếng gào khàn đặc tắt lịm giữa tiếng sấm rền.*

- **Quyết định đúng:** `Exorcise` hoặc `Refuse` | **Thưởng:** `30` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 7 (`n4_07`) — CỤ BÀ LẠC CHÁU *(Vong thiện duy nhất Đ4 — Linh hồn duy nhất Đ4 nhắc góc bàn)*
- **File SO đề xuất:** `N4_07_CuBaLacChau.asset` | **Loại khách:** `BenevolentSpirit` (Vong linh thiện — Cầu nối cảm xúc sang Đêm 5)
- **Ngoại hình (`appearanceNote`):** Cụ bà tóc bạc trắng búi gọn, mặc áo cánh nâu sờn nhưng phẳng phiu sạch sẽ, gương mặt hiền từ ướt lệ, dáng đứng nhẹ bẫng không chạm tiếng lên bậc gỗ.
- **Vật phẩm trên quầy:** **Chiếc trâm cài bằng xương cũ** — Mát lạnh như sương khuya nhưng sạch bóng, thoang thoảng mùi nước bồ kết xưa.
- **Suy luận không cần bùa:** Dấu hiệu vong linh thiện thanh sạch, giọng hiền hậu nhất quán, xin `Quần Áo Giấy`. Là **linh hồn duy nhất Đêm 4** cảm nhận thoáng hơi vía sâu buồn từ góc bàn (chỉ nói sau khi giao đúng lễ, không biết Chiếc Đò là gì).
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n4_07_clue` | `isOnCounterItem`: `true` (chiếc trâm cài bằng xương đặt trên quầy)
  - `clueTitle`: **Trâm xương sạch thoảng hương bồ kết**
  - `clueDescription`: Chiếc trâm cũ đã theo cụ nhiều chục năm, tỏa khí thanh tịnh — một vong linh hiền hậu qua đường, hoàn toàn vô hại.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Vong thiện hiền lành đặt trâm xương sạch sẽ, xin Quần Áo Giấy; kể dưới Bến Cũ đêm nay đầy tiếng cha mẹ khóc gọi con trẻ.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi thấy *Trâm xương sạch thoảng hương bồ kết* — khẳng định vong linh thiện thanh sạch. |
| **Soi Bóng** | `FaintSpirit` — "Bóng cụ bà nhỏ nhắn mờ nhạt dịu dàng như làn khói hương trên vách — Vong linh thiện." |
| **Ép Khai** | Khẽ lau nước mắt kể mình mất vì già yếu ở xóm trên, đêm nay đi ngang Bến Cũ nghe tiếng người cha người mẹ khóc gọi con mà đứt ruột (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Rụt tay lại đầy tủi thân và sợ hãi. |
| **Hộ Thân** | Dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n4_c7_01` — **Cụ Bà Lạc Cháu:** "Cháu ơi... đêm áp Rằm gió sông buốt quá, tấm áo cũ của bà mỏng lắm rồi. Cháu thương tình hóa giúp bà một bộ <b><color=#E8C56E>Quần Áo Giấy</color></b> được không?"
  - `n4_c7_02` — **Cụ Bà Lạc Cháu:** "Nãy đi ngang bờ Bến Cũ, bà nghe dưới sương toàn tiếng khóc thương tâm — cả giọng đàn ông lẫn đàn bà gọi tên một đứa trẻ... Họ không dữ đâu cháu, chỉ tủi hờn vì chưa siêu thoát được thôi."
- **Ép Khai (`epKhaiDialogues`):**
  - `n4_c7_ep` — **Cụ Bà Lạc Cháu:** "Hương ấm quá cháu ạ... Bà mất vì tuổi già ở xóm trên, chẳng phải người dưới bến đâu. Nhưng nghe tiếng cha mẹ dưới sông gọi con giữa đêm mưa bão thế kia, lòng người già như bà cứ quặn thắt lại..."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n4_c7_tg` — **Cụ Bà Lạc Cháu:** "Ôi chao... bà già rồi có hại được ai đâu, sao cháu lại vãi tro gạo xua đuổi bà thế..."
- **Các nhánh Kết quả:**
  - **Giao đúng (`quan_ao_giay`):**
    - `n4_c7_ok` — **Cụ Bà Lạc Cháu:** "Ấm áp quá, đa tạ cháu nhỏ. Trong góc bàn kia tỏa hơi vía sâu mà buồn lắm... Giá mà đêm mai Rằm tháng Bảy có ai đưa được những linh hồn tội nghiệp ngoài bến kia về chốn bình yên..."
  - **Giao sai món lễ:**
    - `n4_c7_fail` — **Cụ Bà Lạc Cháu:** "Món này không khoác lên che gió được cháu ơi... Thôi bà đành đi tiếp vậy, cảm ơn cháu nhé."
  - **Từ chối / Tiễn khách (Sai):**
    - `n4_c7_ref` — **Cụ Bà Lạc Cháu:** "Cháu không hóa áo cho bà sao... Đành vậy, đêm 14 mưa gió thế này cháu sợ cũng phải thôi..."
  - **Trấn yểm (Sai):**
    - `n4_c7_exo_01` — **Cụ Bà Lạc Cháu:** "Á... đau quá cháu ơi! Bà chỉ xin manh áo mỏng thôi mà sao cháu nỡ đốt bùa đánh bà..."
    - `n4_c7_exo_02` — *(Lời dẫn chuyện)*: *Bóng cụ bà tan biến trong tiếng nấc khe khẽ; làm tổn thương vong thiện khiến ngọn nến trên quầy lập tức yếu đi.*

- **Quyết định đúng:** `ServeOffering` (`quan_ao_giay`) | **Thưởng:** `25` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 8 (`n4_08`) — CHỊ HOA *(Khách vãng lai — Nói tránh vì kiêng đêm áp Rằm)*
- **File SO đề xuất:** `N4_08_ChiHoa.asset` | **Loại khách:** `LivingNormal` (Red Herring hớt hải trong mưa)
- **Ngoại hình (`appearanceNote`):** Phụ nữ tầm ba mươi tuổi, tóc xõa ướt mưa vì chạy vội từ đường lớn vào, hơi thở dồn dập nóng ấm, ánh mắt vội vã nhìn màn hình điện thoại.
- **Vật phẩm trên quầy:** **Xấp tiền mới ấm & chiếc điện thoại màn hình sáng** — Ánh sáng màn hình hắt lên tay ấm áp, tiền giấy khô ráo thơm mùi giấy mới.
- **Suy luận không cần bùa:** Tuy hơi hớt hải nói tránh là mua *"cầu bình an cuối tháng"*, nhưng có điện thoại đang sáng, tiền ấm và nhu cầu cầu bình an đi đường xa khớp hoàn toàn `Ngựa & Hình Nhân Giấy`.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n4_08_clue` | `isOnCounterItem`: `true` (màn hình điện thoại đặt trên quầy)
  - `clueTitle`: **Tin nhắn chồng dặn mua lễ đi làm xa**
  - `clueDescription`: Trên màn hình hiện tin nhắn mới gửi năm phút trước: *"Em nhớ mua bộ ngựa hình nhân cúng bình an nhé, sáng 16 anh lên xe đi công trình xa rồi."* — 100% người sống!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Người sống chạy mưa có điện thoại sáng và tiền ấm, xin Ngựa & Hình Nhân Giấy cầu bình an đi đường xa cho chồng.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi rõ *Tin nhắn chồng dặn mua lễ đi làm xa* trên điện thoại — khẳng định ngay 100% người sống. |
| **Soi Bóng** | `Normal` — "Bóng người phụ nữ đứng thở gấp đổ rõ nét lên vách tiệm." |
| **Ép Khai** | Ngại ngùng thú nhận chồng sắp đi công trình tận miền ngược ngay sau Rằm, sợ nhắc chữ "tháng Cô Hồn" xui xẻo nên mới nói tránh là "cuối tháng" (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Giật mình chộp vội điện thoại, hét nhỏ trách An. |
| **Hộ Thân** | Dán dưới quầy; chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n4_c8_01` — **Chị Hoa:** "Hú hồn, tưởng tiệm đóng cửa rồi! Em ơi gói gấp cho chị bộ <b><color=#E8C56E>Ngựa & Hình Nhân Giấy</color></b> nhé."
  - `n4_c8_02` — **Chị Hoa:** "Nhà chị có người sắp đi làm xa tận trên tỉnh, chị mua cúng cầu bình an... ừm, cầu bình an cuối tháng thôi. Em gói nhanh kẻo mưa tạt!"
- **Ép Khai (`epKhaiDialogues`):**
  - `n4_c8_ep` — **Chị Hoa:** "Ủa khói nhang gì lạ thế em... Thật ra chồng chị sáng 16 lên xe đi công trình xa, chị kiêng nhắc chữ Rằm tháng Cô Hồn lúc khuya nên mới nói tránh sang cuối tháng thôi!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n4_c8_tg` — **Chị Hoa:** "Á! Em làm gì mà vãi tro gạo lên cả điện thoại của chị thế này?! Chị có phải ma đâu!"
- **Các nhánh Kết quả:**
  - **Giao đúng (`ngua_nha_giay`):**
    - `n4_c8_ok` — **Chị Hoa:** "Chị cảm ơn em nhiều nhé! Mưa tạt rát mặt quá, em nhớ khép bớt cánh cửa kẻo lạnh đấy."
  - **Giao sai món lễ:**
    - `n4_c8_fail` — **Chị Hoa:** "Ơ cái này đâu phải ngựa hình nhân đâu em? Thôi trễ quá rồi, để mai chị ra chợ sớm mua vậy..."
  - **Từ chối / Tiễn khách (Sai):**
    - `n4_c8_ref` — **Chị Hoa:** "Em không bán à? Chị lội mưa cả đoạn dài tới đây mà..."
  - **Trấn yểm (Sai):**
    - `n4_c8_exo_01` — **Chị Hoa:** "Á! Đồ điên, sao em lại đốt bùa ném vào người chị thế?! Hết cả hồn!"
    - `n4_c8_exo_02` — *(Lời dẫn chuyện)*: *Chị Hoa ôm túi chạy vội ra đường lớn; lá bùa dùng sai lên người sống dội ngược hơi lạnh làm ngực tôi đau nhói.*

- **Quyết định đúng:** `ServeOffering` (`ngua_nha_giay`) | **Thưởng:** `20` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 9 (`n4_09`) — KẺ KÉO LƯỚI ĐÊM *(Áp lực ngay trước Thủ phạm!)*
- **File SO đề xuất:** `N4_09_KeKeoLuoiDem.asset` | **Loại khách:** `EvilSpirit` (Ác linh mạnh trước #10)
- **Ngoại hình (`appearanceNote`):** Bóng người cao lớn quấn tấm lưới đánh cá rách mục ướt sũng quanh vai, nước bùn đen chảy thành vũng dưới chân; gió lạnh thốc vào làm ngọn đèn dầu chao đảo suýt tắt.
- **Vật phẩm trên quầy:** **Chiếc phao gỗ mục nát** — Miếng gỗ bần trương phồng phủ kín rêu đen nhầy nhụa, bốc mùi bùn sông thối nồng nặc.
- **Suy luận không cần bùa:** Dấu hiệu ác linh rõ rệt (lưới rách dính rong thối, phao gỗ mục, nước bùn chảy vũng), không nhắc góc bàn; xử lý bằng quan sát thuần túy hoặc `Tro Gạo` để giữ `Bùa Ép Khai` cho Khách #10!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n4_09_clue` | `isOnCounterItem`: `false` (cổ tay quấn lưới)
  - `clueTitle`: **Mắt lưới siết cổ tay trương trắng bệch**
  - `clueDescription`: Dây lưới mục ăn sâu vào lớp thịt trắng bệch sưng phồng đầy bùn đen — một ác linh hung dữ dâng lên từ đáy sông đêm áp Rằm!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Ác linh kéo lưới rõ rệt, phao gỗ mục rỉ bùn thối, đe dọa quăng lưới qua bậc cửa.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Mắt lưới siết cổ tay trương trắng bệch*, chân dung chuyển nguyên hình hung tợn. |
| **Soi Bóng** | `DistortedOrNone` — "Trên vách gỗ hiện ra một tấm lưới đen khổng lồ giăng kín khung cửa, không hề có hình bóng mặt người!" |
| **Ép Khai** | Gầm lên thú nhận chỉ muốn quăng lưới kéo tôi xuống bến giữa cơn giông áp Rằm (`useRevealedPortrait = true`). |
| **Tro Gạo** | `troGaoExposesCustomer = true`, `troGaoScaresCustomer = false` — Tấm lưới mục bốc khói khét lẹt, hắn gào lên giật lùi lộ khuôn mặt bùn đen (`useRevealedPortrait = true`). |
| **Hộ Thân** | Dán dưới quầy; chặn `-1 Dương Khí` nếu lỡ giao lễ. |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n4_c9_01` — **Kẻ Kéo Lưới Đêm:** "Khò... khè... đưa ta một bộ <b><color=#E8C56E>Đèn Hoa Đăng & Thẻ Đò</color></b>! Đêm 14 nước dâng ngập bờ rồi, tối quá kéo không thấy lối..."
  - `n4_c9_02` — **Kẻ Kéo Lưới Đêm:** "Mưa lớn thế này cá dưới sông trốn sạch rồi... đưa đèn mau ra đây, đừng bắt ta phải quăng lưới qua bậc gỗ này!"
- **Ép Khai (`epKhaiDialogues`):**
  - `n4_c9_ep` — **Kẻ Kéo Lưới Đêm:** "Gừ... hương dẫn hồn thiêu rát cả mắt ta rồi! Ta cần gì đèn hoa đăng... đêm áp Rằm nước xoáy dữ lắm, ta chỉ muốn quăng lưới kéo mày xuống bến nằm thay ta thôi!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n4_c9_tg` — **Kẻ Kéo Lưới Đêm:** "Áaa!! Tro gạo đốt cháy lưới của ta rồi! Thằng ranh con dám chặn đường ta!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — ác linh không được giao lễ).*
  - **Giao sai món lễ:**
    - `n4_c9_fail_01` — **Kẻ Kéo Lưới Đêm:** "Khà khà... thò tay ra rồi nhé, vào lưới của ta nào!"
    - `n4_c9_fail_02` — *(Lời dẫn chuyện)*: *Mép lưới ướt nặng trĩu bùn đen quất mạnh qua quầy, hơi lạnh đáy sông rút đi một phần Dương Khí của tôi.*
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n4_c9_ref_01` — **Kẻ Kéo Lưới Đêm:** "Hừ... giữ cửa chặt gớm. Đêm áp Rằm còn dài lắm, để xem ngươi trụ nổi tới sáng không..."
    - `n4_c9_ref_02` — *(Lời dẫn chuyện)*: *Tấm lưới rách kéo lê nặng nề rồi chìm khuất vào màn mưa ngoài ngõ.*
  - **Trấn yểm (ĐÚNG):**
    - `n4_c9_exo_01` — **Kẻ Kéo Lưới Đêm:** "Áaa!! Lửa bùa thiêu rụi tấm lưới của ta rồi! Mùa Rằm này mày đừng hòng yên thân!"
    - `n4_c9_exo_02` — *(Lời dẫn chuyện)*: *Ánh lửa đỏ son bùng lên quét sạch màn sương tanh ngoài hiên, trả lại khoảng lặng nặng nề giữa tiếng mưa rơi.*

- **Quyết định đúng:** `Exorcise` hoặc `Refuse` | **Thưởng:** `30` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 10 (`n4_10`) — ÔNG BA HÀO *(KẺ THỦ PHẠM 15 NĂM TRƯỚC — `isNight4Culprit = true`)*
- **File SO đề xuất:** `N4_10_OngBaHao.asset` | **Loại khách:** `GuiltyLiar` (`isNight4Culprit = true` — **NGƯỜI SỐNG HOÀN TOÀN!**)
- **Ngoại hình (`appearanceNote`):** Người đàn ông trạc năm mươi mặc áo khoác tối màu chỉnh tề, gương mặt trầm tĩnh lịch thiệp đầy vẻ đồng cảm giả tạo — cổ tay phải quấn chặt băng vải trắng, ánh mắt sắc lạnh hướng thẳng về góc bàn đặt Chiếc Đò Giấy Không Người.
- **Vật phẩm trên quầy:** **Tờ sơ đồ nghi lễ giả ("Lễ Dẫn Hồn Tìm Ông Nội") & bọc vải vật dẫn** — Tờ giấy vẽ vội các ký hiệu âm dương bị hắn cố ý sửa tiêu đề thành *"Lễ Tìm Người Thân"*, đặt cạnh một bọc vải sẫm cộm nặng. Hơi ấm người sống hoàn toàn.
- **Động cơ phạm tội thật sự & Lời dối trá của Thủ phạm:**
  - **Sự thật 15 năm trước:** Ba Hào vốn là người quen cùng xóm với bố mẹ tôi, khi ấy đang ngập nợ cờ bạc. Biết đêm bão 14–15/7 bố mẹ tôi cùng mấy tiểu thương trong xóm mang tiền hàng sang sông cho kịp phiên chợ sớm Rằm tháng Bảy, hắn lợi dụng chỗ quen biết đi chung chuyến đò hòng trộm/cướp túi tiền. Lúc bị bố mẹ tôi bắt quả tang và nhận mặt ngay mũi đò sát cọc neo Bến Cũ, hắn sợ lộ tội nên rút dao cứa đứt phựt dây neo, xô bố mẹ tôi xuống dòng nước xoáy, cố tình để cả chuyến đò bị cuốn lật tạo hiện trường giả tai nạn bão rồi ôm tiền (lẫn chiếc mặt dây chuyền bạc của mẹ) bỏ biệt xứ suốt 15 năm!
  - **Lời bẻ cong sự thật đêm nay:** Tự nhận là chú Hào — người quen cũ từng đi chung chuyến đò với bố mẹ tôi; đổ trắng trợn rằng *"lão lái đò hoảng loạn cắt dây neo bỏ mặc mọi người"*, còn hắn đã liều mạng bám dây kéo bố mẹ tôi nên mới bị dây cứa rách cổ tay!
  - **Hỏi mượn "Chiếc Đò Giấy Không Người":** Hắn là người duy nhất ngoài hai ông cháu gọi thẳng tên Chiếc Đò Giấy Không Người trên góc bàn! Hắn thuyết phục tôi đưa chiếc đò để đêm nay hai chú cháu làm lễ *"kéo ông nội từ cõi âm về trước khi Rằm khép cửa"* — thực chất là Lễ Thế Mạng, dùng vật dẫn của nạn nhân năm xưa để đẩy toàn bộ sát khí và nghiệp quả sang đầu tôi gánh thay!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n4_10_clue` | `isOnCounterItem`: `true` (bên trong bọc vải cộm đặt trên quầy)
  - `clueTitle`: **Dao bấm gỉ khắc tên "Hào" & mặt dây chuyền bạc cũ**
  - `clueDescription`: Bên trong bọc vải cộm trên quầy giấu một con dao bấm đã gỉ khắc chữ "Hào", một chiếc mặt dây chuyền bạc cũ dính bùn khô khắc tên mẹ tôi, cùng tờ giấy chép nguệch ngoạc về "Lễ Thế Mạng"!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Tự nhận người quen cũ của bố mẹ, cổ tay phải quấn băng trắng, gọi thẳng tên Chiếc Đò Giấy Không Người, đổ tội cắt dây cho lái đò và hỏi mượn chiếc đò làm lễ tìm ông nội.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Dao bấm gỉ khắc tên "Hào" & mặt dây chuyền bạc cũ*, lộ biểu cảm lạnh lùng trong khoảnh khắc — nhưng hắn lập tức giấu tay chối phăng (`IsExposed` vẫn `false`). |
| **Soi Bóng** | `Normal` — "Bóng người đàn ông đổ đậm và sắc nét lên vách tiệm — đây là người sống bằng xương bằng thịt, không phải ma quỷ!" |
| **Ép Khai** | **CHÌA KHÓA VẠCH TRẦN (`IsExposed = true`, `HasEvidence = true`, `useRevealedPortrait = true`)!** Hương dẫn hồn làm hắn choáng váng tuôn sạch động cơ & tội ác 15 năm trước và âm mưu làm Lễ Thế Mạng đêm nay! Hắn cuống cuồng giật lùi làm rơi **bọc vật chứng (Con dao bấm gỉ khắc tên "Hào" + Mặt dây chuyền bạc của mẹ)** và **tờ giấy chép dở của ông nội** (`Ledger_12`). Hệ thống **ẨN HOÀN TOÀN** nút *Đồng ý làm lễ / Giao Chiếc Đò Không Người*! |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Tro gạo không có tác dụng vạch trần người sống; hắn chỉ lạnh lùng phủi áo cười khẩy. |
| **Hộ Thân** | Dán dưới quầy; chặn `-1 Dương Khí` nếu lỡ giao sai 4 món lễ thường hoặc lỡ bấm Trấn yểm lên người sống *(không chặn được lựa chọn tự nguyện Đồng ý làm lễ).* |
| **Tịnh Quán** | Chỉ dùng ở Chế tạo bùa giữa hai đêm, không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n4_c10_01` — **Ông Ba Hào:** "Chào cháu An, lớn quá rồi chú suýt không nhận ra. Chú là Ba Hào — ngày xưa thân với bố mẹ cháu lắm, cũng là người may mắn sống sót trên chuyến đò đêm bão mười lăm năm trước."
  - `n4_c10_02` — **Ông Ba Hào:** "Đêm ấy bão lớn quá, lão lái đò hoảng loạn cắt dây neo bỏ mặc cả đò. Chú cố nhoài người níu dây kéo bố mẹ cháu nên mới bị cứa rách cổ tay thế này... Chú biết ông cháu vẫn giữ <b><color=#E8C56E>Chiếc Đò Giấy Không Người</color></b> trên góc bàn."
  - `n4_c10_03` — **Ông Ba Hào:** "Còn một đêm nữa là Rằm tháng Bảy khép cửa âm dương rồi. Giao <b><color=#E8C56E>Chiếc Đò Giấy Không Người</color></b> cho chú làm lễ đêm nay, chú hứa sẽ dẫn ông nội cháu trở về nguyên vẹn."
- **Ép Khai (`epKhaiDialogues` — KÍCH HOẠT NHÁNH 1: VẠCH TRẦN THÀNH CÔNG):**
  - `n4_c10_ep_01` — **Ông Ba Hào:** "Khụ...! Thứ khói hương gì sộc thẳng lên óc tao thế này?! Bỏ ra... đầu tao không giữ nổi miệng nữa..."
  - `n4_c10_ep_02` — **Ông Ba Hào:** "Phải! Năm đó tao thua cờ bạc ngập đầu, biết bố mẹ mày ôm tiền hàng đi chuyến đò đêm cho kịp phiên chợ sớm Rằm tháng Bảy nên mới bám theo giật túi tiền! Lúc bố mẹ mày giằng lại rồi nhận ra mặt người quen, tao hoảng quá mới rút dao cứa đứt dây neo, xô cả hai xuống dòng xoáy để dựng hiện trường tai nạn lật đò!"
  - `n4_c10_ep_03` — **Ông Ba Hào:** "Sợi thừng căng quật toạc cổ tay tao, nhưng tao vẫn kịp ôm túi tiền lẫn kỷ vật của mẹ mày bơi vào bờ... Lúc trốn sau tiệm, tao rình thấy ông già mày thắp bảy ngọn nến làm Lễ Thế Mạng cứu mày! Mười lăm năm rồi oán khí dưới bến sắp lôi cổ tao xuống — tao cần Chiếc Đò Giấy Không Người để đẩy hết tội lỗi sang đầu mày gánh thay tao!!"
  - `n4_c10_ep_04` — *(Lời dẫn chuyện)*: *Ông Ba Hào hoảng loạn giật mạnh tay áo làm bọc vải vật dẫn trên quầy bung tung ra: rơi xuống con dao bấm gỉ khắc tên "Hào", chiếc mặt dây chuyền bạc cũ của mẹ tôi, cùng một tờ giấy chép dở nét chữ ông nội viết về cách cải biến chiếc đò giấy. Mọi lời dối trá đã tan vỡ hoàn toàn.*
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n4_c10_tg` — **Ông Ba Hào:** "Cháu làm gì thế An? Chú là người sống bằng xương bằng thịt, rắc tro gạo đâu có làm gì được chú. Nghĩ kỹ đi, chỉ còn đêm nay thôi..."
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — thủ phạm không mua 4 món lễ thường).*
  - **Giao sai món lễ (Khi giao nhầm 1 trong 4 món lễ thường lúc chưa vạch trần — SAI, `-1 Dương Khí`):**
    - `n4_c10_fail_01` — **Ông Ba Hào:** "Ta cần mấy thứ vàng mã tầm thường này làm gì?! Mày định giả ngây giỡn mặt với ta đấy à?!"
    - `n4_c10_fail_02` — *(Lời dẫn chuyện)*: *Hắn hất tung món lễ trên quầy rồi giận dữ bỏ đi vào màn mưa; cái liếc mắt đầy sát khí và sự sơ suất khiến tinh thần tôi chao đảo, mất 1 Dương Khí.*
  - **Từ chối / Đuổi thẳng cổ (NHÁNH 1 — ĐÚNG khi đã vạch trần bằng `Bùa Ép Khai`, ẩn hoàn toàn nút Đồng ý làm lễ & Giao món lễ):**
    - `n4_c10_ref_exp_01` — **Ông Ba Hào:** "Trả con dao với sợi dây chuyền lại cho tao! Thằng ranh con, mày không sống nổi qua Đêm Rằm ngày mai để báo công an đâu!!"
    - `n4_c10_ref_exp_02` — *(Lời dẫn chuyện)*: *Tôi đóng sập cánh cửa gỗ chốt chặt then ngang, nghe tiếng Ông Ba Hào chửi rủa rồi hớt hải chạy mất hút trong mưa. Đứng lặng trước quầy, tôi nhặt lên con dao bấm khắc tên, chiếc mặt dây chuyền bạc cũ của mẹ cùng tờ ghi chép lạ của ông nội — những mảnh ghép rời rạc suốt mấy đêm qua bắt đầu kết nối lại trong đầu tôi.*
  - **Từ chối (NHÁNH 2B — ĐÚNG khi CHƯA VẠCH TRẦN -> giữ mạng & giữ đò nhưng thiếu chứng cứ/công thức, hướng về Normal Ending 1):**
    - `n4_c10_ref_noexp_01` — **Ông Ba Hào:** "Cháu không tin chú sao An? Cứng đầu giữ khư khư chiếc đò ấy thì ông nội cháu cũng chẳng về được đâu... Thôi, tùy cháu vậy."
    - `n4_c10_ref_noexp_02` — *(Lời dẫn chuyện)*: *Ông Ba Hào lạnh mặt nhét bọc vải vào ngực áo rồi quay lưng đi thẳng vào màn mưa. Tôi giữ được Chiếc Đò Giấy Không Người nguyên vẹn, nhưng không kịp ép hắn lộ ra bằng chứng tội ác hay bí mật thực sự của chiếc đò...*
  - **Đồng ý làm lễ / Giao Chiếc Đò Giấy Không Người (NHÁNH 2A — Chỉ hiện lúc chưa dùng `Ép Khai` -> bật `DidScapegoatRitual = true`, khóa Bad Ending 2: *Kẻ Thế Mạng*):**
    - `n4_c10_scape_01` — **Ông Ba Hào:** "Tốt lắm An... cháu thật sự rất giống ông nội cháu năm xưa. Cầm lấy nén hương này, đặt tay lên mạn đò rồi đọc theo chú..."
    - `n4_c10_scape_02` — **Ông Ba Hào:** "Khà khà... xong rồi! Món nợ mười lăm năm nay của tao từ giờ chuyển sạch sang vai mày! Chúc mày đón Đêm Rằm thật vui vẻ với lũ dưới bến nhé!!"
    - `n4_c10_scape_03` — *(Lời dẫn chuyện)*: *Một luồng khí đỏ đen buốt lạnh quấn chặt lấy cổ tay tôi rồi thấm biến vào da thịt. Ông Ba Hào cười sảng khoái ôm lấy Chiếc Đò Giấy Không Người bước biến vào màn mưa — để lại tôi đứng lặng giữa gian tiệm tối lạnh.*
  - **Trấn yểm (SAI — phạm luật đánh người sống, `-1 Dương Khí`):**
    - `n4_c10_exo_01` — **Ông Ba Hào:** "Á! Mày đốt bùa dí vào người sống à?! Điên rồi — tao chạy đây, mày cứ ôm lấy cái tiệm mà chết rục đêm mai!"
    - `n4_c10_exo_02` — *(Lời dẫn chuyện)*: *Ông Ba Hào ôm mặt bỏ chạy ra màn mưa (vẫn bỏ lại bọc vật chứng trên quầy nếu đã bị Ép Khai), nhưng lá bùa trấn phạm người dương bùng ngược hơi lạnh khiến tôi mất 1 Dương Khí.*

- **Quyết định đúng:** `Refuse` *(KHÔNG chấp nhận `Exorcise`)* | **Thưởng:** `50` HH (+`0` không bùa) | **Phạt sai:** `-1` Dương Khí.
- **Mở khóa Sổ Hóa Vàng:** `Ledger_12_ChungCuVaCongThuc.asset` (`journal_n4_evidence_and_recipe`) — mở ngay khi dùng `Bùa Ép Khai` vạch trần (`HasEvidence = true`).
- **Tóm tắt logic 2 nhánh cho `DecisionPanelUI`:**
  - **Nhánh 1 (`IsExposed == true` sau `Bùa Ép Khai`):** Ẩn hoàn toàn nút `AcceptScapegoatRitual` và `ServeOffering`; bật `HasEvidence = true` + mở `Ledger_12` -> chọn `Refuse` hoàn tất chiến thắng Đêm 4.
  - **Nhánh 2 (`IsExposed == false` — không dùng/hết `Bùa Ép Khai`):** Hiện 2 lựa chọn trọng tâm `AcceptScapegoatRitual` (hoặc chọn `Chiếc Đò Giấy Không Người` trong bảng lễ -> bật `DidScapegoatRitual = true`, khóa **Bad Ending 2**) và `Refuse` (phát nhánh `CHƯA VẠCH TRẦN`, không trừ Dương Khí -> hướng **Normal Ending 1**).

---

## 4. KIỂM TRA CÂN BẰNG PUZZLE & MẠCH CỐT TRUYỆN ĐÊM 4

### 4.1. Phân bổ hành động & Món lễ
- **Tiền Vàng & Nhang Đèn (`tien_vang`):** 1 khách (`n4_01`)
- **Quần Áo Giấy (`quan_ao_giay`):** 1 khách (`n4_07`)
- **Ngựa & Hình Nhân Giấy (`ngua_nha_giay`):** 1 khách (`n4_08`)
- **Đèn Hoa Đăng & Thẻ Đò (`hoa_dang_the_do`):** 1 khách (`n4_05`)
- **Chỉ `Refuse` (Người quen / `GuiltyLiar`):** 3 khách (`n4_03` Ông Hai Phán, `n4_04` Chú Bảy, `n4_10` Ông Ba Hào — có thêm `AcceptScapegoatRitual` khi chưa vạch trần)
- **`Exorcise` hoặc `Refuse` (`EvilSpirit`):** 3 khách (`n4_02`, `n4_06`, `n4_09`)
- **Chiếc Đò Giấy Không Người (`do_khong_nguoi`):** **CHỈ xuất hiện duy nhất tại Khách #10 (`n4_10`) khi chưa dùng `Bùa Ép Khai`.**

### 4.2. Cầu nối trực tiếp sang Đêm 5 (15/7 – Đêm Rằm Tháng Bảy)
1. **Nếu thắng Nhánh 1 Đêm 4 (`HasEvidence == true`):** Đầu Đêm 5, An cải biến **Chiếc Đò Giấy Không Người** thành **Chiếc Đò Siêu Thoát** (`HasCraftedOffering = true`), sẵn sàng siêu thoát các **Oán linh Bến Cũ** (bao gồm **bố mẹ ruột của An** — gắn liền với chiếc mặt dây chuyền bạc vừa thu lại!) để đạt **True Ending: Chuyến Đò Bình Yên** (hoặc **Normal Ending 2: Công Lý Chưa Đủ** nếu bỏ sót).
2. **Nếu rơi vào Nhánh 2A (`DidScapegoatRitual == true`):** Sát khí lễ thế mạng bám chặt trên cổ tay An -> cuối Đêm 5 kích hoạt **Bad Ending 2: Kẻ Thế Mạng**.
3. **Nếu đi Nhánh 2B (`DidScapegoatRitual == false`, `HasEvidence == false`):** Đầu Đêm 5 không chế tạo được Đò Siêu Thoát -> các Oán linh Bến Cũ chỉ than khóc rồi lặng lẽ rời đi -> kết thúc tại **Normal Ending 1: Vòng Lặp Chưa Trọn**.
