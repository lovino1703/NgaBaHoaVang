# WRITER HANDOFF — NGÃ BA HÓA VÀNG

> **Vai trò:** Narrative & Puzzle Designer  
> **Phạm vi làm việc:** Chỉ tạo/sửa tài liệu trong `docs/story/` và `docs/handoff/writer.md`. **Không tự sửa code C# hay asset trong `UnityProject/Assets/_Game/`.**  
> **Tài liệu đã đối chiếu:** `docs/GDD.md`, `RULES.md`, `docs/handoff/coder.md` (bản mới nhất đã xong Bước 1–5), `Step4StoryImportTool.cs`, và toàn bộ `docs/story/Night1..5_Customers.md` + `docs/story/Endings.md`.

---

## (1) Tiến độ & Danh mục tài sản kịch bản (HOÀN THÀNH 100%)

Toàn bộ bộ kịch bản **5 Đêm (50 khách, 14 trang Sổ Hóa Vàng)** và **5 Kết thúc (16 khung tranh CG + Art Brief)** đã hoàn thiện, rà soát playtest và đồng bộ 100% với Importer của Coder:

| File | Trạng thái | Quy mô & Nội dung chính đã chốt |
| :--- | :--- | :--- |
| `docs/story/Night1_Customers.md` | **Hoàn tất & đồng bộ** | 10 khách (`n1_01`–`n1_10`): Chú Bảy thật (`n1_03`, mang trà -> `Refuse`), 5 người sống, 2 vong thiện, 2 ác linh (đã nâng độ khó `n1_06`, `n1_10`). Chỉ `n1_10` nhắc thoáng khí lạ góc bàn. Đồng bộ thuật ngữ *Chế tạo bùa giữa hai đêm*, ngôi thứ nhất (`tôi`), điều kiện mở `HoThan` và thưởng Trấn yểm `+10 HH`. |
| `docs/story/Night2_Customers.md` | **Hoàn tất & đồng bộ** | 10 khách (`n2_01`–`n2_10`): cú twist **Ác linh giả dạng Chú Bảy (`n2_04`)**, `GuiltyLiar` (`n2_05` Ông Cả Lân), 3 người sống Red Herring, 2 vong thiện, 4 ác linh (nâng độ khó `n2_02`, `n2_04`, `n2_07`, `n2_10`). Đã gỡ bỏ `Ledger_07_DayNeoBiCat` (Anh Thiện `n2_03` kể miệng), tên hiển thị `n2_10` là `Khách Áo Vải Nâu`, giữ mẫu `epKhaiBonusContent` ở `Ledger_08`, chỉ `n2_09` nhắc thoáng hơi vía góc tiệm. |
| `docs/story/Night3_Customers.md` | **Hoàn tất & đồng bộ** | 10 khách (`n3_01`–`n3_10`): **Chú Bảy thật (`n3_03`) mua `Tiền Vàng & Nhang Đèn`** (chốt twist Đêm 2, mở `Ledger_09`), 1 `GuiltyLiar` (`n3_02`), 3 người sống, 2 vong thiện, 3 ác linh. **Khách Đặc Biệt #8 (`n3_08` – "Ông Nội")** là linh hồn duy nhất Đ3 nhắc khí lạ góc bàn; vạch trần (`Ép Khai`/`Tro Gạo`) + xử lý đúng -> thưởng **Trang Nhật Ký (`HasDiaryPage = true`, `Ledger_10`) + 1 Bùa Hộ Thân (`HoThan`)**. Đã dọn meta text trong `clueDescription`. |
| `docs/story/Night4_Customers.md` | **Hoàn tất & sửa theo Playtest** | 10 khách (`n4_01`–`n4_10`): Chú Bảy (`n4_04`, gửi bó ngải cứu -> `Refuse`, mở `Ledger_11`), `n4_03` Ông Hai Phán làm mồi nhử đốt `Ép Khai`, chỉ `n4_07` Cụ Bà Lạc Cháu nhắc thoáng hơi vía góc bàn. **Đã gỡ hoàn toàn mọi thoại rào trước về "người quấn băng cổ tay" ở các khách trước #10.** **Thủ phạm #10 (`n4_10` – `Ông Ba Hào (Người quen cũ)`)** giữ động cơ **Hướng 1**, đã bỏ chi tiết đối chiếu vết sẹo Ông Năm Chèo & bỏ meta text khỏi `Kính Chiếu`, chuẩn hóa ngôi thứ nhất (`tôi` / `mẹ tôi`), bỏ cụm *"cho Đêm Rằm ngày mai"* để An chỉ kết nối sự thật và quyết định cải biến chiếc đò sau khi đuổi thủ phạm đi. |
| `docs/story/Night5_Customers.md` | **Hoàn tất & rà soát** | 10 khách Đêm Rằm (`n5_01`–`n5_10`), gồm **4 Oán linh Bến Cũ** (`isNight5FerrySpirit = true`, `requiresExposeToLiberate = true`, bóng `FaintSpirit`: `n5_02` Cô Ba Hàng Vải, `n5_05` Ông Tư Lái Đò, `n5_08` Bố An, `n5_10` Mẹ An), 2 Ác linh (`n5_07`, `n5_09` bẫy giả khóc, bóng `DistortedOrNone`), 1 Vong thiện (`n5_04`), 1 Người quen (Chú Bảy `n5_03` mua `Đèn Hoa Đăng & Thẻ Đò`), 2 Người sống (`n5_01`, `n5_06`). Chỉ `n5_10` thoáng nhắc hơi ấm góc bàn. Có 2 đoạn dẫn đầu đêm theo cờ (`HasCraftedOffering` / `DidScapegoatRitual`). Đã bỏ số thứ tự đốm sáng cứng & tan sương sớm (tránh lệch Normal Ending 2), sửa `Ledger_15`, bỏ câu Chú Bảy tự nhắc "chú Bảy giả", trung tính hóa thoại `Từ chối` của `n5_02`/`n5_05`, và đổi nhãn bóng 4 Oán linh Bến Cũ sang `FaintSpirit` (giữ nguyên mô tả bóng). |
| `docs/story/Endings.md` | **Hoàn tất & rà soát** | Đủ **5 Kết thúc** (`DoKhongNguoi`, `KeTheMang`, `VongLapChuaTron`, `CongLyChuaDu`, `ChuyenDoBinhYen`) khớp `EndingDataSO` / `EndingSlideData` và `StoryFlagManager.EvaluateEnding()`: 3 slide CG cho Ending 1–4 và **4 slide CG cho True Ending** (kết bằng cảnh chuyến đò bình yên sum vầy trên sông nắng mai). Toàn bộ `narrationText` và `unlockedSummary` dùng **ngôi thứ nhất (`tôi`)**; Slide 2 Ending 3 mô tả An ôm cuốn Sổ Hóa Vàng cho khớp mọi nhánh. |

---

## (2) Toàn bộ quy tắc Lore, Độ khó, Ngôi kể & Format đã chốt

### 2.1. Quy tắc Lore bất biến (Xuyên suốt Đêm 1–5)
1. **Bí mật về "Chiếc Đò Giấy Không Người" & Tần suất nhắc tới:**
   - **Các vong lành (`BenevolentSpirit`), ác linh (`EvilSpirit`) và oán linh Bến Cũ (`FerrySpirit`) KHÔNG ĐƯỢC BIẾT rõ chi tiết về "Chiếc Đò Giấy Không Người" là gì hay công dụng cụ thể của nó.** Họ chỉ cảm nhận mơ hồ luồng khí/vía nặng hoặc hơi ấm lạ thường tỏa ra từ góc bàn.
   - **Tần suất kiểm soát chặt (~1 linh hồn/đêm):**
     - Đêm 1: `n1_10` (Gã Áo Tơi)
     - Đêm 2: `n2_09` (Ông Năm Chèo — thoáng 1 câu sau khi giao đúng lễ)
     - Đêm 3: `n3_08` ("Ông Nội" — Khách Đặc Biệt)
     - Đêm 4: `n4_07` (Cụ Bà Lạc Cháu — thoáng 1 câu sau khi giao đúng lễ)
     - Đêm 5: `n5_10` (Người Phụ Nữ Tìm Con / Mẹ An — thoáng 1 câu sau khi được mời lên đò)
   - **Ai biết tên thật?** Chỉ **Ông nội**, **An** (qua dòng mực đỏ & sau khi xâu chuỗi sự thật cuối Đêm 4) và **Ông Ba Hào (Thủ phạm Đêm 4)**. Kể cả tay thầy cúng thuê **Ông Cả Lân** (`n2_05`) cũng chỉ biết đi dò *"món đồ giấy cổ góc bàn"*.
2. **Chiếc Đò Giấy Không Người trong Gameplay & Mạch nhận thức Đêm 4 → Đêm 5:**
   - Ẩn hoàn toàn ở Đêm 1, 2, 3, 5; **CHỈ xuất hiện vào Đêm 4** khi **Ông Ba Hào (`n4_10`)** hỏi mượn lúc chưa bị vạch trần bằng `Bùa Ép Khai` (không ghi `(CẤM GIAO)`).
   - Cuối Đêm 4, khi đuổi Ba Hào đi, An mới chỉ thu được vật chứng + tờ giấy chép dở; **đến khoảng giữa Đêm 4 và Đêm 5**, sau khi tự xâu chuỗi trang nhật ký ông nội, lời thú tội của Ba Hào và tờ ghi chép, An mới nhận ra ý nghĩa thật sự và quyết định tự tay cải biến thành **Chiếc Đò Siêu Thoát**.
3. **Chân tướng 15 năm trước & Động cơ Thủ phạm (Hướng 1 đã chốt):**
   - **Ông Ba Hào** từng là **người quen cùng xóm** với bố mẹ An. Năm đó ngập **nợ cờ bạc**, biết bố mẹ An cùng mấy tiểu thương mang tiền hàng sang sông cho kịp **phiên chợ sớm Rằm tháng Bảy**, hắn bám theo chuyến đò đêm bão hòng cướp tiền.
   - Khi bị bố mẹ An giằng lại và nhận mặt ngay mũi đò sát cọc neo Bến Cũ, hắn sợ lộ tội nên **rút dao bấm khắc tên "Hào" cứa đứt phựt dây neo, xô bố mẹ An xuống dòng xoáy** (bị dây quật để lại **vết sẹo rách dài trên cổ tay**), cố tình để đò lật dựng hiện trường giả tai nạn bão, rồi ôm tiền lẫn **chiếc mặt dây chuyền bạc cũ của mẹ An** bỏ biệt xứ suốt 15 năm.
   - Đêm 4, hắn mang **bọc vật dẫn (dao bấm gỉ khắc tên "Hào" + mặt dây chuyền mẹ An)** để làm Lễ Thế Mạng đẩy nghiệp sang An -> khi bị `Bùa Ép Khai` làm rơi ra, đây là **chứng cứ sắt đá báo công an** ở Ending 4 & 5.
4. **Không giả định thông tin chưa chắc người chơi đã mở:**
   - Không để manh mối hay thoại của khách đêm sau phụ thuộc vào việc người chơi đã `Ép Khai` một khách tùy chọn ở đêm trước (không nhắc vết sẹo khớp lời Ông Năm Chèo Đêm 2, không để Chú Bảy Đêm 5 tự nhắc "chú Bảy giả", không đánh số cứng đốm sáng hay cho tan sương trước khi vào Ending).

### 2.2. Tuyến Chú Bảy, 6 Lá Bùa & Phân loại khách
- **10 khách / đêm**, không hiện bộ đếm khách còn lại trên HUD; người quen đầu ngõ tối đa 1/10 mỗi đêm.
- **Tuyến Chú Bảy (không cầm tay chỉ việc & phá vỡ thói quen):**
  - Đêm 1 (`n1_03`): Chú Bảy thật mang trà (không mua -> `Refuse`).
  - Đêm 2 (`n2_04`): **Ác linh giả dạng Chú Bảy** (`EvilSpirit` -> `Exorcise`/`Refuse`), giả mua lễ & lỡ lời nhầm *"quán trà ngoài Bến Cũ"*.
  - Đêm 3 (`n3_03`): **Chú Bảy thật sang MUA `Tiền Vàng & Nhang Đèn`** (`ServeOffering`), xác nhận đêm 2 đau khớp nằm nhà.
  - Đêm 4 (`n4_04`): Chú Bảy thật ghé gửi bó ngải cứu (`Refuse`), không tiết lộ trước chuyện thủ phạm.
  - Đêm 5 (`n5_03`): **Chú Bảy thật sang MUA `Đèn Hoa Đăng & Thẻ Đò`** (`ServeOffering`) để thả sáng Rằm tưởng niệm bố mẹ An & bà con 15 năm trước.
- **6 Lá Bùa (`TalismanType`) & Phân loại:**
  - `KinhChieu` (30 HH, Đ1), `SoiBong` (30 HH, Đ1), `EpKhai` (50 HH, Đ1), `TroGao` (40 HH, Đ2), `HoThan` (80 HH, **chỉ mở khóa** khi `HasDiaryPage == true` sau `n3_08`), `TinhQuan` (70 HH, chế tạo & dùng giữa hai đêm hồi `+1 Dương Khí`).
  - `GuiltyLiar`: bóng `Normal`, rắc `TroGao` phạt `-10 HH` -> **chỉ `Refuse`, CẤM `Exorcise`**.
  - `EvilSpirit`: bóng `DistortedOrNone`, lộ sơ hở với `TroGao` -> `Exorcise` (`+10 HH` thêm so với `Refuse`) hoặc `Refuse`.
  - `FerrySpirit` (Đêm 5 — `4/10` khách: `n5_02`, `n5_05`, `n5_08`, `n5_10`): `isNight5FerrySpirit = true`, `requiresExposeToLiberate = true`, bóng **`FaintSpirit`** (khác với Ác linh `DistortedOrNone` để `Soi Bóng` phân biệt rõ, giữ nguyên mô tả bóng riêng từng nhân vật). Vạch trần bằng `KinhChieu` / `EpKhai` / `TroGao` -> bật khóc -> `Siêu thoát` (`Liberate`) nếu `HasCraftedOffering == true`, hoặc `Từ chối` (`Refuse`) để rời đi êm ái không mất Dương Khí nếu chưa có Đò.

### 2.3. Quy tắc Ngôi kể & Format Markdown (Tương thích `Step4StoryImportTool.cs`)
1. **Ngôi kể thứ nhất nhất quán (`tôi`):** Toàn bộ lời dẫn chuyện (`*(Lời dẫn chuyện)*`), `appearanceNote`, `clueTitle`, `clueDescription`, nội dung Sổ Hóa Vàng, `narrationText` và `unlockedSummary` của cả 5 Ending đều viết ở **ngôi thứ nhất (`tôi` / `bố tôi` / `mẹ tôi` / `ông nội`)**. Chỉ giữ tên `"An"` khi nhân vật khác gọi trực tiếp hoặc trong mô tả tranh CG cho Artist.
2. **Highlight trong lời thoại:** Không tô đỏ (`#B83227`) hay in đậm manh mối trong lời thoại/ngoại hình; **chỉ in đậm vàng** `<b><color=#E8C56E>...</color></b>` đúng tên 4 món lễ mua bán (và ngoại lệ duy nhất `Chiếc Đò Giấy Không Người` trên lời thoại `n4_10`).
3. **Không chèn ghi chú meta vào văn bản hiển thị trong game:** Không đặt `*(useRevealedPortrait = true)*` cuối câu thoại hay `*(Bắt buộc dùng...)*`, `*(IsExposed = true)*` trong `clueDescription`.
4. **Cú pháp Importer bắt buộc giữ nguyên nếu chỉnh sửa sau này:**
   - Tiêu đề mục giữ từ khóa `nightIntroDialogues` và `LedgerEntrySO`; ghi chú phụ Ledger giữ đúng mẫu `*(Nếu đã dùng Bùa Ép Khai ..., biết thêm <chi tiết>).*` cuối ô bảng để tách sang `epKhaiBonusContent`.
   - Tách rõ nhánh `- **Giao đúng...**`, `- **Giao sai...**`, `- **Từ chối...**`, `- **Trấn yểm...**`, `- **Siêu thoát...**` (Đ5), `- **Đồng ý...**` (Đ4), và chữ `CHƯA VẠCH TRẦN` chỉ đặt ở nhánh `Từ chối` chưa vạch trần (không đặt trong tiêu đề `- **Đồng ý...**`).
   - Tách lời dẫn chuyện thành dòng riêng ``- `id` — *(Lời dẫn chuyện)*: *...*``.
   - Giữ đúng 2 gạch đầu dòng ghi chú đầu Đêm 5 (`HasCraftedOffering == true` và `DidScapegoatRitual == true`) để Importer nạp vào `craftedBoatIntroDialogues` và `scapegoatRitualIntroDialogues`.

---

## (3) Đối chiếu với phía Coder — 0 mâu thuẫn

Đã đối chiếu trực tiếp với `docs/handoff/coder.md` bản mới nhất: **toàn bộ 6 hạng mục đồng bộ trước đây đều đã được Coder triển khai hoàn tất**, không còn xung đột nào giữa kịch bản và code:
- Importer `Step4StoryImportTool.cs` đã nạp đủ 50 `CustomerDataSO`, 14 `LedgerEntrySO` (đã bỏ hẳn `Ledger_07`), 5 `NightConfigSO` (kèm dẫn chuyện theo cờ Đêm 5) và 5 `EndingDataSO` (**16 slide CG**, gồm 4 slide cho True Ending).
- Đã có ngoại lệ highlight vàng cho `Chiếc Đò Giấy Không Người` riêng trên `n4_10`, mở khóa ngay `Ledger_12` khi `EpKhai` lên `n4_10`, phát `outcomeUnexposedSpecialDialogues` khi `Refuse` lúc `!IsExposed`, chống soft-lock RNG `EpKhai` trước Đêm 4, tự set `requiresExposeToLiberate = true` và bỏ bộ đếm `(X/4)` trên nhãn `"Đò Siêu Thoát"` Đêm 5.
- Đã đồng bộ ngôi thứ nhất (`tôi`) trên cả `Ledger_05`, toast đầu Đêm 5 và toàn bộ `Endings.md`.

---

## (4) Trạng thái đóng giai đoạn & Bước tiếp theo cho phiên sau

- **Giai đoạn Narrative & Puzzle Design cốt lõi đã khép lại 100%.**
- **Các đầu việc hỗ trợ tiếp theo (khi cần):**
  1. **Cập nhật SO Đêm 5 & playtest thực tế trọn luồng Đêm 1–5 & 5 Ending:** Phía Coder chạy lại menu `NgaBaHoaVang -> 4. Nap Kich Ban Dem 1-5 & 5 Ending` để đồng bộ nhãn bóng `FaintSpirit` mới của 4 Oán linh (`n5_02`, `n5_05`, `n5_08`, `n5_10`) vào `CustomerDataSO`; tinh chỉnh cục bộ lời thoại/nhịp độ/độ khó nếu phát sinh phản hồi mới — lưu ý giữ đúng các quy tắc Importer ở mục (2.3).
  2. **Hỗ trợ Bước 6–8 (Art 2D & Âm thanh):** Cung cấp/tinh chỉnh chi tiết mô tả ngoại hình (`appearanceNote`), biểu cảm chân dung thường vs `RevealedPortrait` của 50 khách và Art Brief 16 khung tranh CG + âm thanh đề xuất (`endingBgm`) trong `docs/story/Endings.md`.
